Imports System.Net
Imports System.Net.NetworkInformation

Friend Partial Class LoginForm
    Private Sub PerbaruiKoneksi()
        If pusatAktif IsNot Nothing Then
            status.Text="Pusat aktif   •   " & pusatAktif.Alamat.ToString()
        ElseIf tujuan IsNot Nothing Then
            Dim alamat=If(tujuan.Daring Is Nothing,tujuan.Alamat.ToString(),tujuan.Daring.Host)
            status.Text=If(aksesStaf,"Pengelola","Penghuni") & "   •   " & alamat
        Else
            status.Text="Lokal   •   Hanya laptop ini"
        End If
        daftar.Enabled=tujuan Is Nothing OrElse Not aksesStaf
        pengguna.Clear()
        sandi.Clear()
        pesan.Text=""
    End Sub

    Private Shared Function AlamatTersedia() As List(Of KeyValuePair(Of String,IPAddress))
        Dim daftarIp As New List(Of KeyValuePair(Of String,IPAddress))()
        For Each kartu In NetworkInterface.GetAllNetworkInterfaces()
            If kartu.OperationalStatus<>OperationalStatus.Up Then Continue For
            For Each entri In kartu.GetIPProperties().UnicastAddresses
                Dim ip=entri.Address
                If Undangan.Privat(ip) AndAlso Not IPAddress.IsLoopback(ip) Then
                    daftarIp.Add(New KeyValuePair(Of String,IPAddress)(ip.ToString() & "   •   " & kartu.Name,ip))
                End If
            Next
        Next
        Return daftarIp
    End Function

    Private Sub PilihKoneksi()
        Using f As New DialogKoneksi()
            If pusatAktif IsNot Nothing Then
                f.Judul("Laptop pusat aktif")
                f.Detail("Bagikan kode sesuai peran lewat pesan pribadi. Biarkan aplikasi tetap terbuka di laptop ini.")
                f.Kode("Penghuni  •  Daftar atau masuk",pusatAktif.KodePenghuni)
                f.Kode("Pengelola  •  Khusus pemilik dan petugas",pusatAktif.KodePengelola)
                f.Detail("Kode berubah setiap kali pusat dimulai. Di laptop lain, pilih Koneksi antar laptop lalu tempel kode dan tekan Gabung.")
                f.Aksi("Selesai",Sub() f.Close(),"Hentikan pusat",Sub()
                    If Not Konfirmasi("Putuskan semua laptop dan hentikan berbagi data?") Then Return
                    pusatAktif.Dispose()
                    pusatAktif=Nothing
                    PerbaruiKoneksi()
                    f.Close()
                End Sub)
            ElseIf tujuan IsNot Nothing Then
                f.Judul(If(tujuan.Daring Is Nothing,"Jaringan lokal","Server online"))
                f.Detail(status.Text)
                f.Detail("Tekan F5 setelah ada perubahan dari laptop lain. Untuk memakai kode baru atau kembali ke data lokal, putuskan sambungan ini.")
                f.Aksi("Kembali",Sub() f.Close(),"Putuskan sambungan",Sub()
                    tujuan=Nothing
                    aksesStaf=False
                    PerbaruiKoneksi()
                    f.Close()
                End Sub)
            Else
                f.Judul("Koneksi antar laptop")
                f.Detail("Tempel kode RK3 dari Windows VPS atau RK2 dari server berdomain. Gunakan RK1 untuk demo lewat Wi-Fi yang sama.")
                f.Subjudul("Gabung ke server")
                Dim kode=f.Masukan()
                kode.Height=kode.Font.Height*3+f.LogicalToDeviceUnits(9)
                kode.PlaceholderText="Tempel kode sambungan dari pengelola"
                f.Aksi("Gabung",Sub()
                    Dim undang As New Undangan(kode.Text)
                    If undang.Daring IsNot Nothing AndAlso Not Konfirmasi("Sambungkan aplikasi ke " & undang.Daring.Authority & "? Lanjutkan hanya jika alamat ini milik pengelola yang kamu kenal.") Then Return
                    f.UseWaitCursor=True
                    Try
                        Using uji As New Klien(undang)
                            aksesStaf=uji.Pengelola
                        End Using
                    Finally
                        f.UseWaitCursor=False
                    End Try
                    tujuan=undang
                    PerbaruiKoneksi()
                    f.Close()
                End Sub)
                f.Subjudul("Alternatif untuk demo lokal")
                f.Detail("Tanpa server online, satu laptop dapat membagikan LocalDB. Pilih jaringan privat yang dipakai bersama.")
                Dim jaringan=AlamatTersedia()
                If jaringan.Count>0 Then
                    Dim alamat=f.Pilihan(jaringan.Select(Function(j) j.Key).ToArray())
                    f.Aksi("Mulai sebagai pusat",Sub()
                        f.UseWaitCursor=True
                        Try
                            If Not Siapkan() Then Return
                            pusatAktif=New Pusat(jaringan(alamat.SelectedIndex).Value,db)
                            PerbaruiKoneksi()
                            f.DialogResult=DialogResult.OK
                        Finally
                            f.UseWaitCursor=False
                        End Try
                    End Sub)
                Else
                    f.Detail("Alamat privat belum ditemukan. Hubungkan Wi-Fi lalu buka kembali menu ini.")
                End If
            End If
            If f.ShowDialog(Me)<>DialogResult.OK Then Return
        End Using
        ' Tampilkan kode segera sesudah pusat berhasil dimulai.
        PilihKoneksi()
    End Sub
End Class

Friend Class DialogKoneksi
    Inherits Form
    Private ReadOnly isi As New FlowLayoutPanel With {.Dock=DockStyle.Fill,.FlowDirection=FlowDirection.TopDown,.WrapContents=False,.AutoScroll=True}
    Private ReadOnly lebar As Integer

    Public Sub New()
        Text="Ruang Kost • Koneksi antar laptop"
        StartPosition=FormStartPosition.CenterParent
        Font=Huruf(10)
        BackColor=Kertas
        FormBorderStyle=FormBorderStyle.FixedDialog
        MinimizeBox=False
        MaximizeBox=False
        AutoScaleMode=AutoScaleMode.None
        Dim area=Screen.FromControl(Me).WorkingArea
        ClientSize=New Size(Math.Min(area.Width-30,Px(584)),Math.Min(area.Height-Px(54),Px(452)))
        isi.Padding=New Padding(Px(22),Px(16),Px(12),Px(14))
        lebar=ClientSize.Width-Px(64)
        Controls.Add(isi)
        AddHandler Shown,Sub()
            Dim tinggi=isi.Controls.Cast(Of Control)().Sum(Function(c) c.Height+c.Margin.Vertical)
            ClientSize=New Size(ClientSize.Width,Math.Min(ClientSize.Height,tinggi+isi.Padding.Vertical+Px(6)))
        End Sub
    End Sub

    Private Function Px(n As Integer) As Integer
        Return LogicalToDeviceUnits(n)
    End Function

    Public Sub Judul(teks As String)
        isi.Controls.Add(Tulisan(teks,18,True))
    End Sub

    Public Sub Subjudul(teks As String)
        Dim label=Tulisan(teks,11,True)
        label.Margin=New Padding(0,Px(12),0,Px(4))
        isi.Controls.Add(label)
    End Sub

    Public Sub Detail(teks As String)
        Dim label=Tulisan(teks,10)
        label.MaximumSize=New Size(lebar,0)
        label.ForeColor=Redup
        isi.Controls.Add(label)
    End Sub

    Public Function Masukan() As TextBox
        Dim t As New TextBox With {.Width=lebar,.MaxLength=240,.AccessibleName="Kode sambungan"}
        t.Font=New Font("Consolas",9.5F)
        t.Multiline=True
        t.WordWrap=True
        t.Height=t.Font.Height*2+Px(9)
        isi.Controls.Add(t)
        Return t
    End Function

    Public Function Pilihan(nama As String()) As ComboBox
        Dim t As New ComboBox With {.Width=lebar,.DropDownStyle=ComboBoxStyle.DropDownList,.AccessibleName="Alamat laptop pusat"}
        t.Items.AddRange(nama)
        t.SelectedIndex=0
        isi.Controls.Add(t)
        Return t
    End Function

    Public Sub Kode(label As String,nilai As String)
        Subjudul(label)
        Dim t=Masukan()
        t.AccessibleName=label
        t.ReadOnly=True
        t.Text=nilai
        t.TabStop=False
        Dim salin=Tombol(If(label.StartsWith("Penghuni"),"Salin kode penghuni","Salin kode pengelola"),Sub()
            Clipboard.SetText(nilai)
            t.Focus()
            t.SelectAll()
        End Sub)
        isi.Controls.Add(salin)
    End Sub

    Public Sub Aksi(nama As String, jalan As Action,Optional kedua As String="",Optional lainnya As Action=Nothing)
        Dim bar As New FlowLayoutPanel With {.AutoSize=True,.AutoSizeMode=AutoSizeMode.GrowAndShrink,.Margin=Padding.Empty,.MaximumSize=New Size(lebar,0)}
        Dim utama=Tombol(nama,jalan,True)
        bar.Controls.Add(utama)
        If lainnya IsNot Nothing Then bar.Controls.Add(Tombol(kedua,lainnya))
        If AcceptButton Is Nothing Then AcceptButton=utama
        isi.Controls.Add(bar)
    End Sub
End Class
