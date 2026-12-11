Friend Partial Class UtamaForm
    Inherits Form
    Private ReadOnly sesi As Kost
    Private ReadOnly isi As New Panel With {.Dock=DockStyle.Fill,.Padding=New Padding(26,20,24,16),.BackColor=Kertas}
    Private ReadOnly navigasi As New FlowLayoutPanel With {.Dock=DockStyle.Fill,.FlowDirection=FlowDirection.TopDown,.WrapContents=False,.AutoScroll=True}
    Private halaman As String
    Private periodeLaporan As Date=Date.Today

    Public Sub New(akun As Kost)
        sesi=akun
        Text="Ruang Kost • " & sesi.Peran
        Font=Huruf(10)
        StartPosition=FormStartPosition.CenterScreen
        MinimumSize=New Size(890,580)
        Size=New Size(Math.Min(1280,Screen.FromControl(Me).WorkingArea.Width),Math.Min(845,Screen.FromControl(Me).WorkingArea.Height))
        Dim side As New Panel With {.Dock=DockStyle.Left,.Width=205,.Padding=New Padding(14,20,12,12),.BackColor=Color.White}
        Dim merek As New Panel With {.Size=New Size(172,58),.Margin=Padding.Empty}
        Dim logo As New PictureBox With {.Image=Aset("merek.png"),.SizeMode=PictureBoxSizeMode.Zoom,.Bounds=New Rectangle(0,3,34,34)}
        Dim merk=Tulisan("Ruang Kost",17,True)
        merk.Location=New Point(40,5)
        merek.Controls.AddRange({logo,merk})
        navigasi.Controls.Add(merek)
        Dim ikon As New ImageList With {.ImageSize=New Size(20,20),.ColorDepth=ColorDepth.Depth32Bit}
        For Each namaIkon In {"ringkasan","denah","orang","tagihan","laporan","riwayat"}
            ikon.Images.Add(namaIkon,Aset(namaIkon & ".png"))
        Next
        AddHandler Disposed,Sub() ikon.Dispose()
        Dim links As String()
        If sesi.Peran="Penghuni" Then
            links={"Kost saya","Tagihan saya","Pembayaran saya","Riwayat kamar"}
        Else
            links={"Ringkasan","Denah kamar","Data penghuni","Tagihan","Laporan bulanan","Riwayat kamar"}
        End If
        For Each link In links
            Dim tujuan=link
            Dim b=Tombol(tujuan,Sub() Buka(tujuan))
            b.AutoSize=False
            b.Size=New Size(175,41)
            b.TextAlign=ContentAlignment.MiddleLeft
            b.FlatAppearance.BorderSize=0
            b.Tag=tujuan
            b.ImageList=ikon
            b.ImageKey=IkonMenu(tujuan)
            b.ImageAlign=ContentAlignment.MiddleLeft
            b.TextImageRelation=TextImageRelation.ImageBeforeText
            b.Padding=New Padding(10,3,4,3)
            b.Margin=New Padding(0,2,0,3)
            b.BackColor=Color.White
            b.ForeColor=Tinta
            navigasi.Controls.Add(b)
        Next
        Dim keluar=Tombol("Keluar akun",Sub() Close())
        keluar.Dock=DockStyle.Bottom
        Dim akunPanel As New Panel With {.Dock=DockStyle.Bottom,.Height=70,.BackColor=Kertas}
        Dim namaAkun=Tulisan(sesi.Nama,10,True)
        namaAkun.AutoSize=False
        namaAkun.AutoEllipsis=True
        namaAkun.SetBounds(10,10,156,23)
        Dim peranAkun=Tulisan(sesi.Peran,9)
        peranAkun.ForeColor=Redup
        peranAkun.Location=New Point(10,34)
        akunPanel.Controls.AddRange({namaAkun,peranAkun})
        side.Controls.Add(navigasi)
        side.Controls.Add(akunPanel)
        side.Controls.Add(keluar)
        Controls.Add(isi)
        Controls.Add(side)
        halaman=links(0)
        AddHandler Shown,Sub() Aman(Sub() Buka(halaman))
    End Sub

    Private Sub Buka(judul As String)
        halaman=judul
        For Each b In navigasi.Controls.OfType(Of Button)()
            Dim dipilih=CStr(b.Tag)=judul
            b.BackColor=If(dipilih,Mint,Color.White)
            b.ForeColor=If(dipilih,Hijau,Redup)
        Next
        isi.SuspendLayout()
        Try
            While isi.Controls.Count>0
                isi.Controls(0).Dispose()
            End While
            Dim body=Kolom()
            isi.Controls.Add(body)
            Dim head As New TableLayoutPanel With {.Dock=DockStyle.Fill,.ColumnCount=2,.AutoSize=True,.Margin=Padding.Empty}
            head.ColumnStyles.Add(New ColumnStyle(SizeType.Percent,100))
            head.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            head.Controls.Add(Tulisan(judul,24,True),0,0)
            Dim konteks=Baris()
            Dim hari=Tulisan(Date.Today.ToString("ddd, dd MMM yyyy"),9)
            hari.Margin=New Padding(0,9,12,2)
            hari.ForeColor=Redup
            konteks.Controls.AddRange({hari,Tombol("Muat ulang",Sub() Buka(halaman))})
            head.Controls.Add(konteks,1,0)
            Tambah(body,head)
            Select Case judul
                Case "Ringkasan","Kost saya"
                    Ringkasan(body)
                Case "Denah kamar"
                    Denah(body)
                Case "Data penghuni"
                    HalamanPenghuni(body)
                Case "Tagihan","Tagihan saya"
                    HalamanTagihan(body)
                Case "Laporan bulanan","Pembayaran saya"
                    Laporan(body)
                Case "Riwayat kamar"
                    Dim data=sesi.Riwayat()
                    Dim g=Tabel(data)
                    Dim tools=Baris()
                    tools.Controls.Add(Pencarian(g,data,"Cari nama atau nomor kamar","NamaLengkap","NomorKamar"))
                    Tambah(body,tools)
                    Tambah(body,g,True)
            End Select
        Finally
            isi.ResumeLayout(True)
        End Try
    End Sub

    Private Shared Function Rp(jumlah As Decimal) As String
        Return jumlah.ToString("C0")
    End Function

    Private Shared Sub TambahSorotan(body As TableLayoutPanel, sorotan As PanelHunian)
        Tambah(body,sorotan)
        body.RowStyles(body.RowCount-1).SizeType=SizeType.Absolute
        body.RowStyles(body.RowCount-1).Height=body.LogicalToDeviceUnits(167)
    End Sub

    Private Shared Function Kartu(nama As String, nilai As String) As Panel
        Dim box As New Panel With {.Size=New Size(205,80),.Margin=New Padding(0,3,9,6),.Padding=New Padding(10),.BackColor=Color.White}
        Dim label=Tulisan(nama,10)
        label.Location=New Point(11,9)
        label.ForeColor=Redup
        Dim angka=Tulisan(nilai,17,True)
        angka.Location=New Point(10,34)
        Dim garis As New Panel With {.BackColor=Color.FromArgb(112,145,112),.Height=3,.Dock=DockStyle.Bottom}
        box.Controls.AddRange({label,angka,garis})
        Return box
    End Function

    Private Sub Ringkasan(body As TableLayoutPanel)
        Dim bills=sesi.Tagihan()
        Dim openBills=bills.AsEnumerable().Where(Function(r) CDec(r("Sisa"))>0).ToList()
        Dim cards=Baris()
        If sesi.Peran="Penghuni" Then
            Dim kamarAktif=sesi.Riwayat().AsEnumerable().FirstOrDefault(Function(r) r.IsNull("TanggalKeluar"))
            Dim nomor=If(kamarAktif Is Nothing,"Belum ditempati",CStr(kamarAktif("NomorKamar")))
            Dim sejak=If(kamarAktif Is Nothing,sesi.Nama,sesi.Nama & "   ·   Sejak " & CDate(kamarAktif("TanggalMasuk")).ToString("d MMMM yyyy"))
            TambahSorotan(body,New PanelHunian("Kamar saya",nomor,sejak))
            Dim total=bills.AsEnumerable().Sum(Function(r) CDec(r("Dibayar")))
            cards.Controls.Add(Kartu("Total sudah dibayar",Rp(total)))
        Else
            Dim bulan=bills.AsEnumerable().Where(Function(r) CDate(r("Periode")).Year=Date.Today.Year AndAlso CDate(r("Periode")).Month=Date.Today.Month).ToList()
            Dim tagih=bulan.Sum(Function(r) CDec(r("NominalTagihan")))
            Dim lunas=bulan.Sum(Function(r) CDec(r("Dibayar")))
            Dim proporsi=If(tagih>0,CDbl(lunas/tagih),0.0)
            TambahSorotan(body,New PanelHunian("Realisasi tagihan   ·   " & Date.Today.ToString("MMMM yyyy"),
                          proporsi.ToString("0%"),Rp(lunas) & " dari " & Rp(tagih) & " sudah dibayar",proporsi))
            Dim rooms=sesi.Kamar()
            Dim terisi=rooms.AsEnumerable().Count(Function(r) CStr(r("Status"))="Terisi")
            cards.Controls.Add(Kartu("Kamar terisi",terisi & " dari " & rooms.Rows.Count))
            Dim kas=sesi.Pembayaran(Date.Today).AsEnumerable().Sum(Function(r) CDec(r("JumlahBayar")))
            cards.Controls.Add(Kartu("Pemasukan bulan ini",Rp(kas)))
        End If
        cards.Controls.Add(Kartu("Sisa seluruh tagihan",Rp(openBills.Sum(Function(r) CDec(r("Sisa"))))))
        If sesi.Peran<>"Penghuni" Then
            Dim terlambat=openBills.Where(Function(r) CStr(r("Status"))="Menunggak").Sum(Function(r) CDec(r("Sisa")))
            cards.Controls.Add(Kartu("Lewat jatuh tempo",Rp(terlambat)))
        End If
        Tambah(body,cards)
        Tambah(body,Tulisan("Tagihan belum lunas",14,True))
        If openBills.Count=0 Then
            Tambah(body,Tulisan("Semua tagihan telah lunas.",11))
        Else
            Tambah(body,Tabel(openBills.CopyToDataTable()),True)
        End If
    End Sub

    Private Sub Denah(body As TableLayoutPanel)
        Dim rooms=sesi.Kamar()
        Dim jumlah=rooms.Rows.Count
        Dim terisi=rooms.AsEnumerable().Count(Function(r) CStr(r("Status"))="Terisi")
        Dim kosong=rooms.AsEnumerable().Count(Function(r) CStr(r("Status"))="Kosong")
        Dim dirawat=jumlah-terisi-kosong
        Dim proporsi=If(jumlah=0,0.0,terisi/CDbl(jumlah))
        TambahSorotan(body,New PanelHunian("Tingkat hunian",proporsi.ToString("0%"),
                      terisi & " terisi     ·     " & kosong & " kosong     ·     " & dirawat & " perawatan",proporsi,{terisi,kosong,dirawat}))
        Dim tools=Baris()
        Dim cari As New TextBox With {.Width=250,.PlaceholderText="Cari nomor kamar atau penghuni",.Margin=New Padding(0,7,10,5)}
        Dim filter As New ComboBox With {.DropDownStyle=ComboBoxStyle.DropDownList,.Width=146,.AccessibleName="Filter status kamar",.Margin=New Padding(0,7,10,5)}
        filter.Items.AddRange({"Semua status","Terisi","Kosong","Perawatan"})
        filter.SelectedIndex=0
        tools.Controls.AddRange({cari,filter})
        If sesi.Peran="Petugas" Then tools.Controls.Add(Tombol("+  Tambah kamar",Sub() EditKamar(Nothing),True))
        Tambah(body,tools)
        Dim daftar As New FlowLayoutPanel With {.Dock=DockStyle.Fill,.FlowDirection=FlowDirection.TopDown,.WrapContents=False,.AutoScroll=True}
        Tambah(body,daftar,True)
        Dim sedangMenggambar As Boolean
        Dim ukuranTerakhir As Integer=-1
        Dim gambar As Action=Sub()
            If sedangMenggambar OrElse daftar.IsDisposed Then Return
            sedangMenggambar=True
            daftar.SuspendLayout()
            Try
                While daftar.Controls.Count>0
                    daftar.Controls(0).Dispose()
                End While
                Dim hasil=rooms.AsEnumerable().Where(Function(r)
                    Dim cocok=CStr(filter.SelectedItem)="Semua status" OrElse CStr(r("Status"))=CStr(filter.SelectedItem)
                    Dim kata=r("NomorKamar").ToString() & " " & r("NamaLengkap").ToString()
                    Return cocok AndAlso kata.Contains(cari.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)
                End Function)
                Dim ruang=Math.Max(200,daftar.Width-SystemInformation.VerticalScrollBarWidth-daftar.LogicalToDeviceUnits(7))
                Dim kolom=Math.Clamp(ruang \ daftar.LogicalToDeviceUnits(205),1,5)
                Dim lebar=ruang \ kolom-daftar.LogicalToDeviceUnits(10)
                For Each lantai In hasil.GroupBy(Function(r) CInt(r("Lantai")))
                    daftar.Controls.Add(Tulisan("Lantai " & lantai.Key,14,True))
                    For Each deret In lantai.Chunk(kolom)
                        Dim bar=Baris()
                        bar.WrapContents=False
                        For Each kamar In deret
                            Dim row=kamar
                            Dim kartu As New TombolKamar(row,lebar,Sub() DetailKamar(row))
                            kartu.Height=daftar.LogicalToDeviceUnits(132)
                            bar.Controls.Add(kartu)
                        Next
                        daftar.Controls.Add(bar)
                    Next
                Next
                If daftar.Controls.Count=0 Then daftar.Controls.Add(Tulisan("Kamar tidak ditemukan.",11))
                ukuranTerakhir=daftar.Width
            Finally
                daftar.ResumeLayout(True)
                sedangMenggambar=False
            End Try
        End Sub
        AddHandler cari.TextChanged,Sub() gambar()
        AddHandler filter.SelectedIndexChanged,Sub() gambar()
        AddHandler daftar.SizeChanged,Sub()
            If daftar.Width<>ukuranTerakhir Then gambar()
        End Sub
        gambar()
    End Sub

    Private Sub DetailKamar(r As DataRow)
        Using f As New Form With {.Text="Detail kamar",.StartPosition=FormStartPosition.CenterParent,.ClientSize=New Size(494,365),
                                  .FormBorderStyle=FormBorderStyle.FixedDialog,.MinimizeBox=False,.MaximizeBox=False,.BackColor=Kertas,.Padding=New Padding(18)}
            Dim t=Kolom()
            f.Controls.Add(t)
            Dim info=r("Status").ToString() & "    ·    " & r("TipeKamar").ToString() & "    ·    Lantai " & r("Lantai").ToString()
            TambahSorotan(t,New PanelHunian("Detail kamar",CStr(r("NomorKamar")),info))
            Dim cards=Baris()
            cards.Controls.Add(Kartu("Tarif standar / bulan",Rp(CDec(r("TarifStandar")))))
            If Not r.IsNull("PenghuniID") Then
                Dim sisa=sesi.Tagihan().AsEnumerable().Where(Function(x) CInt(x("PenghuniID"))=CInt(r("PenghuniID"))).Sum(Function(x) CDec(x("Sisa")))
                cards.Controls.Add(Kartu("Sisa tagihan penghuni",Rp(sisa)))
            End If
            Tambah(t,cards)
            If Not r.IsNull("PenghuniID") Then
                Tambah(t,Tulisan(CStr(r("NamaLengkap")) & "    ·    Sejak " & CDate(r("TanggalMasuk")).ToString("d MMM yyyy"),11,True))
            End If
            Dim actions=Baris()
            If sesi.Peran="Petugas" Then
                actions.Controls.Add(Tombol("Ubah kamar",Sub()
                                                            f.Close()
                                                            EditKamar(r)
                                                        End Sub))
                actions.Controls.Add(Tombol("Hapus",Sub()
                    If Not Konfirmasi("Hapus kamar " & r("NomorKamar").ToString() & "?") Then Return
                    sesi.HapusKamar(CInt(r("KamarID")))
                    f.Close()
                    Buka(halaman)
                End Sub))
            End If
            actions.Controls.Add(Tombol("Tutup",Sub() f.Close()))
            Tambah(t,actions)
            f.ShowDialog(Me)
        End Using
    End Sub
End Class
