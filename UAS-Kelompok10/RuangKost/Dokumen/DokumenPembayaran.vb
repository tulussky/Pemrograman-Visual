Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Text

' Hanya transaksi dari tabel milik sesi aktif yang diteruskan ke pembuat dokumen.
Friend Partial Class DokumenPembayaran
    Private Shared ReadOnly Id As CultureInfo=CultureInfo.GetCultureInfo("id-ID")
    Private Shared ReadOnly Hutan As Color=Color.FromArgb(18,59,43)
    Private Shared ReadOnly Pudar As Color=Color.FromArgb(79,101,90)
    Private Shared ReadOnly Mint As Color=Color.FromArgb(231,241,232)
    Private Shared ReadOnly Garis As Color=Color.FromArgb(218,227,220)
    Private Shared ReadOnly Krem As Color=Color.FromArgb(246,232,201)
    Private Shared ReadOnly Tinta As Color=Color.FromArgb(27,45,42)
    Private Const PerHalaman As Integer=10
    Private ReadOnly pencetak As String
    Private ReadOnly pribadi As Boolean
    Private ReadOnly transaksi As DataRow()
    Private ReadOnly periode As String
    Private ReadOnly filter As String
    Private ReadOnly waktu As Date=Date.Now
    Private ReadOnly kuitansi As Boolean
    Public ReadOnly Property Judul As String
    Public ReadOnly Property NamaFile As String
    Public ReadOnly Property JumlahHalaman As Integer
    Public ReadOnly Property Total As Decimal

    Public Sub New(baris As IEnumerable(Of DataRow), bulan As Date?, pencarian As String, Optional namaPencetak As String="")
        transaksi=baris.ToArray()
        If transaksi.Length=0 Then Throw New InvalidOperationException("Tidak ada pembayaran yang sesuai dengan periode dan pencarian ini.")
        Total=transaksi.Sum(Function(r) CDec(r("JumlahBayar")))
        filter=pencarian.Trim()
        pencetak=namaPencetak
        pribadi=Not bulan.HasValue
        periode=If(bulan.HasValue,bulan.GetValueOrDefault().ToString("MMMM yyyy",Id),"Semua periode")
        Judul=If(bulan.HasValue,"Laporan penerimaan","Riwayat pembayaran")
        NamaFile=If(bulan.HasValue,"Penerimaan-" & bulan.GetValueOrDefault().ToString("yyyy-MM"),"Pembayaran-saya")
        JumlahHalaman=(transaksi.Length+PerHalaman-1) \ PerHalaman
    End Sub

    Public Sub New(pembayaran As DataRow)
        transaksi={pembayaran}
        kuitansi=True
        Judul="Kuitansi pembayaran"
        NamaFile="Kuitansi-" & Nomor(pembayaran)
        Total=CDec(pembayaran("JumlahBayar"))
        JumlahHalaman=1
    End Sub

    Private Shared Function Nomor(r As DataRow) As String
        Return "RK-" & CInt(r("PembayaranID")).ToString("D6")
    End Function

    Private Shared Function Rupiah(n As Decimal) As String
        Return "Rp" & n.ToString("N0",Id)
    End Function

    Private Shared Function KolomCsv(teks As String) As String
        ' Lindungi sel teks dari evaluasi rumus oleh aplikasi spreadsheet.
        Dim awal=teks.TrimStart()
        If awal.Length>0 AndAlso "=+-@".Contains(awal(0)) Then teks="'" & teks
        Return """" & teks.Replace("""","""""") & """"
    End Function

    Public Function Csv() As Byte()
        Dim hasil As New StringBuilder()
        hasil.Append("Kuitansi,Nama penghuni,Periode tagihan,Tanggal bayar,Jumlah (Rp),Metode,Petugas").Append(vbCrLf)
        For Each r In transaksi
            hasil.Append(String.Join(",",Nomor(r),KolomCsv(CStr(r("NamaLengkap"))),
                CDate(r("Periode")).ToString("yyyy-MM",CultureInfo.InvariantCulture),
                CDate(r("TanggalBayar")).ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),
                CDec(r("JumlahBayar")).ToString("0",CultureInfo.InvariantCulture),
                KolomCsv(CStr(r("MetodeBayar"))),KolomCsv(CStr(r("Petugas"))))).Append(vbCrLf)
        Next
        Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(hasil.ToString())).ToArray()
    End Function

    Public Sub Gambar(k As Kanvas, halaman As Integer)
        If halaman<1 OrElse halaman>JumlahHalaman Then Throw New ArgumentOutOfRangeException(NameOf(halaman))
        If kuitansi Then
            GambarKuitansi(k,transaksi(0))
        Else
            GambarLaporan(k,halaman)
        End If
        Dim kaki=If(kuitansi,754,784)
        k.Teks("Dicetak " & waktu.ToString("dd MMMM yyyy, HH:mm",Id),42,kaki,326,17,9,Pudar)
        k.Teks("Halaman " & halaman & " dari " & JumlahHalaman,380,kaki,173,17,9,Pudar,False,True)
    End Sub

    Private Sub KepalaSurat(k As Kanvas,tinggi As Double)
        k.Kotak(0,0,595,tinggi,Hutan,24)
        k.Kotak(0,0,595,36,Hutan)
        k.Gores(Krem,4,New PointF(46,70),New PointF(46,49),New PointF(64,36),New PointF(82,49),New PointF(82,70))
        k.Gores(Krem,4,New PointF(55,70),New PointF(55,54),New PointF(64,47),New PointF(73,54),New PointF(73,70))
        k.Teks("Ruang Kost",96,31,212,43,23,Color.White,True)
        k.Teks(If(kuitansi,"KUITANSI",Judul.ToUpper(Id)),261,27,292,48,If(kuitansi,29,19),Krem,True,True)
        k.Kotak(42,94,511,0.8,Color.FromArgb(89,121,101))
    End Sub

    Private Shared Sub KepalaTabel(k As Kanvas,y As Double,h As Double,ParamArray pemisah As Integer())
        k.Kotak(41.5,y+1,512,h+1,Garis,14)
        k.Kotak(42,y,511,h,Color.FromArgb(249,249,243),14)
        For Each x In pemisah
            k.Kotak(x,y+12,0.8,h-24,Color.FromArgb(198,210,197))
        Next
    End Sub

    Private Shared Sub TandaTangan(k As Kanvas,label As String,nama As String,y As Double)
        k.Tengah(label,345,y,196,24,11,Tinta)
        k.Kotak(349,y+93,188,0.75,Pudar)
        k.Paragraf(nama,349,y+98,188,15,2,11,Tinta,True,rataTengah:=True)
    End Sub

    Private Sub GambarLaporan(k As Kanvas, halaman As Integer)
        Dim halamanIni=transaksi.Skip((halaman-1)*PerHalaman).Take(PerHalaman).ToArray()
        KepalaSurat(k,210)
        k.Teks(If(pribadi,"Periode","Bulan penerimaan"),42,108,242,18,10.5,Mint)
        k.Teks(periode,42,127,242,29,17,Color.White,True)
        k.Teks(If(pribadi,"Total dibayarkan","Total penerimaan"),289,108,264,18,10.5,Mint,False,True)
        k.Teks(Rupiah(Total),289,127,264,29,17,Krem,True,True)
        k.Teks(transaksi.Length & " transaksi" & If(filter="","","   ·   Pencarian """ & filter & """"),42,158,511,17,10,Mint)

        KepalaTabel(k,187,46,184,278,350,445)
        k.Teks("PENGHUNI",54,187,121,46,9.5,Hutan,True)
        k.Teks("TGL. BAYAR",194,187,80,46,9.5,Hutan,True)
        k.Teks("PERIODE",288,187,57,46,9.5,Hutan,True)
        k.Teks("METODE",360,187,80,46,9.5,Hutan,True)
        k.Teks("JUMLAH",451,187,90,46,9.5,Hutan,True,True)

        Dim y=241
        Dim tinggi=If(halamanIni.Length<=6,48,34)
        For Each r In halamanIni
            Dim atas=y+(tinggi-30)/2.0
            k.Teks(CStr(r("NamaLengkap")),54,atas,123,16,10,Tinta,True)
            k.Teks(Nomor(r),54,atas+16,123,13,8.5,Pudar)
            k.Teks(CDate(r("TanggalBayar")).ToString("dd MMM yyyy",Id),194,y,80,tinggi,10,Tinta)
            k.Teks(CDate(r("Periode")).ToString("MMM yyyy",Id),288,y,57,tinggi,10,Tinta)
            k.Teks(CStr(r("MetodeBayar")),360,atas,79,16,10,Tinta)
            k.Teks(CStr(r("Petugas")),360,atas+16,79,13,8.5,Pudar)
            k.Teks(Rupiah(CDec(r("JumlahBayar"))),451,y,90,tinggi,10,Tinta,True,True)
            y+=tinggi
            k.Kotak(42,y,511,0.65,Garis)
        Next
        k.Kotak(42,y,511,0.85,Hutan)
        If JumlahHalaman>1 Then
            k.Teks("Subtotal halaman " & halaman,54,y,250,27,10,Hutan,True)
            k.Teks(Rupiah(halamanIni.Sum(Function(r) CDec(r("JumlahBayar")))),340,y,201,27,10,Hutan,True,True)
            y+=27
        End If
        If halaman=JumlahHalaman Then
            ' Rekap selalu memakai semua baris hasil pencarian, termasuk halaman sebelumnya.
            Dim awal=Math.Max(462,y+12)
            k.Teks("REKAP METODE PEMBAYARAN",42,awal,274,20,10,Hutan,True)
            Dim pos=awal+25
            For Each grup In transaksi.GroupBy(Function(r) CStr(r("MetodeBayar"))).OrderBy(Function(g) g.Key)
                k.Teks(grup.Key,42,pos,69,19,10,Tinta)
                k.Teks(grup.Count() & " transaksi",111,pos,78,19,9.5,Pudar)
                k.Teks(Rupiah(grup.Sum(Function(r) CDec(r("JumlahBayar")))),189,pos,114,19,10,Tinta,False,True)
                pos+=20
            Next
            k.Kotak(42,pos+6,273,34,Hutan,8)
            k.Teks("Total",54,pos+6,55,34,11,Color.White,True)
            k.Teks(transaksi.Length & " transaksi",111,pos+6,78,34,9.5,Mint)
            k.Teks(Rupiah(Total),189,pos+6,114,34,11,Krem,True,True)
            If pencetak<>"" Then TandaTangan(k,"Dicetak oleh,",pencetak,awal)
        End If
        k.Kotak(42,773,511,0.75,Garis)
        k.Kotak(0,825,595,17,Hutan)
    End Sub
End Class

' Koordinat dalam poin A4 untuk pratinjau, pencetak, dan PDF.
Friend MustInherit Class Kanvas
    Public Const Lebar As Integer=595
    Public Const Tinggi As Integer=842
    Public MustOverride Sub Kotak(x As Double,y As Double,w As Double,h As Double,warna As Color,Optional radius As Double=0)
    Public MustOverride Function Ukur(isi As String, ukuran As Double, tebal As Boolean) As Double
    Public MustOverride Sub Gores(warna As Color, tebal As Double, ParamArray titik As PointF())
    Public MustOverride Sub Teks(isi As String,x As Double,y As Double,w As Double,h As Double,
                                 ukuran As Double,warna As Color,Optional tebal As Boolean=False,Optional kanan As Boolean=False)

    Public Sub Tengah(isi As String,x As Double,y As Double,w As Double,h As Double,ukuran As Double,warna As Color,Optional tebal As Boolean=False)
        Dim awal=Math.Max(0,(w-Ukur(isi,ukuran,tebal))/2)
        Teks(isi,x+awal,y,w-awal,h,ukuran,warna,tebal)
    End Sub

    ' Pecah nama panjang dan terbilang di batas kata, lalu kecilkan hanya jika perlu.
    Public Function Paragraf(isi As String,x As Double,y As Double,w As Double,tinggiBaris As Double,
                        maksBaris As Integer,ukuran As Double,warna As Color,Optional tebal As Boolean=False,
                        Optional rataTengah As Boolean=False) As Double
        Dim kata=isi.Split(" "c,StringSplitOptions.RemoveEmptyEntries)
        Dim baris As New List(Of String)
        Do
            baris.Clear()
            Dim teksBaris=""
            For Each bagian In kata
                Dim gabung=If(teksBaris="",bagian,teksBaris & " " & bagian)
                If teksBaris<>"" AndAlso Ukur(gabung,ukuran,tebal)>w Then
                    baris.Add(teksBaris)
                    teksBaris=bagian
                Else
                    teksBaris=gabung
                End If
            Next
            baris.Add(teksBaris)
            If baris.Count<=maksBaris OrElse ukuran<=8 Then Exit Do
            ukuran-=0.5
        Loop
        For i=0 To Math.Min(maksBaris,baris.Count)-1
            Dim bagian=If(i=maksBaris-1,String.Join(" ",baris.Skip(i)),baris(i))
            If rataTengah Then
                Tengah(bagian,x,y,w,tinggiBaris,ukuran,warna,tebal)
            Else
                Teks(bagian,x,y,w,tinggiBaris,ukuran,warna,tebal)
            End If
            y+=tinggiBaris
        Next
        Return y
    End Function
End Class
