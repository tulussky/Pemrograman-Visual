Imports System.Net
Imports System.Net.Security
Imports System.Net.Sockets
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading

' Hanya laptop pusat yang membuka LocalDB. Semua permintaan melewati aturan di Kost.
Friend NotInheritable Class Pusat
    Implements IDisposable

    Private ReadOnly pendengar As TcpListener
    Private ReadOnly sertifikat As X509Certificate2
    Private ReadOnly kunciStaf As String=Convert.ToHexString(RandomNumberGenerator.GetBytes(12))
    Private ReadOnly kunciPenghuni As String=Convert.ToHexString(RandomNumberGenerator.GetBytes(12))
    Private ReadOnly pengguna As New HashSet(Of TcpClient)()
    Private ReadOnly layanan As Layanan
    Private berhenti As Boolean
    Public ReadOnly Property Alamat As IPAddress
    Public ReadOnly Property KodePengelola As String
    Public ReadOnly Property KodePenghuni As String

    Public Sub New(ip As IPAddress, db As Database)
        Me.New(ip,AddressOf db.Login,AddressOf db.TambahPenghuni)
    End Sub

    Friend Sub New(ip As IPAddress, login As Func(Of String,String,SesiKost), buat As Action(Of String,String,String,String,String))
        If Not Undangan.Privat(ip) Then Throw New ArgumentException("Pilih alamat jaringan privat.")
        Alamat=ip
        layanan=New Layanan(login,buat,kunciStaf,kunciPenghuni)
        Using kunci=RSA.Create(2048)
            Dim req As New CertificateRequest("CN=RuangKost",kunci,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1)
            Dim tujuan As New OidCollection()
            tujuan.Add(New Oid("1.3.6.1.5.5.7.3.1"))
            req.CertificateExtensions.Add(New X509EnhancedKeyUsageExtension(tujuan,False))
            Using sementara=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5),DateTimeOffset.UtcNow.AddDays(30))
                ' Schannel Windows perlu pegangan kunci pengguna. Kunci dihapus saat sertifikat dilepas.
                Dim pfx=sementara.Export(X509ContentType.Pfx)
                Try
                    sertifikat=X509CertificateLoader.LoadPkcs12(pfx,Nothing,X509KeyStorageFlags.UserKeySet)
                Finally
                    CryptographicOperations.ZeroMemory(pfx)
                End Try
            End Using
        End Using
        Dim awal="RK1-" & ip.ToString() & "-" & Undangan.SidikSertifikat(sertifikat.RawData) & "-"
        KodePengelola=awal & kunciStaf
        KodePenghuni=awal & kunciPenghuni
        pendengar=New TcpListener(ip,Undangan.Port)
        Try
            pendengar.Start(16)
        Catch ex As SocketException
            sertifikat.Dispose()
            Throw New InvalidOperationException("Pusat tidak dapat dimulai. Periksa jaringan atau tutup pusat lain yang memakai port 47110.",ex)
        End Try
        Dim terima As New Thread(AddressOf Dengarkan) With {.IsBackground=True}
        terima.Start()
    End Sub

    Private Sub Dengarkan()
        Do
            Dim koneksi As TcpClient
            Try
                koneksi=pendengar.AcceptTcpClient()
            Catch ex As Exception When TypeOf ex Is SocketException OrElse TypeOf ex Is InvalidOperationException
                Return
            End Try
            SyncLock pengguna
                If berhenti OrElse pengguna.Count>=20 Then
                    koneksi.Dispose()
                    If berhenti Then Return
                    Continue Do
                End If
                pengguna.Add(koneksi)
            End SyncLock
            Dim pekerja As New Thread(AddressOf Layani) With {.IsBackground=True}
            pekerja.Start(koneksi)
        Loop
    End Sub

    Private Sub Layani(obj As Object)
        Dim koneksi=DirectCast(obj,TcpClient)
        Try
            koneksi.NoDelay=True
            koneksi.SendTimeout=15000
            koneksi.ReceiveTimeout=15000
            Using tls As New SslStream(koneksi.GetStream(),False)
                tls.AuthenticateAsServer(sertifikat)
                layanan.Layani(tls)
            End Using
        Catch ex As Exception
            ' Koneksi ditutup, kedaluwarsa, atau mengirim pesan tidak sah. Sesi ikut berakhir.
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name)
        Finally
            koneksi.Dispose()
            SyncLock pengguna
                pengguna.Remove(koneksi)
                If berhenti AndAlso pengguna.Count=0 Then sertifikat.Dispose()
            End SyncLock
        End Try
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        SyncLock pengguna
            If berhenti Then Return
            berhenti=True
            pendengar.Stop()
            For Each koneksi In pengguna
                koneksi.Dispose()
            Next
            If pengguna.Count=0 Then sertifikat.Dispose()
        End SyncLock
    End Sub
End Class
