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
End Module
