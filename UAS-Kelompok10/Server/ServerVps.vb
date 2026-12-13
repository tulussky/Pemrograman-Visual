Imports System.IO
Imports System.Net
Imports System.Runtime.Versioning
Imports System.Security.Cryptography
Imports System.Text.Json
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.Data.SqlClient
Imports Microsoft.Extensions.Hosting

<SupportedOSPlatform("windows")>
Friend Module ServerVps
    Private ReadOnly lokasi As String=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RuangKostVPS")
    Private ReadOnly berkas As String=Path.Combine(lokasi,"profil.dat")

    Private Sub Simpan(profil As ProfilVps, ganti As Boolean)
        Directory.CreateDirectory(lokasi)
        Dim data=JsonSerializer.SerializeToUtf8Bytes(profil)
        Try
            Dim acak=ProtectedData.Protect(data,Nothing,DataProtectionScope.CurrentUser)
            Dim baru=Path.Combine(lokasi,Path.GetRandomFileName())
            File.WriteAllBytes(baru,acak)
            File.Move(baru,berkas,ganti)
        Finally
            CryptographicOperations.ZeroMemory(data)
        End Try
    End Sub

    Private Function Baca() As ProfilVps
        If Not File.Exists(berkas) Then Throw New InvalidOperationException("Pilih menu 1 dahulu dengan akun Windows yang sama.")
        Dim data=ProtectedData.Unprotect(File.ReadAllBytes(berkas),Nothing,DataProtectionScope.CurrentUser)
        Try
            Using sumber As New MemoryStream(data)
                Return JsonSerializer.Deserialize(Of ProfilVps)(sumber)
            End Using
        Finally
            CryptographicOperations.ZeroMemory(data)
        End Try
    End Function

    Private Function Hubungkan(profil As ProfilVps) As Database
        Dim config As New SqlConnectionStringBuilder(Database.Lokal) With {.InitialCatalog="RuangKostK10VPS"}
        Dim db As New Database(config.ConnectionString)
        Try
            db.Prepare(profil.Sandi)
            If db.Login("pemilik01",profil.Sandi("pemilik01")) Is Nothing Then
                Throw New InvalidOperationException("Profil tidak cocok dengan database lama. Pulihkan profil asli. Data tidak ditimpa.")
            End If
        Catch ex As SqlException
            Throw New InvalidOperationException("Periksa SQL Server Express LocalDB dan instance MSSQLLocalDB pada akun ini. Kode SQL " & ex.Number,ex)
        End Try
        Return db
    End Function

    Public Sub MenuUtama()
        Dim opsi={"--vps-siap","--vps","--vps-kode","--vps-cek","--vps-ganti"}
        Do
            Console.WriteLine("RUANG KOST   |   WINDOWS VPS")
            Console.WriteLine("1   Siapkan database dan alamat VPS")
            Console.WriteLine("2   Mulai server")
            Console.WriteLine("3   Lihat kode sambungan dan sandi awal")
            Console.WriteLine("4   Periksa server lokal")
            Console.WriteLine("5   Ganti alamat atau kode")
            Console.WriteLine("0   Keluar")
            Console.Write("Pilih menu > ")
            Dim pilihan=Console.ReadLine()
            If pilihan Is Nothing OrElse pilihan="0" Then Return
            Dim indeks As Integer
            If Not Integer.TryParse(pilihan,indeks) OrElse indeks<1 OrElse indeks>opsi.Length Then Continue Do
            Try
                Jalankan({opsi(indeks-1)})
            Catch ex As Exception
                Console.Error.WriteLine("Gagal. " & ex.Message)
            End Try
            Console.Write("Tekan Enter untuk kembali ke menu.")
            Console.ReadLine()
            Console.Clear()
        Loop
    End Sub

    Public Sub Jalankan(args As String())
        Select Case args(0)
            Case "--vps-siap","--vps-ganti"
                Dim ganti=args(0)="--vps-ganti"
                If ganti OrElse Not File.Exists(berkas) Then
                    Dim lama=If(ganti,Baca(),Nothing)
                    If ganti Then
                        Console.WriteLine("Hentikan server terlebih dahulu. Semua kode lama akan diganti.")
                        Console.Write("Ketik GANTI untuk melanjutkan atau Enter untuk batal > ")
                        If Console.ReadLine()<>"GANTI" Then Return
                    End If
                    Console.Write("IPv4 publik Windows VPS > ")
                    Dim baru=ProfilVps.Buat(If(Console.ReadLine(),"").Trim(),lama)
                    Simpan(baru,ganti)
                End If
                Dim profil=Baca()
                Hubungkan(profil)
                Console.WriteLine("Profil " & profil.Alamat & " dan LocalDB siap. Pilih menu 2 untuk memulai server.")
                Return
            Case "--vps-kode"
                If Console.IsOutputRedirected Then Throw New InvalidOperationException("Buka menu kode di konsol privat VPS.")
                Dim profil=Baca()
                Console.Write("Pilih 1 untuk penghuni atau 2 untuk pengelola > ")
                Dim peran=Console.ReadLine()
                If peran<>"1" AndAlso peran<>"2" Then Return
                Dim staf=peran="2"
                Console.WriteLine("Kirim hanya kode RK3 berikut kepada pengguna sesuai peran.")
                Console.WriteLine(profil.Kode(staf))
                Console.WriteLine("Sandi awal bersifat pribadi. Berikan hanya kepada pemilik masing-masing akun.")
                For Each nama In If(staf,{"pemilik01","petugas01"},{"alya","bima"})
                    Console.WriteLine(nama & "    " & profil.Sandi(nama))
                Next
                Return
            Case "--vps-cek"
                Dim profil=Baca()
                For Each staf In {True,False}
                    Using uji As New Klien(New Undangan(profil.Kode(staf,True)))
                        If uji.Pengelola<>staf Then Throw New InvalidOperationException("Kode tidak sesuai peran.")
                        If staf Then
                            Dim akun=uji.Masuk("pemilik01",profil.Sandi("pemilik01"))
                            If akun Is Nothing OrElse akun.Peran<>"Pemilik" Then Throw New InvalidOperationException("Login uji gagal.")
                            Console.WriteLine("Jumlah kamar dari LocalDB melalui server: " & akun.Kamar().Rows.Count)
                        End If
                    End Using
                Next
                Console.WriteLine("Server, TLS, kedua kode dan login lokal berhasil. Uji akses internet dari laptop lain.")
                Return
            Case "--vps"
                Mulai(Baca())
            Case Else
                Throw New ArgumentException("Gunakan menu dari paket Windows VPS.")
        End Select
    End Sub

    Private Sub Mulai(profil As ProfilVps)
        Dim db=Hubungkan(profil)
        Using cert=profil.BukaSertifikat()
            If cert.NotAfter.ToUniversalTime()<=Date.UtcNow Then Throw New InvalidOperationException("Sertifikat kedaluwarsa. Pilih menu 5 untuk memperbarui kode.")
            Dim builder=WebApplication.CreateBuilder(Array.Empty(Of String)())
            builder.WebHost.ConfigureKestrel(Sub(opt) opt.Listen(IPAddress.Any,443,Sub(titik) titik.UseHttps(cert)))
            Dim app=builder.Build()
            Dim layanan As New Layanan(AddressOf db.Login,AddressOf db.TambahPenghuni,profil.Pengelola,profil.Penghuni)
            Dim web As New WebRuang(layanan,False)
            web.Pasang(app)
            Console.WriteLine("Ruang Kost VPS memakai WSS pada TCP 443. Sertifikat berlaku hingga " & cert.NotAfter.ToString("yyyy-MM-dd"))
            app.Run()
        End Using
    End Sub
End Module
