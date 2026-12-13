Imports Microsoft.Data.SqlClient
Imports Microsoft.Win32

Friend Partial Class LoginForm
    Inherits Form
    Private ReadOnly db As Database
    Private ReadOnly pengguna As New TextBox With {.PlaceholderText="Username",.Width=300,.MaxLength=40}
    Private ReadOnly sandi As New TextBox With {.PlaceholderText="Kata sandi",.Width=300,.UseSystemPasswordChar=True,.MaxLength=128}
    Private ReadOnly pesan As Label = Tulisan("",10)
    Private siap As Boolean
    Private ReadOnly status As Label=Tulisan("",10)
    Private ReadOnly daftar As Button=Tombol("Daftar akun penghuni",AddressOf DaftarAkun)
    Private pusatAktif As Pusat
    Private tujuan As Undangan
    Private aksesStaf As Boolean

    Public Sub New(database As Database)
        SuspendLayout()
        AutoScaleDimensions=New SizeF(96,96)
        AutoScaleMode=AutoScaleMode.Dpi
        db=database
        Text="Ruang Kost • Masuk"
        Font=Huruf(11)
        StartPosition=FormStartPosition.CenterScreen
        FormBorderStyle=FormBorderStyle.FixedDialog
        MaximizeBox=False
        ClientSize=New Size(812,425)
        BackColor=Color.White
        Dim brand As New Panel With {.Dock=DockStyle.Left,.Width=365,.BackColor=Hutan}
        Dim kediaman As New PictureBox With {.Image=Aset("rumah.jpg"),.SizeMode=PictureBoxSizeMode.Zoom,.Bounds=New Rectangle(0,132,365,217)}
        Dim mark=Tulisan("Ruang Kost",27,True)
        mark.Location=New Point(28,49)
        mark.ForeColor=Color.White
        Dim line As New Panel With {.Size=New Size(40,4),.Location=New Point(31,34),.BackColor=Aksen}
        status.AutoSize=False
        status.AutoEllipsis=True
        status.Bounds=New Rectangle(31,98,323,31)
        status.ForeColor=Color.White
        Dim sambung=Tombol("Koneksi antar laptop",AddressOf PilihKoneksi)
        sambung.Anchor=AnchorStyles.Top Or AnchorStyles.Left
        sambung.Location=New Point(31,363)
        sambung.MinimumSize=New Size(300,39)
        sambung.ForeColor=Hijau
        brand.Controls.AddRange({mark,line,status,kediaman,sambung})
        Dim entry As New FlowLayoutPanel With {.Dock=DockStyle.Fill,.FlowDirection=FlowDirection.TopDown,.WrapContents=False,.Padding=New Padding(52,32,15,12)}
        Dim masuk=Tombol("Masuk",AddressOf Buka,True)
        masuk.MinimumSize=New Size(300,40)
        daftar.MinimumSize=masuk.MinimumSize
        daftar.ForeColor=Hijau
        entry.Controls.AddRange({Tulisan("Masuk ke akun",22,True),Tulisan("Username",10,True),pengguna,Tulisan("Kata sandi",10,True),sandi,masuk,daftar,pesan})
        pesan.MaximumSize=New Size(345,90)
        pesan.ForeColor=Color.Maroon
        entry.AutoScroll=True
        Controls.Add(entry)
        Controls.Add(brand)
        AcceptButton=masuk
        PerbaruiKoneksi()
        AddHandler FormClosing,Sub(sender,e)
            If pusatAktif IsNot Nothing AndAlso e.CloseReason=CloseReason.UserClosing Then
                e.Cancel=Not Konfirmasi("Menutup aplikasi akan memutus semua laptop dari pusat ini. Lanjutkan?")
            End If
        End Sub
        AddHandler Disposed,Sub() pusatAktif?.Dispose()
        ResumeLayout(True)
    End Sub

    Private Shared Function LocalDbTerpasang() As Boolean
        Using versi = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions")
            Return versi IsNot Nothing AndAlso versi.SubKeyCount > 0
        End Using
    End Function

    Private Sub PanduanLocalDb()
        Const url As String = "https://download.microsoft.com/download/3/8/d/38de7036-2433-4207-8eae-06e247e17b25/SqlLocalDB.msi"
        sandi.Clear()
        pesan.ForeColor=Color.Maroon
        pesan.Text = "Pasang SQL Server Express LocalDB, lalu buka kembali Ruang Kost."
        Dim petunjuk = "Ruang Kost memerlukan SQL Server Express LocalDB untuk menyimpan data di komputer ini." &
                       vbCrLf & vbCrLf & "Buka unduhan resmi Microsoft? Setelah selesai, jalankan SqlLocalDB.msi, ikuti petunjuk pemasangan, lalu buka kembali Ruang Kost."
        If MessageBox.Show(Me, petunjuk, "Pasang LocalDB", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
            Process.Start(New ProcessStartInfo(url) With {.UseShellExecute = True})
        End If
    End Sub

    Private Function Siapkan() As Boolean
        If siap Then Return True
        Try
            db.Prepare()
            siap=True
            Return True
        Catch ex As SqlException When Not LocalDbTerpasang()
            PanduanLocalDb()
            Return False
        End Try
    End Function

    Private Sub DaftarAkun()
        Using f As New EditorForm("Daftar akun penghuni")
            f.Keterangan("Setelah mendaftar, masuk dengan akun baru. Petugas akan menetapkan kamar dan memulai sewa.")
            Dim nama=f.Isian("Nama lengkap","",90)
            Dim hp=f.Isian("Nomor HP","",16)
            hp.PlaceholderText="Contoh 081234567890"
            Dim darurat=f.Isian("Kontak darurat","",90)
            darurat.PlaceholderText="Nama dan nomor yang bisa dihubungi"
            Dim akun=f.Isian("Username","",40)
            akun.PlaceholderText="3–40 karakter, tanpa spasi"
            Dim baru=f.Isian("Kata sandi","",128,True)
            baru.PlaceholderText="Minimal 8 karakter"
            Dim ulang=f.Isian("Ulangi kata sandi","",128,True)
            Dim lihat=f.Centang("Tampilkan sandi",False)
            AddHandler lihat.CheckedChanged,Sub()
                baru.UseSystemPasswordChar=Not lihat.Checked
                ulang.UseSystemPasswordChar=Not lihat.Checked
            End Sub
            f.Jalankan(Me,Sub()
                If baru.Text<>ulang.Text Then Throw New ArgumentException("Kedua kata sandi harus sama.")
                Database.ValidasiPenghuni(nama.Text,hp.Text,darurat.Text,akun.Text,baru.Text)
                If tujuan Is Nothing Then
                    If Not Siapkan() Then Throw New OperationCanceledException()
                    db.TambahPenghuni(nama.Text,hp.Text,darurat.Text,akun.Text,baru.Text)
                Else
                    Using jaringan As New Klien(tujuan)
                        jaringan.Daftar(nama.Text,hp.Text,darurat.Text,akun.Text,baru.Text)
                    End Using
                End If
            End Sub,"Daftar")
            If f.DialogResult<>DialogResult.OK Then Return
            pengguna.Text=akun.Text.Trim()
            sandi.Clear()
            pesan.ForeColor=Hijau
            pesan.Text="Akun berhasil dibuat. Masukkan kata sandi untuk masuk."
            sandi.Focus()
        End Using
    End Sub

    Private Sub Buka()
        pesan.ForeColor=Color.Maroon
        If pengguna.Text.Trim()="" OrElse sandi.Text="" Then
            pesan.Text="Isi username dan kata sandi."
            Return
        End If
        Dim jaringan As Klien=Nothing
        Try
            UseWaitCursor=True
            Dim sesi As SesiKost
            If tujuan Is Nothing Then
                If Not Siapkan() Then Return
                sesi=db.Login(pengguna.Text,sandi.Text)
            Else
                jaringan=New Klien(tujuan)
                sesi=jaringan.Masuk(pengguna.Text,sandi.Text)
            End If
            UseWaitCursor=False
            If sesi Is Nothing Then
                pesan.Text="Username atau kata sandi tidak sesuai."
                sandi.SelectAll()
                sandi.Focus()
                Return
            End If
            sandi.Clear()
            pesan.Text=""
            Using utama As New UtamaForm(sesi,If(pusatAktif Is Nothing AndAlso tujuan Is Nothing,"",status.Text))
                Hide()
                Try
                    utama.ShowDialog()
                Finally
                    Show()
                    pengguna.Clear()
                    pengguna.Focus()
                End Try
            End Using
        Finally
            UseWaitCursor=False
            jaringan?.Dispose()
        End Try
    End Sub
End Class
