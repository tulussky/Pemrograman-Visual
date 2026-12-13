Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient
Imports RuangKost

Module Program
    <STAThread>
    Sub Main(args As String())
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
        Application.EnableVisualStyles()
        CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("id-ID")
        UjiKamar.Periksa()
        If args.Contains("--kamar") Then Return
        CekKalender()
        If args.Contains("--kalender") Then Return
        Dim folder=Path.Combine(Directory.GetCurrentDirectory(),"Screenshot",DateTime.Now.ToString("yyyyMMdd-HHmmss"))
        Directory.CreateDirectory(folder)
        Dim namaDb="RuangKost_Foto_" & Guid.NewGuid().ToString("N")
        Dim config As New SqlConnectionStringBuilder(Database.Lokal) With {.InitialCatalog=namaDb}
        Dim db As New Database(config.ConnectionString)
        db.Prepare()
        Try
            Using login As New LoginForm(db)
                login.Show()
                Foto(login,folder,"01-login")
                TataLetak.Periksa(login)
            End Using
            Using petugas As New UtamaForm(db.Login("petugas01","KostDemo10!"))
                petugas.Show()
                Buka(petugas,"Denah kamar")
                Foto(petugas,folder,"02-denah")
                Buka(petugas,"Data penghuni")
                Foto(petugas,folder,"03-penghuni")
                Buka(petugas,"Tagihan")
                Foto(petugas,folder,"04-tagihan")
                TataLetak.UjiHalaman(petugas)
            End Using
            Using pemilik As New UtamaForm(db.Login("pemilik01","KostDemo10!"))
                pemilik.Show()
                Buka(pemilik,"Laporan bulanan")
                Foto(pemilik,folder,"05-laporan")
                TataLetak.UjiHalaman(pemilik)
            End Using
            Using penghuni As New UtamaForm(db.Login("alya","KostDemo10!"))
                penghuni.Show()
                Foto(penghuni,folder,"06-kost-saya")
                TataLetak.UjiHalaman(penghuni)
            End Using
            Dim laporan=Path.Combine(Directory.GetCurrentDirectory(),"Laporan.html")
            If File.Exists(laporan) Then
                Dim lampiran As New System.Text.StringBuilder("<section class='page'><header>RUANG KOST · DOKUMENTASI WINDOWS</header><h2>Tampilan aplikasi</h2>")
                For Each berkas In Directory.GetFiles(folder,"*.png").OrderBy(Function(x) x)
                    Dim jalur=Path.GetRelativePath(Directory.GetCurrentDirectory(),berkas).Replace(Path.DirectorySeparatorChar,"/"c)
                    lampiran.Append("<figure><img src='" & jalur & "'><figcaption>" & Path.GetFileNameWithoutExtension(berkas) & "</figcaption></figure>")
                Next
                lampiran.Append("</section>")
                Dim laporanBaru=Path.Combine(folder,"Laporan-dengan-screenshot.html")
                Dim html=File.ReadAllText(laporan).Replace("<!-- HASIL_TANGKAPAN -->",lampiran.ToString())
                html=html.Replace("<head>","<head><base href='../../'>")
                File.WriteAllText(laporanBaru,html)
            End If
            Console.WriteLine("Enam gambar tersimpan di " & folder)
        Finally
            SqlConnection.ClearAllPools()
            config.InitialCatalog="master"
            Using conn As New SqlConnection(config.ConnectionString), drop As New SqlCommand("DROP DATABASE [" & namaDb & "]",conn)
                conn.Open()
                drop.ExecuteNonQuery()
            End Using
        End Try
    End Sub

    Private Sub CekKalender()
        Dim hari=Date.Today
        Dim sejak=hari.AddDays(-8)
        Using f As New EditorForm("Akhiri sewa")
            Dim tanggal=f.Tanggal("Tanggal keluar",sejak)
            f.Show()
            Application.DoEvents()
            If tanggal.Value.Date<>hari OrElse tanggal.MaxDate.Date<>hari OrElse tanggal.MinDate.Date<>sejak Then
                Throw New InvalidOperationException("Batas atau nilai awal kalender salah.")
            End If
            tanggal.Value=sejak
            If tanggal.Value.Date<>sejak Then Throw New InvalidOperationException("Tanggal keluar tidak bisa dipilih.")
            TataLetak.Periksa(f)
            Console.WriteLine("Lulus - Nilai awal hari ini dan batas tanggal keluar")
        End Using
        Using f As New EditorForm("Ubah tanggal")
            Dim masuk=f.Tanggal("Tanggal masuk",tersimpan:=New Date(2024,2,8))
            Dim keluar=f.Tanggal("Tanggal keluar",tersimpan:=New Date(2024,2,29))
            f.Show()
            Application.DoEvents()
            If masuk.Value.Date<>New Date(2024,2,8) OrElse masuk.MinDate.Date<>New Date(2024,2,1) OrElse
               keluar.MaxDate.Date<>New Date(2024,2,29) OrElse keluar.Value.Date<>New Date(2024,2,29) Then
                Throw New InvalidOperationException("Pemilihan tanggal dalam bulan asli tidak sesuai.")
            End If
            TataLetak.Periksa(f)
            Console.WriteLine("Lulus - Kalender koreksi memuat tanggal asli termasuk tahun kabisat")
        End Using
        For Each awal As Date? In New Date?(){Nothing,hari.AddMonths(2),hari.AddDays(-1)}
            Using f As New EditorForm("Ubah tanggal")
                Dim masuk=f.Tanggal("Tanggal masuk",tersimpan:=sejak)
                Dim rencana=f.RencanaKeluar(masuk,awal)
                f.Show()
                Application.DoEvents()
                Dim kotak=Anak(f).OfType(Of CheckBox)().Single()
                If rencana.Enabled<>awal.HasValue OrElse rencana.Value.Date<>If(awal,hari) Then Throw New Exception("Jadwal awal salah")
                kotak.Checked=True
                rencana.Value=hari.AddYears(1)
                If Not rencana.Enabled OrElse rencana.Value.Date<>hari.AddYears(1) OrElse rencana.MinDate.Date<>sejak Then
                    Throw New Exception("Tidak bisa menjadwalkan tanggal mendatang")
                End If
                kotak.Checked=False
                If rencana.Enabled Then Throw New Exception("Pembatalan jadwal gagal")
                TataLetak.Periksa(f)
                Console.WriteLine("Lulus - Rencana keluar opsional, dapat dijadwalkan tahun depan dan dibatalkan")
            End Using
        Next
    End Sub

    Private Iterator Function Anak(parent As Control) As IEnumerable(Of Control)
        For Each item As Control In parent.Controls
            Yield item
            For Each nested In Anak(item)
                Yield nested
            Next
        Next
    End Function

    Private Sub Buka(form As Form, tujuan As String)
        Anak(form).OfType(Of Button)().Single(Function(b) b.Text=tujuan).PerformClick()
        Application.DoEvents()
    End Sub

    Private Sub Foto(form As Form, folder As String, nama As String)
        form.Activate()
        form.Refresh()
        Application.DoEvents()
        Using gambar As New Bitmap(form.ClientSize.Width,form.ClientSize.Height)
            Using g=Graphics.FromImage(gambar)
                g.CopyFromScreen(form.PointToScreen(Point.Empty),Point.Empty,form.ClientSize)
            End Using
            gambar.Save(Path.Combine(folder,nama & ".png"),ImageFormat.Png)
        End Using
    End Sub
End Module
