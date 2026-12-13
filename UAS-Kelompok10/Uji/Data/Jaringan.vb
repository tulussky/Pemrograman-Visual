Imports System.Data
Imports System.Net
Imports System.IO

Partial Module Program
    Private Class SesiContoh
        Inherits Kost

        Public Sub New(peranContoh As String)
            MyBase.New(New Database(),1,"Ayu",peranContoh,If(peranContoh="Penghuni",12,0))
        End Sub

        Public Overrides Function Revisi() As Long
            Return 58L
        End Function

        Public Overrides Function Pembayaran(bulan As Date, Optional semuaPeriode As Boolean=False) As DataTable
            Dim data As New DataTable()
            data.Columns.Add("Nama",GetType(String))
            data.Columns.Add("ID",GetType(Integer))
            data.Columns.Add("Nilai",GetType(Decimal))
            data.Columns.Add("Bulan",GetType(Date))
            data.Columns.Add("Semua",GetType(Boolean))
            data.Columns.Add("Kosong",GetType(Date))
            If bulan.Year>2020 Then data.Rows.Add("Ayu, é",7,123456789.5D,bulan,semuaPeriode,DBNull.Value)
            Return data
        End Function
    End Class

    Private Sub CekJaringan()
        Ditolak(Of ArgumentException)(Sub()
            Dim salah As New Undangan("RK1-8.8.8.8-" & New String("A"c,32) & "-" & New String("B"c,24))
        End Sub,"Alamat publik ditolak")
        Ditolak(Of InvalidDataException)(Sub()
            Using rusak As New MemoryStream(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(1000000)))
                Terima(Of Permintaan)(rusak)
            End Using
        End Sub,"Permintaan terlalu besar ditolak sebelum membaca isi")
        Dim terdaftar As String=Nothing
        Dim login As Func(Of String,String,SesiKost)=Function(u,p)
            If p<>"contoh" Then Return Nothing
            If u="staf" Then Return New SesiContoh("Petugas")
            If u="pemilik" Then Return New SesiContoh("Pemilik")
            If u=terdaftar Then Return New SesiContoh("Penghuni")
            Return Nothing
        End Function
        Dim daftar As Action(Of String,String,String,String,String)=Sub(n,h,d,u,p) terdaftar=u
        CekDaring(login,daftar)
        Using server As New Pusat(IPAddress.Loopback,login,daftar)
            Dim umum As New Undangan(server.KodePenghuni)
            Dim khusus As New Undangan(server.KodePengelola)
            Dim salahKunci=server.KodePenghuni.Replace(umum.Kunci,New String("0"c,24))
            Dim salahSidik=server.KodePenghuni.Replace(umum.Sidik,New String("0"c,32))
            For Each kode In {salahKunci,salahSidik}
                Dim uji As New Undangan(kode)
                Ditolak(Of InvalidOperationException)(Sub()
                    Using gagal As New Klien(uji)
                    End Using
                End Sub,"Kunci atau sidik pusat salah ditolak")
            Next
            Using tanpaLogin As New Klien(umum)
                Ditolak(Of InvalidOperationException)(Sub() tanpaLogin.Panggil(New Permintaan With {.Aksi="Kamar"}),"Tanpa login tidak dapat mengakses kamar")
            End Using
            Using baru As New Klien(umum)
                baru.Daftar("Ayu","0812345678","Ibu","ayu","contoh")
            End Using
            Using salah As New Klien(umum)
                Cek(salah.Masuk("ayu","salah") Is Nothing,"Sandi salah ditolak oleh pusat")
            End Using
            Using salah As New Klien(umum)
                Ditolak(Of InvalidOperationException)(Sub() salah.Masuk("staf","contoh"),"Kode penghuni menolak akun pengelola")
            End Using
            Using a As New Klien(umum), b As New Klien(khusus), c As New Klien(khusus)
                Dim penghuni=a.Masuk("ayu","contoh")
                Dim pemilik=b.Masuk("pemilik","contoh")
                Dim petugas=c.Masuk("staf","contoh")
                Cek(penghuni.Peran="Penghuni" AndAlso pemilik.Peran="Pemilik" AndAlso petugas.Peran="Petugas","Tiga koneksi TLS berbeda berbagi satu pusat")
                Ditolak(Of InvalidOperationException)(Sub() penghuni.Penghuni(),"Pembatasan data di pusat tetap berlaku bagi penghuni")
                Ditolak(Of InvalidOperationException)(Sub() pemilik.Bayar(1,1000,"Tunai"),"Pemilik tidak bisa menerima pembayaran dari klien")
                Ditolak(Of InvalidOperationException)(Sub() a.Panggil(New Permintaan With {.Aksi="Masuk",.Username="staf",.Sandi="contoh"}),"Peran sesi aktif tidak dapat diganti")
                Cek(penghuni.Revisi()=58L AndAlso pemilik.Revisi()=58L,"Semua dasbor dapat memeriksa revisi data di pusat")
                Dim hari=New Date(2026,12,1)
                Dim r=penghuni.Pembayaran(hari,True).Rows(0)
                Cek(CStr(r("Nama"))="Ayu, é" AndAlso r("ID").GetType() Is GetType(Integer) AndAlso CInt(r("ID"))=7 AndAlso
                    CDec(r("Nilai"))=123456789.5D AndAlso CDate(r("Bulan"))=hari AndAlso CBool(r("Semua")) AndAlso r.IsNull("Kosong"),"Tipe nilai, tanggal, Unicode, dan NULL tetap utuh")
                Dim kosong=pemilik.Pembayaran(New Date(2019,1,1))
                Cek(kosong.Rows.Count=0 AndAlso kosong.Columns.Count=6,"Tabel kosong tetap memiliki kolom")
                server.Dispose()
                Ditolak(Of InvalidOperationException)(Sub() penghuni.Pembayaran(hari,True),"Pusat dimatikan memutus sesi tanpa beralih ke data lokal")
            End Using
        End Using
    End Sub

    Private Sub CekPusatSql(db As Database)
        Using server As New Pusat(IPAddress.Loopback,db)
            Dim tamu As New Undangan(server.KodePenghuni)
            Dim staf As New Undangan(server.KodePengelola)
            Using daftar As New Klien(tamu)
                daftar.Daftar("Dian","081233344445","Ibu","dian","KostUji10!")
            End Using
            Using a As New Klien(tamu), b As New Klien(staf), c As New Klien(staf)
                Dim penghuni=a.Masuk("dian","KostUji10!")
                Dim petugas=b.Masuk("petugas01","KostDemo10!")
                Dim pemilik=c.Masuk("pemilik01","KostDemo10!")
                Dim orang=CInt(petugas.Penghuni().Select("Username='dian'").Single()("PenghuniID"))
                Dim kamar=CInt(petugas.Kamar().Select("Status='Kosong'").First()("KamarID"))
                Dim sebelumnya=penghuni.Revisi()
                petugas.UbahPenempatan(orang,0,kamar)
                Cek(penghuni.Revisi()>sebelumnya,"Komit petugas memperbarui revisi di sesi penghuni")
                Dim tag=CInt(penghuni.Tagihan().AsEnumerable().Single()("TagihanID"))
                petugas.Bayar(tag,50000,"Tunai")
                Dim bukti=penghuni.Pembayaran(Today,True).AsEnumerable().Single()
                Cek(CDec(bukti("JumlahBayar"))=50000D AndAlso pemilik.Pembayaran(Today).Select("TagihanID=" & tag).Length=1,
                    "LocalDB bersama mencatat pendaftaran, penempatan, tagihan dan pembayaran lintas sesi")
            End Using
        End Using
    End Sub
End Module
