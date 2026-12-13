Imports System.Drawing.Printing
Imports System.IO

Friend Class CetakForm
    Inherits Form
    Private ReadOnly dokumen As DokumenPembayaran
    Private ReadOnly lembar As New PanelPratinjau()
    Private ReadOnly posisi As Label=Tulisan("",10)
    Private ReadOnly mundur,maju As Button
    Private halaman As Integer=1

    Public Sub New(dok As DokumenPembayaran)
        dokumen=dok
        Text="Pratinjau • " & dok.Judul
        AutoScaleMode=AutoScaleMode.Dpi
        StartPosition=FormStartPosition.CenterParent
        Font=Huruf(10)
        BackColor=Kertas
        Dim area=Screen.FromControl(Me).WorkingArea
        MinimumSize=New Size(LogicalToDeviceUnits(465),LogicalToDeviceUnits(375))
        Size=New Size(Math.Min(area.Width,LogicalToDeviceUnits(760)),Math.Min(area.Height,LogicalToDeviceUnits(850)))
        Dim root=Kolom()
        Dim tools=Baris()
        tools.Padding=New Padding(10,2,4,2)
        mundur=Tombol("‹",Sub() Pindah(-1))
        maju=Tombol("›",Sub() Pindah(1))
        mundur.AccessibleName="Halaman sebelumnya"
        maju.AccessibleName="Halaman berikutnya"
        posisi.Anchor=AnchorStyles.Left
        Dim tutup=Tombol("Tutup",Sub() Close())
        tools.Controls.AddRange({mundur,posisi,maju,Tombol("Simpan PDF",Sub() SimpanPDF(),True),Tombol("Cetak…",AddressOf Cetak),tutup})
        CancelButton=tutup
        Tambah(root,tools)
        Tambah(root,lembar,True)
        Controls.Add(root)
        AddHandler lembar.Paint,Sub(sender,e)
            Dim areaKertas=Rectangle.Inflate(lembar.ClientRectangle,-10,-10)
            If areaKertas.Width<=0 OrElse areaKertas.Height<=0 Then Return
            ' Render dua kali ukuran tampilan agar garis tabel tetap terlihat pada layar kecil.
            Dim skala=Math.Min(areaKertas.Width/Kanvas.Lebar,areaKertas.Height/Kanvas.Tinggi)
            If skala>=1.5 Then
                Gambar(e.Graphics,areaKertas,halaman)
                Return
            End If
            Dim w=Math.Max(1,CInt(Kanvas.Lebar*skala)),h=Math.Max(1,CInt(Kanvas.Tinggi*skala))
            Using gambarHalaman As New Bitmap(2*w,2*h)
                Using g=Graphics.FromImage(gambarHalaman)
                    g.Clear(Color.White)
                    Gambar(g,New RectangleF(0,0,gambarHalaman.Width,gambarHalaman.Height),halaman)
                End Using
                e.Graphics.InterpolationMode=Drawing2D.InterpolationMode.HighQualityBicubic
                e.Graphics.PixelOffsetMode=Drawing2D.PixelOffsetMode.HighQuality
                e.Graphics.DrawImage(gambarHalaman,(lembar.Width-w) \ 2,(lembar.Height-h) \ 2,w,h)
            End Using
        End Sub
        Pindah(0)
    End Sub

    Private Sub Pindah(delta As Integer)
        halaman=Math.Clamp(halaman+delta,1,dokumen.JumlahHalaman)
        posisi.Text=halaman & " / " & dokumen.JumlahHalaman
        mundur.Enabled=halaman>1
        maju.Enabled=halaman<dokumen.JumlahHalaman
        lembar.Invalidate()
    End Sub

    Public Shared Sub Simpan(owner As Form,dok As DokumenPembayaran,pdf As Boolean)
        Dim ekstensi=If(pdf,"pdf","csv")
        Using pilih As New SaveFileDialog With {.Title=If(pdf,"Simpan PDF","Ekspor CSV"),.FileName=dok.NamaFile & "." & ekstensi,
            .DefaultExt=ekstensi,.Filter=If(pdf,"Dokumen PDF|*.pdf","Data CSV|*.csv"),.OverwritePrompt=True}
            If pilih.ShowDialog(owner)<>DialogResult.OK Then Return
            File.WriteAllBytes(pilih.FileName,If(pdf,KanvasPdf.Buat(dok),dok.Csv()))
            MessageBox.Show(owner,"Berkas tersimpan di " & pilih.FileName,"Ruang Kost",MessageBoxButtons.OK,MessageBoxIcon.Information)
        End Using
    End Sub

    Private Sub SimpanPDF()
        Simpan(Me,dokumen,True)
    End Sub

    Private Sub Cetak()
        Using tugas As New PrintDocument With {.DocumentName=dokumen.NamaFile}, pilih As New PrintDialog With {.Document=tugas,.UseEXDialog=True}
            If Not tugas.PrinterSettings.IsValid Then Throw New InvalidOperationException("Pencetak belum tersedia. Gunakan Simpan PDF untuk menyimpan dokumen.")
            If pilih.ShowDialog(Me)<>DialogResult.OK Then Return
            tugas.DefaultPageSettings.Margins=New Margins(40,40,40,40)
            Dim nomor=1
            AddHandler tugas.PrintPage,Sub(sender,e)
                Dim g=e.Graphics
                Dim batas=e.MarginBounds
                g.PageUnit=GraphicsUnit.Pixel
                Dim kotak As New RectangleF((batas.X-e.PageSettings.HardMarginX)*g.DpiX/100.0F,
                    (batas.Y-e.PageSettings.HardMarginY)*g.DpiY/100.0F,batas.Width*g.DpiX/100.0F,batas.Height*g.DpiY/100.0F)
                Gambar(g,kotak,nomor)
                nomor+=1
                e.HasMorePages=nomor<=dokumen.JumlahHalaman
            End Sub
            tugas.Print()
        End Using
    End Sub

    Private Sub Gambar(g As Graphics,area As RectangleF,nomor As Integer)
        Dim skala=Math.Min(area.Width/Kanvas.Lebar,area.Height/Kanvas.Tinggi)
        Dim keadaan=g.Save()
        Try
            g.TranslateTransform(area.X+(area.Width-Kanvas.Lebar*skala)/2.0F,area.Y+(area.Height-Kanvas.Tinggi*skala)/2.0F)
            g.ScaleTransform(skala,skala)
            g.SmoothingMode=Drawing2D.SmoothingMode.AntiAlias
            g.FillRectangle(Brushes.White,0,0,Kanvas.Lebar,Kanvas.Tinggi)
            g.TextRenderingHint=Drawing.Text.TextRenderingHint.AntiAliasGridFit
            dokumen.Gambar(New KanvasWindows(g),nomor)
        Finally
            g.Restore(keadaan)
        End Try
    End Sub

    Private Class PanelPratinjau
        Inherits Panel
        Public Sub New()
            DoubleBuffered=True
            ResizeRedraw=True
            Dock=DockStyle.Fill
            BackColor=Garis
            Margin=Padding.Empty
        End Sub
    End Class
End Class

Friend Class KanvasWindows
    Inherits Kanvas
    Private ReadOnly g As Graphics

    Public Sub New(grafis As Graphics)
        g=grafis
    End Sub

    Public Overrides Sub Kotak(x As Double,y As Double,w As Double,h As Double,warna As Color,Optional radius As Double=0)
        Using kuas As New SolidBrush(warna)
            Dim batas As New RectangleF(CSng(x),CSng(y),CSng(w),CSng(h))
            If radius>0 Then
                g.FillRoundedRectangle(kuas,batas,New SizeF(CSng(2*radius),CSng(2*radius)))
            Else
                g.FillRectangle(kuas,batas)
            End If
        End Using
    End Sub

    Public Overrides Sub Gores(warna As Color,tebal As Double,ParamArray titik As PointF())
        Using pena As New Pen(warna,CSng(tebal)) With {.LineJoin=Drawing2D.LineJoin.Round}
            g.DrawLines(pena,titik)
        End Using
    End Sub

    Public Overrides Function Ukur(isi As String,ukuran As Double,tebal As Boolean) As Double
        Using font As New Font("Segoe UI",CSng(ukuran),If(tebal,FontStyle.Bold,FontStyle.Regular),GraphicsUnit.Pixel),
              fmt As New StringFormat(StringFormat.GenericTypographic)
            Return g.MeasureString(isi,font,Integer.MaxValue,fmt).Width
        End Using
    End Function

    Public Overrides Sub Teks(isi As String,x As Double,y As Double,w As Double,h As Double,
                               ukuran As Double,warna As Color,Optional tebal As Boolean=False,Optional kanan As Boolean=False)
        Dim gaya=If(tebal,FontStyle.Bold,FontStyle.Regular)
        Using kuas As New SolidBrush(warna), fmt As New StringFormat(StringFormat.GenericTypographic)
            fmt.Alignment=If(kanan,StringAlignment.Far,StringAlignment.Near)
            fmt.LineAlignment=StringAlignment.Center
            fmt.FormatFlags=StringFormatFlags.NoWrap
            fmt.Trimming=StringTrimming.EllipsisCharacter
            Using awal As New Font("Segoe UI",CSng(ukuran),gaya,GraphicsUnit.Pixel)
                Dim panjang=g.MeasureString(isi,awal,Integer.MaxValue,fmt).Width
                If panjang>w Then ukuran=Math.Max(7,ukuran*w/panjang)
            End Using
            Using huruf As New Font("Segoe UI",CSng(ukuran),gaya,GraphicsUnit.Pixel)
                g.DrawString(isi,huruf,kuas,New RectangleF(CSng(x),CSng(y),CSng(w),CSng(h)),fmt)
            End Using
        End Using
    End Sub
End Class
