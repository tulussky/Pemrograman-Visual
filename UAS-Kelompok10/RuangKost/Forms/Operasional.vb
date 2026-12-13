Friend Partial Class UtamaForm
    Private Sub EditKamar(r As DataRow)
        Using f As New EditorForm(If(r Is Nothing,"Tambah kamar","Ubah kamar"))
            Dim nomor=f.Isian("Nomor kamar",If(r Is Nothing,"",CStr(r("NomorKamar"))),12)
            Dim lantai=f.Angka("Lantai",If(r Is Nothing,1D,CDec(r("Lantai"))),99)
            Dim tipe=f.Isian("Tipe kamar",If(r Is Nothing,"",CStr(r("TipeKamar"))),50)
            Dim tarif=f.Angka("Tarif bulanan (Rp)",If(r Is Nothing,850000D,CDec(r("TarifStandar"))),999999999)
            Dim rawat=f.Centang("Dalam perawatan",r IsNot Nothing AndAlso CBool(r("DalamPerawatan")))
            f.Jalankan(Me,Sub() sesi.SimpanKamar(If(r Is Nothing,0,CInt(r("KamarID"))),nomor.Text,CInt(lantai.Value),tipe.Text,tarif.Value,rawat.Checked))
            If f.DialogResult=DialogResult.OK Then Buka(halaman)
        End Using
    End Sub

    Private Sub HalamanPenghuni(body As TableLayoutPanel)
        Dim data=sesi.Penghuni()
        Dim g=Tabel(data)
        Dim tools=Baris()
        tools.Controls.Add(Pencarian(g,data,"Cari nama, nomor HP, atau kamar","NamaLengkap","NoHP","NomorKamar"))
        If sesi.Peran="Petugas" Then
            tools.Controls.Add(Tombol("Tambah penghuni",Sub() EditPenghuni(Nothing),True))
            tools.Controls.Add(Tombol("Ubah",Sub() EditPenghuni(Pilihan(g))))
            tools.Controls.Add(Tombol("Hapus",Sub()
                Dim r=Pilihan(g)
                If Not Konfirmasi("Hapus " & CStr(r("NamaLengkap")) & " beserta akun loginnya?") Then Return
                sesi.HapusPenghuni(CInt(r("PenghuniID")))
                Buka(halaman)
            End Sub))
            tools.Controls.Add(Tombol("Masuk / pindah kamar",Sub() Tempatkan(Pilihan(g))))
            tools.Controls.Add(Tombol("Akhiri sewa",Sub()
                Dim r=Pilihan(g)
                If r.IsNull("SewaID") Then Throw New InvalidOperationException("Penghuni ini belum mempunyai sewa aktif.")
                If Not Konfirmasi("Akhiri sewa " & r("NamaLengkap").ToString() & " hari ini dan kosongkan kamarnya?") Then Return
                sesi.UbahPenempatan(CInt(r("PenghuniID")),CInt(r("SewaID")),0)
                Buka(halaman)
            End Sub))
        End If
        Tambah(body,tools)
        Tambah(body,g,True)
    End Sub

    Private Sub EditPenghuni(r As DataRow)
        Using f As New EditorForm(If(r Is Nothing,"Tambah penghuni","Ubah penghuni"))
            Dim nama=f.Isian("Nama lengkap",If(r Is Nothing,"",CStr(r("NamaLengkap"))),90)
            Dim hp=f.Isian("Nomor HP",If(r Is Nothing,"",CStr(r("NoHP"))),16)
            Dim darurat=f.Isian("Kontak darurat",If(r Is Nothing,"",CStr(r("KontakDarurat"))),90)
            Dim akun=f.Isian("Username",If(r Is Nothing,"",r("Username").ToString()),40)
            Dim sandi=f.Isian("Kata sandi","",128,True)
            sandi.PlaceholderText=If(r Is Nothing,"Minimal 8 karakter","Kosongkan untuk memakai sandi lama")
            f.Jalankan(Me,Sub() sesi.SimpanPenghuni(If(r Is Nothing,0,CInt(r("PenghuniID"))),nama.Text,hp.Text,darurat.Text,akun.Text,sandi.Text))
            If f.DialogResult=DialogResult.OK Then Buka(halaman)
        End Using
    End Sub

    Private Sub Tempatkan(r As DataRow)
        Dim kosong=sesi.Kamar().AsEnumerable().Where(Function(x) CStr(x("Status"))="Kosong").ToArray()
        If kosong.Length=0 Then Throw New InvalidOperationException("Semua kamar sedang terisi atau dirawat.")
        Dim aktif=Not r.IsNull("SewaID")
        Using f As New EditorForm(If(aktif,"Pindah kamar","Mulai sewa"))
            Dim opsi=kosong.Select(Function(x) x("NomorKamar").ToString() & "   ·   " & Rp(CDec(x("TarifStandar"))) & "/bulan").ToArray()
            Dim kamar=f.Daftar("Kamar tujuan",opsi)
            f.Jalankan(Me,Sub()
                Dim tujuan=kosong(kamar.SelectedIndex)
                Dim catatan=If(aktif,"Tarif kamar tujuan berlaku mulai bulan berikutnya.","Tagihan bulan pertama akan diterbitkan penuh.")
                If Not Konfirmasi("Tempatkan " & CStr(r("NamaLengkap")) & " di kamar " & CStr(tujuan("NomorKamar")) & " mulai hari ini? " & catatan) Then Throw New OperationCanceledException("Penempatan dibatalkan.")
                sesi.UbahPenempatan(CInt(r("PenghuniID")),If(aktif,CInt(r("SewaID")),0),CInt(tujuan("KamarID")))
            End Sub)
            If f.DialogResult=DialogResult.OK Then Buka(halaman)
        End Using
    End Sub

    Private Sub HalamanTagihan(body As TableLayoutPanel)
        Dim data=sesi.Tagihan()
        Dim g=Tabel(data)
        Dim tools=Baris()
        tools.Controls.Add(Pencarian(g,data,"Cari nama atau status","NamaLengkap","Status"))
        If sesi.Peran="Petugas" Then
            tools.Controls.Add(Tombol("Catat pembayaran",Sub() CatatBayar(Pilihan(g)),True))
            tools.Controls.Add(Tombol("Terbitkan tagihan",Sub()
                If Not Konfirmasi("Terbitkan seluruh periode sewa aktif yang belum ditagihkan sampai bulan ini?") Then Return
                sesi.BuatTagihan()
                Buka(halaman)
            End Sub))
        End If
        Tambah(body,tools)
        Tambah(body,g,True)
    End Sub

    Private Sub CatatBayar(r As DataRow)
        Dim sisa=CDec(r("Sisa"))
        If sisa=0 Then Throw New InvalidOperationException("Tagihan ini sudah lunas.")
        Using f As New EditorForm("Pembayaran • " & CStr(r("NamaLengkap")))
            Dim jumlah=f.Angka("Jumlah bayar (Rp)",sisa,sisa)
            Dim metode=f.Daftar("Metode",{"Tunai","Transfer","QRIS"})
            f.Jalankan(Me,Sub()
                If Not Konfirmasi("Catat pembayaran " & Rp(jumlah.Value) & " untuk tagihan " & CDate(r("Periode")).ToString("MMMM yyyy") & "?") Then Throw New OperationCanceledException("Pembayaran dibatalkan.")
                sesi.Bayar(CInt(r("TagihanID")),jumlah.Value,metode.Text)
            End Sub)
            If f.DialogResult=DialogResult.OK Then Buka(halaman)
        End Using
    End Sub

    Private Sub Laporan(body As TableLayoutPanel)
        Dim pribadi=sesi.Peran="Penghuni"
        Dim data=sesi.Pembayaran(periodeLaporan,pribadi)
        Dim g=Tabel(data)
        If Not pribadi Then
            Dim tools=Baris()
            Dim label=Tulisan("Periode",10,True)
            label.Anchor=AnchorStyles.Left
            Dim bulan As New ComboBox With {.DropDownStyle=ComboBoxStyle.DropDownList,.Width=Px(126),.Anchor=AnchorStyles.Left,.AccessibleName="Bulan penerimaan"}
            For i=1 To 12
                bulan.Items.Add(New Date(periodeLaporan.Year,i,1).ToString("MMMM"))
            Next
            bulan.SelectedIndex=periodeLaporan.Month-1
            Dim tahun As New NumericUpDown With {.Minimum=1753,.Maximum=9998,.Value=periodeLaporan.Year,.Width=Px(80),.Anchor=AnchorStyles.Left,.AccessibleName="Tahun penerimaan"}
            tools.Controls.AddRange({label,bulan,tahun})
            tools.Controls.Add(Tombol("Tampilkan",Sub()
                periodeLaporan=New Date(CInt(tahun.Value),bulan.SelectedIndex+1,1)
                Buka(halaman)
            End Sub))
            Tambah(body,tools)
        End If
        Dim cards As New DeretStatistik()
        cards.Tambah(If(pribadi,"Total dibayarkan","Penerimaan periode ini"),Rp(data.AsEnumerable().Sum(Function(r) CDec(r("JumlahBayar")))))
        cards.Tambah("Transaksi",data.Rows.Count.ToString())
        If Not pribadi Then
            Dim sisa=sesi.Tagihan().AsEnumerable().Where(Function(r) CDate(r("Periode")).Year=periodeLaporan.Year AndAlso CDate(r("Periode")).Month=periodeLaporan.Month).Sum(Function(r) CDec(r("Sisa")))
            cards.Tambah("Sisa tagihan periode ini",Rp(sisa))
        End If
        Tambah(body,cards)
        Dim actions=Baris()
        Dim cari=Pencarian(g,data,"Cari nama, petugas, atau metode","NamaLengkap","Petugas","MetodeBayar")
        Dim periode As Date?=If(pribadi,Nothing,New Nullable(Of Date)(periodeLaporan))
        Dim buatLaporan As Func(Of DokumenPembayaran)=Function()
            Dim baris=g.Rows.Cast(Of DataGridViewRow)().Where(Function(r) r.Visible).
                Select(Function(r) DirectCast(r.DataBoundItem,DataRowView).Row)
            Return New DokumenPembayaran(baris,periode,cari.Text)
        End Function
        Dim csv=Tombol("Ekspor CSV",Sub() CetakForm.Simpan(Me,buatLaporan(),False))
        Dim laporanPdf=Tombol("Cetak laporan",Sub() Pratinjau(buatLaporan()),True)
        Dim bukti=Tombol("Cetak kuitansi",Sub() Pratinjau(New DokumenPembayaran(Pilihan(g))))
        Dim aktif As Action=Sub()
            csv.Enabled=g.Rows.Count>0
            laporanPdf.Enabled=csv.Enabled
            bukti.Enabled=csv.Enabled
        End Sub
        AddHandler g.DataBindingComplete,Sub() aktif()
        actions.Controls.AddRange({cari,csv,laporanPdf,bukti})
        Tambah(body,actions)
        Tambah(body,g,True)
        aktif()
    End Sub

    Private Sub Pratinjau(dok As DokumenPembayaran)
        Using f As New CetakForm(dok)
            f.ShowDialog(Me)
        End Using
    End Sub
End Class
