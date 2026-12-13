Imports System.Net
Imports System.Net.WebSockets
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.Extensions.Logging

Partial Module Program
    Private Sub CekDaring(login As Func(Of String,String,SesiKost),daftar As Action(Of String,String,String,String,String))
        Dim kunci=Convert.ToHexString(RandomNumberGenerator.GetBytes(24))
        Dim staf=Convert.ToHexString(RandomNumberGenerator.GetBytes(24))
        Dim alamat As New Undangan("RK2|ruangkost.example.org|" & kunci)
        Cek(alamat.Daring.AbsoluteUri="wss://ruangkost.example.org/ruangkost" AndAlso alamat.Kunci=kunci,"Kode online memakai WSS dan kunci tidak tersimpan di URL")
        Ditolak(Of ArgumentException)(Sub()
            Dim salah As New Undangan("RK2|http://contoh.com/jalur|" & kunci)
        End Sub,"Menolak alamat online selain nama host")
        CekVps(login,daftar)
        Dim builder=WebApplication.CreateBuilder(Array.Empty(Of String)())
        builder.Logging.ClearProviders()
        Using k=RSA.Create(2048)
            Dim req As New CertificateRequest("CN=localhost",k,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1)
            Using sementara=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1),DateTimeOffset.UtcNow.AddDays(1)),
                  cert=X509CertificateLoader.LoadPkcs12(sementara.Export(X509ContentType.Pfx),Nothing,X509KeyStorageFlags.UserKeySet)
                builder.WebHost.ConfigureKestrel(Sub(opt) opt.Listen(IPAddress.Loopback,0,Sub(titik) titik.UseHttps(cert)))
                Dim app=builder.Build()
                Dim web As New WebRuang(New Layanan(login,daftar,staf,kunci),False)
                web.Pasang(app)
                app.StartAsync().GetAwaiter().GetResult()
                Try
                    Dim alamatTes As New Uri(app.Urls.Single().Replace("https://","wss://") & "/ruangkost")
                    Using ws As New ClientWebSocket(), batas As New CancellationTokenSource(TimeSpan.FromSeconds(10))
                        ws.Options.RemoteCertificateValidationCallback=Function(sender,c,chain,err) c IsNot Nothing AndAlso c.GetCertHashString()=cert.GetCertHashString()
                        ws.Options.Proxy=Nothing
                        ws.ConnectAsync(alamatTes,batas.Token).GetAwaiter().GetResult()
                        Using stream=WebSocketStream.Create(ws,WebSocketMessageType.Binary,False),
                              tutup=batas.Token.Register(AddressOf ws.Abort)
                            Kirim(stream,New Permintaan With {.Aksi="Sambung",.Kunci=staf})
                            Cek(Terima(Of Jawaban)(stream).Pengelola,"Server WebSocket TLS aktif dan membedakan kode peran")
                            Kirim(stream,New Permintaan With {.Aksi="Masuk",.Username="pemilik",.Sandi="contoh"})
                            Cek(Terima(Of Jawaban)(stream).Peran="Pemilik","Akun masuk dalam sesi WSS")
                            Kirim(stream,New Permintaan With {.Aksi="Bayar",.Nilai=3000D,.Metode="Tunai",.Id=1})
                            Cek(Terima(Of Jawaban)(stream).Kesalahan IsNot Nothing,"Penulisan oleh pemilik ditolak melalui WSS")
                            Kirim(stream,New Permintaan With {.Aksi="Pembayaran",.Bulan=Today})
                            Cek(Terima(Of Jawaban)(stream).Data.Baca().Rows.Count=1,"Tabel pembayaran diterima melalui WSS")
                        End Using
                    End Using
                Finally
                    app.StopAsync().GetAwaiter().GetResult()
                    app.DisposeAsync().AsTask().GetAwaiter().GetResult()
                End Try
            End Using
        End Using
    End Sub

    Private Sub CekVps(login As Func(Of String,String,SesiKost),daftar As Action(Of String,String,String,String,String))
        Ditolak(Of ArgumentException)(Sub() ProfilVps.Buat("192.168.2.3"),"VPS meminta alamat publik")
        Ditolak(Of ArgumentException)(Sub()
            Dim kode As New Undangan("RK3|example.com|abc|xyz")
        End Sub,"Kode VPS terpotong ditolak")
        Dim profil=ProfilVps.Buat("203.0.113.5")
        Dim salin=System.Text.Json.JsonSerializer.Deserialize(Of ProfilVps)(System.Text.Json.JsonSerializer.Serialize(profil))
        Dim baru=ProfilVps.Buat("203.0.113.6",salin)
        Cek(profil.Sandi.Count=4 AndAlso profil.Sandi.Values.Distinct().Count()=4 AndAlso Not profil.Sandi.Values.Contains("KostDemo10!"),"Empat sandi awal acak di VPS")
        Cek(profil.Pengelola<>profil.Penghuni AndAlso salin.Kode(True)=profil.Kode(True) AndAlso
            baru.Pengelola<>profil.Pengelola AndAlso baru.Penghuni<>profil.Penghuni AndAlso
            baru.Sandi("pemilik01")=profil.Sandi("pemilik01"),"Profil bertahan dan rotasi kode tidak mengubah sandi")
        Dim builder=WebApplication.CreateBuilder(Array.Empty(Of String)())
        builder.Logging.ClearProviders()
        Using cert=profil.BukaSertifikat()
            builder.WebHost.ConfigureKestrel(Sub(opt) opt.Listen(IPAddress.Loopback,0,Sub(titik) titik.UseHttps(cert)))
            Dim app=builder.Build()
            Dim web As New WebRuang(New Layanan(login,daftar,profil.Pengelola,profil.Penghuni),False)
            web.Pasang(app)
            app.StartAsync().GetAwaiter().GetResult()
            Try
                Dim port=New Uri(app.Urls.Single()).Port
                Dim kodeTamu=profil.Kode(False,True).Replace(":443|",":" & port & "|")
                Dim kodeStaf=profil.Kode(True,True).Replace(":443|",":" & port & "|")
                Dim tamu As New Undangan(kodeTamu)
                Dim pengelola As New Undangan(kodeStaf)
                Cek(tamu.Daring.Scheme="wss" AndAlso Not tamu.Daring.AbsoluteUri.Contains(tamu.Kunci),"Rahasia VPS tetap di luar URL")
                For Each teks In {kodeStaf.Replace(pengelola.Sidik,New String("0"c,64)),kodeStaf.Replace(pengelola.Kunci,New String("A"c,48))}
                    Dim salah As New Undangan(teks)
                    Ditolak(Of InvalidOperationException)(Sub()
                        Using sesi As New Klien(salah)
                        End Using
                    End Sub,"VPS menolak sidik atau kunci keliru")
                Next
                Using koneksi As New Klien(tamu)
                    koneksi.Daftar("Dina","081233344445","Ibu","dina","contoh")
                End Using
                Using a As New Klien(tamu),b As New Klien(pengelola),c As New Klien(pengelola)
                    Dim penghuni=a.Masuk("dina","contoh")
                    Dim petugas=b.Masuk("staf","contoh")
                    Dim pemilik=c.Masuk("pemilik","contoh")
                    Cek(penghuni.Peran="Penghuni" AndAlso petugas.Peran="Petugas" AndAlso pemilik.Peran="Pemilik","Tiga klien RK3 masuk ke server WSS yang sama")
                    Ditolak(Of InvalidOperationException)(Sub() penghuni.Penghuni(),"Sesi RK3 penghuni tidak bisa melihat daftar penghuni")
                    Cek(pemilik.Pembayaran(Today).Rows.Count=1,"Klien RK3 menerima tabel setelah penolakan pada sesi lain")
                End Using
            Finally
                app.StopAsync().GetAwaiter().GetResult()
                app.DisposeAsync().AsTask().GetAwaiter().GetResult()
            End Try
        End Using
    End Sub
End Module
