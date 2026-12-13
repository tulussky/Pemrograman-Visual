Imports System.Data
Imports System.IO
Imports System.Net.Security
Imports System.Net.Sockets
Imports System.Net.WebSockets
Imports System.Security.Authentication
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading

' Satu saluran TLS per sesi login. Tidak ada sandi tersimpan atau percobaan ulang transaksi.
Friend NotInheritable Class Klien
    Implements IDisposable

    Private ReadOnly soket As New TcpClient()
    Private ReadOnly tls As Stream
    Private ReadOnly web As ClientWebSocket
    Public ReadOnly Property Pengelola As Boolean

    Public Sub New(kode As Undangan)
        Try
            If kode.Daring IsNot Nothing Then
                web=New ClientWebSocket()
                If kode.Sidik IsNot Nothing Then
                    ' RK3 memakai sidik SHA-256 sertifikat VPS yang diterima lewat undangan privat.
                    ' RK2 tetap memakai rantai kepercayaan dan nama domain yang diperiksa Windows.
                    web.Options.RemoteCertificateValidationCallback=Function(sender,cert,chain,errors)
                        Dim x=TryCast(cert,X509Certificate2)
                        Return x IsNot Nothing AndAlso Date.UtcNow>=x.NotBefore.ToUniversalTime() AndAlso
                            Date.UtcNow<=x.NotAfter.ToUniversalTime() AndAlso x.GetCertHashString(HashAlgorithmName.SHA256)=kode.Sidik
                    End Function
                End If
                Using batas As New CancellationTokenSource(TimeSpan.FromSeconds(20))
                    web.ConnectAsync(kode.Daring,batas.Token).GetAwaiter().GetResult()
                End Using
                tls=WebSocketStream.Create(web,WebSocketMessageType.Binary,False)
            Else
                Using batas As New CancellationTokenSource(TimeSpan.FromSeconds(6))
                    soket.ConnectAsync(kode.Alamat,Undangan.Port,batas.Token).AsTask().GetAwaiter().GetResult()
                    soket.NoDelay=True
                    soket.SendTimeout=10000
                    soket.ReceiveTimeout=12000
                    ' Periksa sidik sertifikat dalam undangan sebelum mengirim kunci atau data pengguna.
                    Dim lokal As New SslStream(soket.GetStream(),False,
                        Function(sender,cert,chain,errors) cert IsNot Nothing AndAlso Undangan.SidikSertifikat(cert.GetRawCertData())=kode.Sidik)
                    Dim opsi As New SslClientAuthenticationOptions With {.TargetHost="RuangKost"}
                    tls=lokal
                    lokal.AuthenticateAsClientAsync(opsi,batas.Token).GetAwaiter().GetResult()
                End Using
            End If
            Pengelola=Panggil(New Permintaan With {.Aksi="Sambung",.Kunci=kode.Kunci}).Pengelola
        Catch ex As Exception
            Dispose()
            If TypeOf ex Is InvalidOperationException Then Throw
            If kode.Daring IsNot Nothing Then Throw New InvalidOperationException("Gagal terhubung. Periksa internet, status server dan kode aktif dari pengelola.",ex)
            If TypeOf ex Is AuthenticationException Then Throw New InvalidOperationException("Identitas pusat berbeda. Minta kode terbaru dari laptop pusat.",ex)
            Throw New InvalidOperationException("Tidak bisa terhubung. Periksa kode, jaringan, izin firewall privat, dan pastikan pusat masih aktif.",ex)
        End Try
    End Sub

    Friend Function Panggil(p As Permintaan) As Jawaban
        ' Satu siklus kirim dan terima harus selesai sebelum permintaan lain memakai saluran.
        SyncLock soket
            Return Tukar(p)
        End SyncLock
    End Function

    Private Function Tukar(p As Permintaan) As Jawaban
        Dim hasil As Jawaban
        Try
            Using batas As New CancellationTokenSource(TimeSpan.FromSeconds(25)),
                  putus=batas.Token.Register(Sub() web?.Abort())
                Kirim(tls,p)
                hasil=Terima(Of Jawaban)(tls)
            End Using
        Catch ex As Exception
            Dispose()
            Throw New InvalidOperationException("Sambungan ke server terputus. Keluar lalu masuk lagi. Periksa data sebelum mengulangi transaksi.",ex)
        End Try
        If hasil.Kesalahan IsNot Nothing Then Throw New InvalidOperationException(hasil.Kesalahan)
        Return hasil
    End Function

    Public Function Masuk(username As String,sandi As String) As SesiKost
        Dim akun=Panggil(New Permintaan With {.Aksi="Masuk",.Username=username,.Sandi=sandi})
        If akun.Peran Is Nothing Then Return Nothing
        Return New SesiJaringan(Me,akun)
    End Function

    Public Sub Daftar(nama As String,hp As String,darurat As String,username As String,sandi As String)
        Panggil(New Permintaan With {.Aksi="Daftar",.Nama=nama,.HP=hp,.Darurat=darurat,.Username=username,.Sandi=sandi})
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        tls?.Dispose()
        web?.Dispose()
        soket.Dispose()
    End Sub
End Class

Friend NotInheritable Class SesiJaringan
    Inherits SesiKost

    Private ReadOnly koneksi As Klien

    Public Sub New(jalur As Klien,akun As Jawaban)
        MyBase.New(akun.Nama,akun.Peran)
        koneksi=jalur
    End Sub

    Public Overrides Function Revisi() As Long
        Return koneksi.Panggil(New Permintaan With {.Aksi="Revisi"}).Revisi
    End Function

    Public Overrides Function Kamar() As DataTable
        Return koneksi.Panggil(New Permintaan With {.Aksi="Kamar"}).Data.Baca()
    End Function

    Public Overrides Function Penghuni() As DataTable
        Return koneksi.Panggil(New Permintaan With {.Aksi="Penghuni"}).Data.Baca()
    End Function

    Public Overrides Function Riwayat() As DataTable
        Return koneksi.Panggil(New Permintaan With {.Aksi="Riwayat"}).Data.Baca()
    End Function

    Public Overrides Function Tagihan() As DataTable
        Return koneksi.Panggil(New Permintaan With {.Aksi="Tagihan"}).Data.Baca()
    End Function

    Public Overrides Function Pembayaran(bulan As Date, Optional semuaPeriode As Boolean=False) As DataTable
        Return koneksi.Panggil(New Permintaan With {.Aksi="Pembayaran",.Bulan=bulan,.Semua=semuaPeriode}).Data.Baca()
    End Function

    Public Overrides Sub SimpanKamar(id As Integer, nomor As String, lantai As Integer, tipe As String, tarif As Decimal, perawatan As Boolean)
        koneksi.Panggil(New Permintaan With {.Aksi="SimpanKamar",.Id=id,.Nomor=nomor,.Lantai=lantai,.Tipe=tipe,.Nilai=tarif,.Perawatan=perawatan})
    End Sub

    Public Overrides Sub HapusKamar(id As Integer)
        koneksi.Panggil(New Permintaan With {.Aksi="HapusKamar",.Id=id})
    End Sub

    Public Overrides Sub SimpanPenghuni(id As Integer, namaBaru As String, hp As String, darurat As String, username As String, sandi As String)
        koneksi.Panggil(New Permintaan With {.Aksi="SimpanPenghuni",.Id=id,.Nama=namaBaru,.HP=hp,.Darurat=darurat,.Username=username,.Sandi=sandi})
    End Sub

    Public Overrides Sub HapusPenghuni(id As Integer)
        koneksi.Panggil(New Permintaan With {.Aksi="HapusPenghuni",.Id=id})
    End Sub

    Public Overrides Sub BuatTagihan()
        koneksi.Panggil(New Permintaan With {.Aksi="BuatTagihan"})
    End Sub

    Public Overrides Sub UbahPenempatan(resident As Integer,idSewa As Integer,kamarTujuan As Integer)
        koneksi.Panggil(New Permintaan With {.Aksi="UbahPenempatan",.Id=resident,.Sewa=idSewa,.Kamar=kamarTujuan})
    End Sub

    Public Overrides Sub Bayar(idTagihan As Integer,jumlah As Decimal,metode As String)
        koneksi.Panggil(New Permintaan With {.Aksi="Bayar",.Id=idTagihan,.Nilai=jumlah,.Metode=metode})
    End Sub
End Class
