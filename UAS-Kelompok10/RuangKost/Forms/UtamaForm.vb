Friend Partial Class UtamaForm
    Inherits Form
    Private ReadOnly sesi As Kost
    Private ReadOnly isi As New Panel With {.Dock=DockStyle.Fill,.BackColor=Kertas,.AutoScroll=True}
    Private ReadOnly navigasi As New FlowLayoutPanel With {.Dock=DockStyle.Fill,.FlowDirection=FlowDirection.TopDown,.WrapContents=False,.AutoScroll=True}
    Private halaman As String
    Private periodeLaporan As Date=Date.Today

    Public Sub New(akun As Kost)
        sesi=akun
        Text="Ruang Kost • " & sesi.Peran
        AutoScaleMode=AutoScaleMode.Dpi
        Font=Huruf(10)
        StartPosition=FormStartPosition.CenterScreen
        Dim area=Screen.FromControl(Me).WorkingArea
        MinimumSize=New Size(Math.Min(Px(760),area.Width),Math.Min(Px(480),area.Height))
        Size=New Size(Math.Min(Px(1320),area.Width),Math.Min(Px(820),area.Height))
        AddHandler Load,Sub()
            isi.Padding=New Padding(Px(22),Px(12),Px(22),Px(16))
            Controls.Add(isi)
            Controls.Add(MenuSamping())
        End Sub
        AddHandler Shown,Sub() Aman(Sub() Buka(halaman))
        AddHandler isi.ClientSizeChanged,Sub() UkurHalaman()
    End Sub

    ' Ukuran desain dalam piksel logis. Halaman baru dibuat setelah form sudah tampil.
    Private Function Px(n As Integer) As Integer
        Return LogicalToDeviceUnits(n)
    End Function

    Private Function MenuSamping() As Panel
        Dim side As New Panel With {.Dock=DockStyle.Left,.Padding=New Padding(Px(12),Px(16),Px(12),Px(12)),.BackColor=Color.White}
        Dim merk=Tulisan("Ruang Kost",16,True)
        Dim merek As New Panel With {.Dock=DockStyle.Top,.Height=Px(57)}
        Dim logo As New PictureBox With {.Image=Aset("merek.png"),.SizeMode=PictureBoxSizeMode.Zoom,.Bounds=New Rectangle(Px(5),0,Px(34),Px(34))}
        merk.Location=New Point(Px(46),Math.Max(0,(logo.Height-merk.PreferredHeight) \ 2))
        merek.Controls.AddRange({logo,merk})
        Dim ikon As New ImageList With {.ImageSize=New Size(Px(19),Px(19)),.ColorDepth=ColorDepth.Depth32Bit}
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
        halaman=links(0)
        Dim lebar=Math.Max(Px(182),merk.Left+merk.PreferredWidth+Px(6))
        For Each link In links
            Dim tujuan=link
            Dim b=Tombol(tujuan,Sub() Buka(tujuan))
            b.AutoSize=False
            b.TextAlign=ContentAlignment.MiddleLeft
            b.FlatAppearance.BorderSize=0
            b.FlatAppearance.MouseOverBackColor=Color.FromArgb(237,245,239)
            b.Tag=tujuan
            b.ImageList=ikon
            b.ImageKey=IkonMenu(tujuan)
            b.ImageAlign=ContentAlignment.MiddleLeft
            b.TextImageRelation=TextImageRelation.ImageBeforeText
            b.Padding=New Padding(Px(10),0,Px(5),0)
            b.Margin=New Padding(0,0,0,Px(4))
            b.Height=Math.Max(Px(41),b.Font.Height+Px(16))
            lebar=Math.Max(lebar,TextRenderer.MeasureText(tujuan,b.Font).Width+Px(58))
            navigasi.Controls.Add(b)
        Next
        side.Width=lebar+side.Padding.Horizontal
        AddHandler navigasi.ClientSizeChanged,Sub()
            For Each b As Control In navigasi.Controls
                b.Width=Math.Max(1,navigasi.ClientSize.Width-navigasi.Padding.Horizontal)
            Next
        End Sub
        Dim keluar=Tombol("Keluar akun",Sub() Close())
        keluar.Dock=DockStyle.Bottom
        Dim akunPanel As New Panel With {.Dock=DockStyle.Bottom,.Height=Px(68),.BackColor=Kertas,.Padding=New Padding(Px(12),Px(9),Px(8),Px(8))}
        Dim namaAkun=Tulisan(sesi.Nama,10,True)
        namaAkun.AutoSize=False
        namaAkun.AutoEllipsis=True
        namaAkun.Dock=DockStyle.Fill
        namaAkun.TextAlign=ContentAlignment.MiddleLeft
        Dim peranAkun=Tulisan(sesi.Peran,9)
        peranAkun.ForeColor=Redup
        peranAkun.Dock=DockStyle.Bottom
        akunPanel.Controls.AddRange({namaAkun,peranAkun})
        side.Controls.AddRange({navigasi,merek,akunPanel,keluar})
        Return side
    End Function

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message,keyData As Keys) As Boolean
        If keyData=Keys.F5 Then
            Aman(Sub() Buka(halaman))
            Return True
        End If
        If keyData=(Keys.Control Or Keys.F) Then
            Dim cari=TryCast(isi.Controls.Find("Cari",True).FirstOrDefault(),TextBox)
            If cari IsNot Nothing Then
                cari.Focus()
                cari.SelectAll()
                Return True
            End If
        End If
        Return MyBase.ProcessCmdKey(msg,keyData)
    End Function

    Private Function Kepala(judul As String) As TableLayoutPanel
        Dim head As New TableLayoutPanel With {.Dock=DockStyle.Fill,.ColumnCount=3,.RowCount=1,.AutoSize=True,.Margin=New Padding(0,0,0,Px(8))}
        head.ColumnStyles.Add(New ColumnStyle(SizeType.Percent,100))
        head.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        head.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim title=Tulisan(judul,21,True)
        title.Anchor=AnchorStyles.Left
        Dim hari=Tulisan(Date.Today.ToString("ddd, dd MMM yyyy"),10)
        hari.Anchor=AnchorStyles.Right
        hari.Margin=New Padding(0,0,Px(14),0)
        hari.ForeColor=Redup
        Dim ulang=Tombol("Muat ulang",Sub() Buka(halaman))
        ulang.Anchor=AnchorStyles.Right
        ulang.Margin=Padding.Empty
        head.Controls.Add(title,0,0)
        head.Controls.Add(hari,1,0)
        head.Controls.Add(ulang,2,0)
        AddHandler head.SizeChanged,Sub()
            hari.Visible=head.Width>=title.PreferredWidth+hari.PreferredWidth+ulang.PreferredSize.Width+Px(48)
        End Sub
        Return head
    End Function

    Private Sub UkurHalaman()
        If isi.Controls.Count=0 Then Return
        Dim body=isi.Controls(0)
        body.MinimumSize=New Size(0,Math.Max(0,isi.ClientSize.Height-isi.Padding.Vertical))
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
            isi.AutoScrollPosition=Point.Empty
            Dim body=Kolom()
            body.Dock=DockStyle.Top
            body.AutoSize=True
            body.AutoSizeMode=AutoSizeMode.GrowAndShrink
            isi.Controls.Add(body)
            UkurHalaman()
            Tambah(body,Kepala(judul))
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
                    tools.Controls.Add(Pencarian(g,data,"Cari nama, kamar, atau status","NamaLengkap","NomorKamar","Status"))
                    If sesi.Peran="Petugas" Then
                        tools.Controls.Add(Tombol("Ubah tanggal",Sub() UbahTanggal(Pilihan(g)),True))
                        Dim konfirmasi=Tombol("Konfirmasi keluar",Sub() AkhiriSewa(Pilihan(g)))
                        Dim perbarui As Action=Sub()
                            konfirmasi.Enabled=g.CurrentRow IsNot Nothing AndAlso
                                IsDBNull(g.CurrentRow.Cells("TanggalKeluar").Value)
                        End Sub
                        AddHandler g.CurrentCellChanged,Sub() perbarui()
                        AddHandler g.DataBindingComplete,Sub() perbarui()
                        perbarui()
                        tools.Controls.Add(konfirmasi)
                    End If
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

    Private Shared Sub TambahSorotan(body As TableLayoutPanel, sorotan As Control, Optional tinggi As Integer=167)
        Tambah(body,sorotan)
        body.RowStyles(body.RowCount-1).SizeType=SizeType.Absolute
        body.RowStyles(body.RowCount-1).Height=body.LogicalToDeviceUnits(tinggi)
    End Sub

    Private Sub Ringkasan(body As TableLayoutPanel)
        Dim bills=sesi.Tagihan()
        Dim openBills=bills.AsEnumerable().Where(Function(r) CDec(r("Sisa"))>0).ToList()
        Dim cards As New DeretStatistik()
        Dim jadwal As String=Nothing
        If sesi.Peran="Penghuni" Then
            Dim kamarAktif=sesi.Riwayat().AsEnumerable().FirstOrDefault(Function(r) r.IsNull("TanggalKeluar"))
            Dim nomor=If(kamarAktif Is Nothing,"Belum ada kamar",CStr(kamarAktif("NomorKamar")))
            Dim sejak=If(kamarAktif Is Nothing,"Hubungi petugas untuk penempatan kamar.",sesi.Nama & "   ·   Sejak " & CDate(kamarAktif("TanggalMasuk")).ToString("d MMMM yyyy"))
            TambahSorotan(body,New PanelHunian("Kamar saya",nomor,sejak))
            Dim total=bills.AsEnumerable().Sum(Function(r) CDec(r("Dibayar")))
            cards.Tambah("Total sudah dibayar",Rp(total))
        Else
            Dim bulan=bills.AsEnumerable().Where(Function(r) CDate(r("Periode")).Year=Date.Today.Year AndAlso CDate(r("Periode")).Month=Date.Today.Month).ToList()
            Dim tagih=bulan.Sum(Function(r) CDec(r("NominalTagihan")))
            Dim lunas=bulan.Sum(Function(r) CDec(r("Dibayar")))
            Dim proporsi=If(tagih>0,CDbl(lunas/tagih),0.0)
            TambahSorotan(body,New PanelHunian("Realisasi tagihan   ·   " & Date.Today.ToString("MMMM yyyy"),
                          proporsi.ToString("0%"),Rp(lunas) & " dari " & Rp(tagih) & " sudah dibayar",proporsi))
            Dim rooms=sesi.Kamar()
            Dim rencana=rooms.AsEnumerable().Where(Function(r) Not r.IsNull("RencanaKeluar")).
                Select(Function(r) CDate(r("RencanaKeluar"))).OrderBy(Function(hari) hari).ToArray()
            If rencana.Length>0 Then
                Dim jatuhTempo=rencana.Count(Function(hari) hari<=Date.Today)
                jadwal=If(jatuhTempo>0,jatuhTempo & " sewa menunggu konfirmasi keluar",
                          "Rencana keluar terdekat " & rencana(0).ToString("d MMMM yyyy"))
            End If
            Dim terisi=rooms.AsEnumerable().Count(Function(r) CStr(r("Status"))="Terisi")
            cards.Tambah("Kamar terisi",terisi & " dari " & rooms.Rows.Count)
            Dim kas=sesi.Pembayaran(Date.Today).AsEnumerable().Sum(Function(r) CDec(r("JumlahBayar")))
            cards.Tambah("Pemasukan bulan ini",Rp(kas))
        End If
        cards.Tambah("Sisa seluruh tagihan",Rp(openBills.Sum(Function(r) CDec(r("Sisa")))))
        If sesi.Peran<>"Penghuni" Then
            Dim terlambat=openBills.Where(Function(r) CStr(r("Status"))="Menunggak").Sum(Function(r) CDec(r("Sisa")))
            cards.Tambah("Lewat jatuh tempo",Rp(terlambat),terlambat>0)
        End If
        Tambah(body,cards)
        If jadwal IsNot Nothing Then
            Tambah(body,Tombol(jadwal & "   ·   Lihat riwayat",Sub() Buka("Riwayat kamar")))
        End If
        Tambah(body,Tulisan("Tagihan belum lunas",14,True))
        If openBills.Count=0 Then
            Tambah(body,Tulisan(If(bills.Rows.Count=0,"Belum ada tagihan.","Semua tagihan telah lunas."),11))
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
        Dim cari=KotakCari("Cari nomor, tipe, atau penghuni")
        Dim filter As New ComboBox With {.DropDownStyle=ComboBoxStyle.DropDownList,.Width=Px(146),.AccessibleName="Filter status kamar",.Anchor=AnchorStyles.Left,.Margin=New Padding(0,4,Px(10),4)}
        filter.Items.AddRange({"Semua status","Terisi","Kosong","Perawatan"})
        filter.SelectedIndex=0
        tools.Controls.AddRange({cari,filter})
        If sesi.Peran="Petugas" Then tools.Controls.Add(Tombol("+  Tambah kamar",Sub() EditKamar(Nothing),True))
        Tambah(body,tools)
        Dim daftar As New Panel With {.Dock=DockStyle.Fill,.Margin=Padding.Empty,.MinimumSize=New Size(0,Px(175)),.AutoScroll=True}
        Tambah(body,daftar,True)
        Dim petunjuk As New ToolTip()
        AddHandler daftar.Disposed,Sub() petunjuk.Dispose()
        Dim sedangMenggambar As Boolean
        Dim ukuranTerakhir As Integer=-1
        Dim gambar As Action=Sub()
            If sedangMenggambar OrElse daftar.IsDisposed Then Return
            sedangMenggambar=True
            daftar.SuspendLayout()
            Try
                petunjuk.RemoveAll()
                While daftar.Controls.Count>0
                    daftar.Controls(0).Dispose()
                End While
                Dim hasil=rooms.AsEnumerable().Where(Function(r)
                    Dim cocok=CStr(filter.SelectedItem)="Semua status" OrElse CStr(r("Status"))=CStr(filter.SelectedItem)
                    Dim kata=r("NomorKamar").ToString() & " " & r("TipeKamar").ToString() & " " & r("NamaLengkap").ToString()
                    Return cocok AndAlso kata.Contains(cari.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)
                End Function)
                Dim ruang=Math.Max(Px(200),daftar.Width-Px(20))
                Dim jarak=Px(10)
                Dim kolom=Math.Clamp((ruang+jarak) \ Px(221),1,5)
                Dim lebar=(ruang-jarak*(kolom-1)) \ kolom
                Dim y=0
                daftar.AutoScrollPosition=Point.Empty
                For Each lantai In hasil.GroupBy(Function(r) CInt(r("Lantai")))
                    Dim judul=Tulisan("Lantai " & lantai.Key,13,True)
                    judul.Location=New Point(0,y)
                    daftar.Controls.Add(judul)
                    y+=judul.PreferredHeight+Px(8)
                    For Each deret In lantai.Chunk(kolom)
                        Dim x=0
                        For Each kamar In deret
                            Dim row=kamar
                            Dim kartu As New TombolKamar(row,lebar,Sub() DetailKamar(row))
                            kartu.SetBounds(x,y,lebar,Px(132))
                            petunjuk.SetToolTip(kartu,kartu.AccessibleName)
                            daftar.Controls.Add(kartu)
                            x+=lebar+jarak
                        Next
                        y+=Px(132)+jarak
                    Next
                    y+=Px(5)
                Next
                If daftar.Controls.Count=0 Then daftar.Controls.Add(Tulisan("Kamar tidak ditemukan.",11))
                daftar.AutoScrollMinSize=New Size(0,y)
                ukuranTerakhir=daftar.Width
            Finally
                daftar.ResumeLayout(True)
                sedangMenggambar=False
            End Try
        End Sub
        AddHandler cari.TextChanged,Sub() gambar()
        AddHandler filter.SelectedIndexChanged,Sub() gambar()
        ' Tunggu ukuran akhir dari TableLayoutPanel, termasuk ruang yang dipakai scrollbar.
        Dim tertunda=False
        Dim aturUlang As Action=Sub()
            If tertunda OrElse Not daftar.IsHandleCreated OrElse daftar.Disposing Then Return
            tertunda=True
            daftar.BeginInvoke(Sub()
                tertunda=False
                If Not daftar.IsDisposed AndAlso daftar.Width<>ukuranTerakhir Then gambar()
            End Sub)
        End Sub
        AddHandler daftar.HandleCreated,Sub() aturUlang()
        AddHandler daftar.SizeChanged,Sub() aturUlang()
        aturUlang()
    End Sub

    Private Sub DetailKamar(r As DataRow)
        Dim area=Screen.FromControl(Me).WorkingArea
        Dim tinggi=If(r.IsNull("PenghuniID"),407,If(r.IsNull("RencanaKeluar"),444,476))
        Dim ukuran As New Size(Math.Min(Px(600),area.Width-Px(24)),Math.Min(Px(tinggi),area.Height-Px(52)))
        Using f As New Form With {.Text="Detail kamar",.StartPosition=FormStartPosition.CenterParent,.AutoScaleMode=AutoScaleMode.Dpi,.ClientSize=ukuran,.AutoScroll=True,
                                  .FormBorderStyle=FormBorderStyle.FixedDialog,.MinimizeBox=False,.MaximizeBox=False,.BackColor=Kertas,.Padding=New Padding(Px(18)),.Font=Font}
            Dim t=Kolom()
            t.Dock=DockStyle.Top
            t.AutoSize=True
            f.Controls.Add(t)
            TambahSorotan(t,New PanelDetailKamar(r),226)
            Dim cards As New DeretStatistik()
            cards.Tambah("Tarif kamar per bulan",Rp(CDec(r("TarifStandar"))))
            If Not r.IsNull("PenghuniID") Then
                Dim sisa=sesi.Tagihan().AsEnumerable().Where(Function(x) CInt(x("PenghuniID"))=CInt(r("PenghuniID"))).Sum(Function(x) CDec(x("Sisa")))
                cards.Tambah("Sisa tagihan penghuni",Rp(sisa))
            End If
            Tambah(t,cards)
            If Not r.IsNull("PenghuniID") Then
                Tambah(t,Tulisan(CStr(r("NamaLengkap")) & "    ·    Sejak " & CDate(r("TanggalMasuk")).ToString("d MMM yyyy"),11,True))
                If Not r.IsNull("RencanaKeluar") Then
                    Dim rencana=CDate(r("RencanaKeluar"))
                    Tambah(t,Tulisan("Rencana keluar " & rencana.ToString("d MMMM yyyy") &
                        If(rencana<=Date.Today,"   ·   Perlu konfirmasi",""),10))
                End If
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
