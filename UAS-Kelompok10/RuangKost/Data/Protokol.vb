Imports System.Data
Imports System.Globalization
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Security.Cryptography
Imports System.Text.Json

' Undangan hanya berlaku selama pusat yang sama aktif. Tidak berisi sandi akun atau SQL.
Friend Class Undangan
    Public Const Port As Integer=47110
    Public ReadOnly Property Alamat As IPAddress
    Public ReadOnly Property Daring As Uri
    Public ReadOnly Property Sidik As String
    Public ReadOnly Property Kunci As String

    Public Shared Function Privat(ip As IPAddress) As Boolean
        If ip.AddressFamily<>AddressFamily.InterNetwork Then Return False
        Dim b=ip.GetAddressBytes()
        Return IPAddress.IsLoopback(ip) OrElse b(0)=10 OrElse (b(0)=192 AndAlso b(1)=168) OrElse
            (b(0)=172 AndAlso b(1)>=16 AndAlso b(1)<=31) OrElse (b(0)=100 AndAlso b(1)>=64 AndAlso b(1)<=127)
    End Function

    Public Sub New(kode As String)
        If kode.Trim().StartsWith("RK3|",StringComparison.OrdinalIgnoreCase) Then
            Dim bagianVps=kode.Trim().ToUpperInvariant().Split("|"c)
            Dim tujuan As IPEndPoint=Nothing
            If bagianVps.Length<>4 OrElse Not IPEndPoint.TryParse(bagianVps(1),tujuan) OrElse
               tujuan.AddressFamily<>AddressFamily.InterNetwork OrElse tujuan.Port=0 OrElse tujuan.ToString()<>bagianVps(1) OrElse
               bagianVps(2).Length<>64 OrElse bagianVps(3).Length<>48 OrElse Not (bagianVps(2) & bagianVps(3)).All(AddressOf Uri.IsHexDigit) Then
                Throw New ArgumentException("Kode VPS tidak valid. Salin seluruh kode RK3 dari pengelola.")
            End If
            Daring=New Uri("wss://" & tujuan.ToString() & "/ruangkost")
            Sidik=bagianVps(2)
            Kunci=bagianVps(3)
            Return
        End If
        If kode.Trim().StartsWith("RK2|",StringComparison.OrdinalIgnoreCase) Then
            Dim unsur=kode.Trim().Split("|"c)
            If unsur.Length<>3 OrElse unsur(1).Length>180 OrElse Uri.CheckHostName(unsur(1))<>UriHostNameType.Dns OrElse
               Not unsur(1).Contains("."c) OrElse unsur(2).Length<>48 OrElse Not unsur(2).All(AddressOf Uri.IsHexDigit) Then
                Throw New ArgumentException("Kode online salah. Salin seluruh kode RK2 dari pengelola.")
            End If
            Daring=New Uri("wss://" & unsur(1) & "/ruangkost")
            Kunci=unsur(2).ToUpperInvariant()
            Return
        End If
        Dim bagian=kode.Trim().ToUpperInvariant().Split("-"c)
        Dim ip As IPAddress=Nothing
        If bagian.Length<>4 OrElse bagian(0)<>"RK1" OrElse Not IPAddress.TryParse(bagian(1),ip) OrElse
           ip.ToString()<>bagian(1) OrElse Not Privat(ip) OrElse bagian(2).Length<>32 OrElse bagian(3).Length<>24 OrElse
           Not (bagian(2) & bagian(3)).All(AddressOf Uri.IsHexDigit) Then
            Throw New ArgumentException("Kode sambungan tidak lengkap atau salah. Salin seluruh kode sambungan dari pengelola.")
        End If
        Alamat=ip
        Sidik=bagian(2)
        Kunci=bagian(3)
    End Sub

    Public Shared Function SidikSertifikat(sertifikat As Byte()) As String
        Return Convert.ToHexString(SHA256.HashData(sertifikat),0,16)
    End Function
End Class

' Hanya operasi aplikasi yang dapat dikirim. Identitas dan peran diambil dari sesi di pusat.
Friend Class Permintaan
    Public Property Aksi As String
    Public Property Kunci As String
    Public Property Username As String=""
    Public Property Sandi As String=""
    Public Property Nama As String=""
    Public Property HP As String=""
    Public Property Darurat As String=""
    Public Property Id As Integer
    Public Property Sewa As Integer
    Public Property Kamar As Integer
    Public Property Nomor As String=""
    Public Property Lantai As Integer
    Public Property Tipe As String=""
    Public Property Nilai As Decimal
    Public Property Perawatan As Boolean
    Public Property Metode As String
    Public Property Bulan As Date
    Public Property Semua As Boolean
End Class

Friend Class Jawaban
    Public Property Kesalahan As String
    Public Property Nama As String
    Public Property Peran As String
    Public Property Pengelola As Boolean
    Public Property Revisi As Long
    Public Property Data As IsiTabel
End Class

' Jangan deserialisasi tipe .NET bebas. Angka dan tanggal dikirim dalam format tetap.
Friend Class IsiTabel
    Private Shared ReadOnly Jenis As Type()={GetType(String),GetType(Integer),GetType(Decimal),GetType(Date),GetType(Boolean)}
    Private Shared ReadOnly FormatData As CultureInfo=CultureInfo.InvariantCulture
    Public Property Kolom As String()
    Public Property Tipe As Integer()
    Public Property Baris As New List(Of String())

    Public Shared Function Salin(t As DataTable) As IsiTabel
        Dim hasil As New IsiTabel With {
            .Kolom=t.Columns.Cast(Of DataColumn)().Select(Function(c) c.ColumnName).ToArray(),
            .Tipe=t.Columns.Cast(Of DataColumn)().Select(Function(c) Array.IndexOf(Jenis,c.DataType)).ToArray()}
        If hasil.Tipe.Contains(-1) Then Throw New InvalidDataException()
        For Each r As DataRow In t.Rows
            Dim sel(t.Columns.Count-1) As String
            For i=0 To sel.Length-1
                If Not r.IsNull(i) Then
                    sel(i)=If(TypeOf r(i) Is Date,CDate(r(i)).ToString("O",FormatData),Convert.ToString(r(i),FormatData))
                End If
            Next
            hasil.Baris.Add(sel)
        Next
        Return hasil
    End Function

    Public Function Baca() As DataTable
        Dim t As New DataTable()
        For i=0 To Kolom.Length-1
            t.Columns.Add(Kolom(i),Jenis(Tipe(i)))
        Next
        For Each sel In Baris
            Dim r=t.NewRow()
            For i=0 To Kolom.Length-1
                If sel(i) IsNot Nothing Then r(i)=Convert.ChangeType(sel(i),Jenis(Tipe(i)),FormatData)
            Next
            t.Rows.Add(r)
        Next
        Return t
    End Function
End Class

Friend Module Protokol
    Private Const BatasPermintaan As Integer=16384
    Private Const BatasJawaban As Integer=16*1024*1024

    Private Function Batas(Of T)() As Integer
        Return If(GetType(T) Is GetType(Permintaan),BatasPermintaan,BatasJawaban)
    End Function

    Public Sub Kirim(Of T)(jalur As Stream, data As T)
        Dim isi=JsonSerializer.SerializeToUtf8Bytes(data)
        If isi.Length>Batas(Of T)() Then Throw New InvalidDataException("Ukuran data melebihi batas.")
        Dim ukuran=BitConverter.GetBytes(IPAddress.HostToNetworkOrder(isi.Length))
        jalur.Write(ukuran,0,4)
        jalur.Write(isi,0,isi.Length)
    End Sub

    Public Function Terima(Of T As Class)(jalur As Stream) As T
        Dim ukuran(3) As Byte
        jalur.ReadExactly(ukuran,0,4)
        Dim n=IPAddress.NetworkToHostOrder(BitConverter.ToInt32(ukuran,0))
        If n<=0 OrElse n>Batas(Of T)() Then Throw New InvalidDataException()
        Dim isi(n-1) As Byte
        jalur.ReadExactly(isi,0,n)
        Using sumber As New MemoryStream(isi)
            Dim hasil=JsonSerializer.Deserialize(Of T)(sumber)
            If hasil Is Nothing Then Throw New InvalidDataException()
            Return hasil
        End Using
    End Function
End Module
