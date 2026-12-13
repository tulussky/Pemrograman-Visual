Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Text

' Hanya transaksi dari tabel milik sesi aktif yang diteruskan ke pembuat dokumen.
Friend Class DokumenPembayaran
    Private Shared ReadOnly Id As CultureInfo=CultureInfo.GetCultureInfo("id-ID")
    Private Shared ReadOnly Hutan As Color=Color.FromArgb(18,59,43)
    Private Shared ReadOnly Pudar As Color=Color.FromArgb(79,101,90)
    Private Shared ReadOnly Mint As Color=Color.FromArgb(231,241,232)
    Private Shared ReadOnly Garis As Color=Color.FromArgb(218,227,220)
    Private Const PerHalaman As Integer=13
    Private ReadOnly transaksi As DataRow()
    Private ReadOnly periode As String
    Private ReadOnly filter As String
    Private ReadOnly waktu As Date=Date.Now
    Private ReadOnly kuitansi As Boolean
    Public ReadOnly Property Judul As String
    Public ReadOnly Property NamaFile As String
    Public ReadOnly Property JumlahHalaman As Integer
    Public ReadOnly Property Total As Decimal

    Public Sub New(baris As IEnumerable(Of DataRow), bulan As Date?, pencarian As String)
        transaksi=baris.ToArray()
        If transaksi.Length=0 Then Throw New InvalidOperationException("Tidak ada pembayaran yang sesuai dengan periode dan pencarian ini.")
        Total=transaksi.Sum(Function(r) CDec(r("JumlahBayar")))
        filter=pencarian.Trim()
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
        k.Kotak(38,38,6,21,Hutan)
        k.Teks("Ruang Kost",52,35,200,26,16,Hutan,True)
        k.Teks(If(kuitansi,Nomor(transaksi(0)),periode),290,37,267,22,11,Pudar,True,True)
        k.Kotak(38,74,519,1,Garis)
        k.Teks(Judul,38,89,519,41,24,Hutan,True)
        If kuitansi Then
            GambarKuitansi(k,transaksi(0))
        Else
            GambarLaporan(k,halaman)
        End If
        k.Kotak(38,768,519,1,Garis)
        k.Teks("Dicetak " & waktu.ToString("dd MMMM yyyy, HH:mm",Id),38,777,345,19,9,Pudar)
        k.Teks("Halaman " & halaman & " dari " & JumlahHalaman,390,777,167,19,9,Pudar,False,True)
    End Sub

    Private Sub GambarLaporan(k As Kanvas, halaman As Integer)
        k.Teks(If(filter="","Seluruh transaksi dalam periode yang dipilih.","Hasil pencarian untuk " & filter),38,130,519,18,10,Pudar)
        k.Kotak(38,160,519,65,Hutan)
        k.Teks("JUMLAH PEMBAYARAN",54,167,300,16,9,Mint,True)
        k.Teks(Rupiah(Total),54,182,335,35,20,Color.White,True)
        k.Teks(transaksi.Length & " transaksi",395,178,146,27,12,Color.White,True,True)
        k.Kotak(38,240,519,27,Mint)
        k.Teks("Penghuni / kuitansi",47,240,139,27,9,Hutan,True)
        k.Teks("Bayar / periode",194,240,93,27,9,Hutan,True)
        k.Teks("Metode / petugas",296,240,127,27,9,Hutan,True)
        k.Teks("Jumlah",431,240,117,27,9,Hutan,True,True)
        Dim y=267
        For Each r In transaksi.Skip((halaman-1)*PerHalaman).Take(PerHalaman)
            k.Teks(CStr(r("NamaLengkap")),47,y+3,139,17,10,Hutan,True)
            k.Teks(Nomor(r),47,y+18,139,15,8,Pudar)
            k.Teks(CDate(r("TanggalBayar")).ToString("dd MMM yyyy",Id),194,y+3,93,17,9,Hutan)
            k.Teks(CDate(r("Periode")).ToString("MMM yyyy",Id),194,y+18,93,15,8,Pudar)
            k.Teks(CStr(r("MetodeBayar")),296,y+3,127,17,9,Hutan)
            k.Teks(CStr(r("Petugas")),296,y+18,127,15,8,Pudar)
            k.Teks(Rupiah(CDec(r("JumlahBayar"))),431,y,117,36,10,Hutan,True,True)
            k.Kotak(38,y+36,519,0.7,Garis)
            y+=37
        Next
    End Sub

    Private Sub GambarKuitansi(k As Kanvas,r As DataRow)
        k.Teks("Bukti penerimaan uang sewa kamar",38,130,519,20,11,Pudar)
        k.Kotak(38,169,519,94,Hutan)
        k.Teks("JUMLAH DITERIMA",56,182,480,19,10,Mint,True)
        k.Teks(Rupiah(Total),55,200,483,50,28,Color.White,True)
        Dim label={"Diterima dari","Tanggal pembayaran","Periode tagihan","Nomor tagihan","Metode pembayaran","Dicatat oleh"}
        Dim nilai={CStr(r("NamaLengkap")),CDate(r("TanggalBayar")).ToString("dd MMMM yyyy",Id),
                   CDate(r("Periode")).ToString("MMMM yyyy",Id),"TG-" & CInt(r("TagihanID")).ToString("D6"),
                   CStr(r("MetodeBayar")),CStr(r("Petugas"))}
        For i=0 To label.Length-1
            Dim y=288+i*46
            k.Teks(label(i),38,y,160,45,10,Pudar)
            k.Teks(nilai(i),211,y,346,45,12,Hutan,True)
            k.Kotak(38,y+45,519,0.7,Garis)
        Next
        k.Kotak(38,600,519,60,Mint)
        k.Teks("Simpan kuitansi ini sebagai bukti pembayaran.",52,608,490,21,11,Hutan,True)
        k.Teks("Kuitansi mencatat satu transaksi. Periksa sisa pembayaran pada menu Tagihan.",52,631,490,18,9,Pudar)
    End Sub
End Class

' Koordinat dalam poin A4 untuk pratinjau, pencetak, dan PDF.
Friend MustInherit Class Kanvas
    Public Const Lebar As Integer=595
    Public Const Tinggi As Integer=842
    Public MustOverride Sub Kotak(x As Double,y As Double,w As Double,h As Double,warna As Color)
    Public MustOverride Sub Teks(isi As String,x As Double,y As Double,w As Double,h As Double,
                                 ukuran As Double,warna As Color,Optional tebal As Boolean=False,Optional kanan As Boolean=False)
End Class
