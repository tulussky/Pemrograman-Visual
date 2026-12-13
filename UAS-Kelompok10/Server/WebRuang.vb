Imports System.Net.WebSockets
Imports System.Threading
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Http

Friend Class WebRuang
    Private ReadOnly layanan As Layanan
    Private ReadOnly kapasitas As New SemaphoreSlim(20)
    Private ReadOnly melaluiProxy As Boolean

    Public Sub New(logika As Layanan, proxy As Boolean)
        layanan=logika
        melaluiProxy=proxy
    End Sub

    Public Sub Pasang(app As WebApplication)
        app.UseWebSockets(New WebSocketOptions With {.KeepAliveInterval=TimeSpan.FromSeconds(25)})
        app.Run(AddressOf TerimaKoneksi)
    End Sub

    Private Async Function TerimaKoneksi(konteks As HttpContext) As Task
        Dim req=konteks.Request
        If req.Path.Value="/" Then
            Await konteks.Response.WriteAsync("Server Ruang Kost aktif.")
            Return
        End If
        If req.Path.Value<>"/ruangkost" OrElse Not konteks.WebSockets.IsWebSocketRequest Then
            konteks.Response.StatusCode=404
            Return
        End If
        ' Hanya aktifkan mode proksi jika ingress HTTPS tepercaya membatasi akses ke proses ini.
        If Not req.IsHttps AndAlso Not (melaluiProxy AndAlso req.Headers("X-Forwarded-Proto").ToString()="https") Then
            konteks.Response.StatusCode=403
            Return
        End If
        If Not kapasitas.Wait(0) Then
            konteks.Response.StatusCode=503
            Return
        End If
        Try
            Using web=Await konteks.WebSockets.AcceptWebSocketAsync(),
                  stream=WebSocketStream.Create(web,WebSocketMessageType.Binary,False),
                  batas=CancellationTokenSource.CreateLinkedTokenSource(konteks.RequestAborted),
                  batal=batas.Token.Register(AddressOf web.Abort)
                batas.CancelAfter(TimeSpan.FromSeconds(15))
                ' Pelayanan sinkron per sesi, terpisah dari thread penerima Kestrel.
                Await Task.Factory.StartNew(Sub() layanan.Layani(stream,
                    Sub() batas.CancelAfter(TimeSpan.FromMinutes(30)),
                    Sub() batas.CancelAfter(TimeSpan.FromSeconds(30))),
                    CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default)
                If web.State=WebSocketState.Open Then
                    Await web.CloseOutputAsync(WebSocketCloseStatus.NormalClosure,"",batas.Token)
                End If
            End Using
        Catch ex As Exception
            ' Jangan mencatat isi pesan, kunci sambungan atau sandi.
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name)
        Finally
            kapasitas.Release()
        End Try
    End Function
End Class
