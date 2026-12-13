Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Data.SqlClient
Imports Microsoft.Extensions.Hosting

Module Program
    Private Function Kunci(nama As String) As String
        Dim nilai=Environment.GetEnvironmentVariable(nama)
        If nilai Is Nothing OrElse nilai.Length<>48 OrElse Not nilai.All(AddressOf Uri.IsHexDigit) Then
            Throw New InvalidOperationException("Siapkan " & nama & " berisi 48 karakter heksadesimal acak.")
        End If
        Return nilai.ToUpperInvariant()
    End Function

    Sub Main(args As String())
        If OperatingSystem.IsWindows() AndAlso args.Length=0 AndAlso
            String.IsNullOrEmpty(Environment.GetEnvironmentVariable("RK_SQL")) AndAlso Not Console.IsInputRedirected Then
            ServerVps.MenuUtama()
            Return
        End If
        If args.Length>0 AndAlso args(0).StartsWith("--vps",StringComparison.Ordinal) Then
            If Not OperatingSystem.IsWindows() Then
                Console.Error.WriteLine("Mode VPS LocalDB memerlukan Windows x64.")
                Environment.ExitCode=1
                Return
            End If
            Try
                ServerVps.Jalankan(args)
            Catch ex As Exception
                Console.Error.WriteLine("Ruang Kost VPS gagal. " & ex.Message)
                Environment.ExitCode=1
            End Try
            Return
        End If
        Dim staf=Kunci("RK_PENGELOLA"), penghuni=Kunci("RK_PENGHUNI")
        If staf=penghuni Then Throw New InvalidOperationException("Kedua kunci harus berbeda.")
        Dim sql=Environment.GetEnvironmentVariable("RK_SQL")
        If String.IsNullOrWhiteSpace(sql) Then Throw New InvalidOperationException("Siapkan RK_SQL di pengaturan server.")
        Dim db As Database
        If sql="LocalDB" AndAlso OperatingSystem.IsWindows() Then
            db=New Database()
            db.Prepare()
        Else
            Dim tujuan As New SqlConnectionStringBuilder(sql)
            If String.IsNullOrWhiteSpace(tujuan.InitialCatalog) OrElse
               {"master","tempdb","model","msdb"}.Contains(tujuan.InitialCatalog.ToLowerInvariant()) Then
                Throw New InvalidOperationException("Pilih database khusus Ruang Kost.")
            End If
            tujuan.Encrypt=SqlConnectionEncryptOption.Mandatory
            tujuan.TrustServerCertificate=False
            db=New Database(tujuan.ConnectionString)
            db.SiapkanSkema()
        End If
        Dim layanan As New Layanan(AddressOf db.Login,AddressOf db.TambahPenghuni,staf,penghuni)
        Dim app=WebApplication.CreateBuilder(args).Build()
        Dim web As New WebRuang(layanan,Environment.GetEnvironmentVariable("RK_PROXY_HTTPS")="1")
        web.Pasang(app)
        app.Run()
    End Sub
End Module
