Imports System.Net
Imports System.Net.Sockets
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates

' Satu profil per instalasi. Jangan kirim berkas profil atau kunci privat kepada klien.
Friend NotInheritable Class ProfilVps
    Public Property Alamat As String
    Public Property Sertifikat As Byte()
    Public Property Pengelola As String
    Public Property Penghuni As String
    Public Property Sandi As New Dictionary(Of String,String)()

    Public Shared Function Buat(teks As String,Optional lama As ProfilVps=Nothing) As ProfilVps
        Dim ip As IPAddress=Nothing
        If Not IPAddress.TryParse(teks,ip) OrElse ip.AddressFamily<>AddressFamily.InterNetwork OrElse
           ip.ToString()<>teks OrElse ip.GetAddressBytes()(0)=0 OrElse ip.GetAddressBytes()(0)>=224 OrElse
           Undangan.Privat(ip) OrElse teks.StartsWith("169.254.",StringComparison.Ordinal) Then
            Throw New ArgumentException("Masukkan IPv4 publik VPS dari panel penyedia, tanpa https atau port.")
        End If
        Dim profil As New ProfilVps With {
            .Alamat=teks,
            .Pengelola=Convert.ToHexString(RandomNumberGenerator.GetBytes(24)),
            .Penghuni=Convert.ToHexString(RandomNumberGenerator.GetBytes(24))}
        If lama Is Nothing Then
            For Each nama In {"pemilik01","petugas01","alya","bima"}
                profil.Sandi.Add(nama,Convert.ToHexString(RandomNumberGenerator.GetBytes(12)))
            Next
        Else
            profil.Sandi=New Dictionary(Of String,String)(lama.Sandi)
        End If

        Using rsaKey=RSA.Create(3072)
            Dim req As New CertificateRequest("CN=Ruang Kost VPS",rsaKey,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1)
            Dim san As New SubjectAlternativeNameBuilder()
            san.AddIpAddress(ip)
            req.CertificateExtensions.Add(san.Build())
            Dim tujuan As New OidCollection()
            tujuan.Add(New Oid("1.3.6.1.5.5.7.3.1"))
            req.CertificateExtensions.Add(New X509EnhancedKeyUsageExtension(tujuan,False))
            Using cert=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5),DateTimeOffset.UtcNow.AddYears(1))
                profil.Sertifikat=cert.Export(X509ContentType.Pfx)
            End Using
        End Using
        Return profil
    End Function

    Public Function BukaSertifikat() As X509Certificate2
        Return X509CertificateLoader.LoadPkcs12(Sertifikat,Nothing,X509KeyStorageFlags.UserKeySet)
    End Function

    Public Function Kode(staf As Boolean,Optional lokal As Boolean=False) As String
        Using cert=BukaSertifikat()
            Return "RK3|" & If(lokal,"127.0.0.1",Alamat) & ":443|" &
                cert.GetCertHashString(HashAlgorithmName.SHA256) & "|" & If(staf,Pengelola,Penghuni)
        End Using
    End Function
End Class
