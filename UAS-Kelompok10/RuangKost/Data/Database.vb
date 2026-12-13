Imports System.Data
Imports System.IO
Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient

Friend Class DbUnit
    Private ReadOnly conn As SqlConnection
    Private ReadOnly tx As SqlTransaction

    Public Sub New(connection As SqlConnection, transaction As SqlTransaction)
        conn = connection
        tx = transaction
    End Sub

    Private Function Command(sql As String, args As Object()) As SqlCommand
        Dim cmd As New SqlCommand(sql, conn, tx)
        For i = 0 To args.Length - 1
            cmd.Parameters.AddWithValue("@p" & i, If(args(i), DBNull.Value))
        Next
        Return cmd
    End Function

    Public Function Rows(sql As String, ParamArray args As Object()) As DataTable
        Using cmd = Command(sql, args), reader = cmd.ExecuteReader()
            Dim result As New DataTable()
            result.Load(reader)
            Return result
        End Using
    End Function

    Public Function Exec(sql As String, ParamArray args As Object()) As Integer
        Using cmd = Command(sql, args)
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray args As Object()) As Object
        Using cmd = Command(sql, args)
            Return cmd.ExecuteScalar()
        End Using
    End Function
End Class

Friend Class Database
    Private perubahan As Long
    Public ReadOnly Property Revisi As Long
        Get
            Return System.Threading.Interlocked.Read(perubahan)
        End Get
    End Property

    Private ReadOnly connectionString As String
    Public Const Lokal As String = "Server=(localdb)\MSSQLLocalDB;Database=RuangKostK10;Integrated Security=True;Encrypt=False;Connect Timeout=20"

    Public Sub New(Optional settings As String = Lokal)
        connectionString = settings
    End Sub

    Public Sub Prepare(Optional sandiAwal As IReadOnlyDictionary(Of String,String)=Nothing)
        Dim config As New SqlConnectionStringBuilder(connectionString)
        Dim catalog = config.InitialCatalog
        config.InitialCatalog = "master"
        Using conn As New SqlConnection(config.ConnectionString)
            conn.Open()
            Dim master As New DbUnit(conn, Nothing)
            master.Exec("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@p0,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=15000;
                IF @r<0 THROW 51000,'Database sedang disiapkan. Coba kembali.',1;", "RuangKost.Init." & catalog)
            Try
                master.Exec("IF DB_ID(@p0) IS NULL BEGIN DECLARE @s nvarchar(300)='CREATE DATABASE '+QUOTENAME(@p0); EXEC(@s); END", catalog)
            Finally
                master.Exec("EXEC sys.sp_releaseapplock @Resource=@p0,@LockOwner='Session'", "RuangKost.Init." & catalog)
            End Try
        End Using
        SiapkanSkema(sandiAwal)
    End Sub

    ' Database cloud sudah dibuat oleh penyedia. Tidak perlu akses ke master.
    Public Sub SiapkanSkema(Optional sandiAwal As IReadOnlyDictionary(Of String,String)=Nothing)
        Write(Sub(u)
                  If CInt(u.Scalar("SELECT COUNT(*) FROM sys.extended_properties WHERE class=0 AND name='RuangKostV1'")) > 0 Then Return
                  If CInt(u.Scalar("SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0")) > 0 Then Throw New InvalidOperationException("Nama database sudah digunakan oleh database lain.")
                  Dim assembly = GetType(Database).Assembly
                  For Each script In {"01_Skema.sql", "02_Contoh.sql"}
                      Dim resource = assembly.GetManifestResourceNames().Single(Function(n) n.EndsWith("." & script, StringComparison.Ordinal))
                      Using reader As New StreamReader(assembly.GetManifestResourceStream(resource))
                          For Each batch In Regex.Split(reader.ReadToEnd(), "(?im)^\s*GO\s*$")
                              If batch.Trim().Length > 0 Then u.Exec(batch)
                          Next
                      End Using
                  Next
                  If sandiAwal IsNot Nothing Then
                      ' Data contoh dan sandi privat VPS dibuat di dalam satu transaksi.
                      For Each nama In {"pemilik01","petugas01","alya","bima"}
                          Dim salt=RandomNumberGenerator.GetBytes(16)
                          Dim sandi=sandiAwal(nama)
                          If String.IsNullOrWhiteSpace(sandi) OrElse sandi.Length<16 Then Throw New ArgumentException("Sandi awal VPS tidak valid.")
                          If u.Exec("UPDATE dbo.Pengguna SET Salt=@p0, PasswordHash=@p1 WHERE Username=@p2",salt,Hash(sandi,salt),nama)<>1 Then
                              Throw New InvalidOperationException("Akun awal VPS tidak lengkap.")
                          End If
                      Next
                  End If
                  u.Exec("EXEC sys.sp_addextendedproperty 'RuangKostV1', 1")
              End Sub)
    End Sub

    Public Function Read(sql As String, ParamArray args As Object()) As DataTable
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Return New DbUnit(conn, Nothing).Rows(sql, args)
        End Using
    End Function

    Public Sub Write(action As Action(Of DbUnit))
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using tx = conn.BeginTransaction()
                Dim u As New DbUnit(conn, tx)
                u.Exec("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource='RuangKost.Write',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
                        IF @r<0 THROW 51000,'Database sedang digunakan. Silakan coba lagi.',1;")
                action(u)
                tx.Commit()
                System.Threading.Interlocked.Increment(perubahan)
            End Using
        End Using
    End Sub

    Public Shared Sub ValidasiPenghuni(nama As String, hp As String, darurat As String, username As String,
                                      sandi As String, Optional ubah As Boolean=False)
        If String.IsNullOrWhiteSpace(nama) OrElse nama.Trim().Length>90 Then Throw New ArgumentException("Isi nama lengkap, maksimal 90 karakter.")
        If Not Regex.IsMatch(hp.Trim(), "^\+?[0-9]{8,15}$") Then Throw New ArgumentException("Nomor HP harus terdiri dari 8 sampai 15 digit.")
        If String.IsNullOrWhiteSpace(darurat) OrElse darurat.Trim().Length>90 Then Throw New ArgumentException("Isi kontak darurat, maksimal 90 karakter.")
        If Not Regex.IsMatch(username.Trim(),"^[A-Za-z0-9._-]{3,40}$") Then Throw New ArgumentException("Username harus berisi 3–40 huruf, angka, titik, garis bawah, atau tanda hubung.")
        If ubah AndAlso sandi="" Then Return
        If String.IsNullOrWhiteSpace(sandi) OrElse sandi.Length<8 OrElse sandi.Length>128 Then Throw New ArgumentException("Gunakan kata sandi 8–128 karakter yang tidak hanya berisi spasi.")
    End Sub

    ' Pendaftaran hanya boleh membuat identitas baru, tanpa memilih peran, kamar atau ID penghuni.
    Public Sub TambahPenghuni(nama As String, hp As String, darurat As String, username As String, sandi As String)
        ValidasiPenghuni(nama,hp,darurat,username,sandi)
        Dim salt=RandomNumberGenerator.GetBytes(16)
        Dim hashSandi=Hash(sandi,salt)
        Dim nomor=hp.Trim()
        Write(Sub(u)
                  If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.Pengguna WHERE Username=@p0",username.Trim()))>0 Then
                      Throw New InvalidOperationException("Username sudah dipakai. Pilih username lain atau masuk dengan akun yang ada.")
                  End If
                  PastikanNomorTersedia(u,nomor,0)
                  Dim id=CInt(u.Scalar("INSERT dbo.Penghuni(NamaLengkap,NoHP,KontakDarurat) OUTPUT inserted.PenghuniID VALUES(@p0,@p1,@p2)",nama.Trim(),nomor,darurat.Trim()))
                  u.Exec("INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES(@p0,@p1,'Penghuni',@p2,@p3,@p4)",username.Trim(),nama.Trim(),id,salt,hashSandi)
              End Sub)
    End Sub

    Friend Shared Sub PastikanNomorTersedia(u As DbUnit,nomor As String,id As Integer)
        Dim nasional=nomor.TrimStart("+"c)
        If nasional.StartsWith("62") Then nasional="0" & nasional.Substring(2)
        Dim internasional=If(nasional.StartsWith("0"),"62" & nasional.Substring(1),nasional)
        If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.Penghuni WHERE PenghuniID<>@p0 AND NoHP IN (@p1,@p2,@p3,@p4)",id,nomor,nasional,internasional,"+" & internasional))>0 Then
            Throw New InvalidOperationException("Nomor HP sudah terdaftar. Gunakan akun yang ada atau hubungi petugas.")
        End If
    End Sub

    Public Function Login(username As String, password As String) As Kost
        Dim data = Read("SELECT * FROM dbo.Pengguna WHERE Aktif=1 AND Username=@p0", username.Trim())
        If data.Rows.Count <> 1 Then Return Nothing
        Dim r = data.Rows(0)
        Dim actual = Hash(password, DirectCast(r("Salt"), Byte()))
        If Not CryptographicOperations.FixedTimeEquals(actual, DirectCast(r("PasswordHash"), Byte())) Then Return Nothing
        Return New Kost(Me, CInt(r("PenggunaID")), CStr(r("NamaLengkap")), CStr(r("Peran")), If(r.IsNull("PenghuniID"), 0, CInt(r("PenghuniID"))))
    End Function

    Public Shared Function Hash(password As String, salt As Byte()) As Byte()
        Return Rfc2898DeriveBytes.Pbkdf2(password, salt, 210000, HashAlgorithmName.SHA256, 32)
    End Function
End Class
