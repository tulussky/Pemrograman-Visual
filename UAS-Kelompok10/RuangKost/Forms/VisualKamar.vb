Imports System.Drawing.Drawing2D

Friend Module VisualKamar
    Public ReadOnly Hutan As Color = Color.FromArgb(18,59,43)
    Public ReadOnly Mint As Color = Color.FromArgb(227,239,229)
    Public ReadOnly Garis As Color = Color.FromArgb(211,220,210)
    Public ReadOnly JenisKamar As (Nama As String, Harga As Decimal, Foto As String)() = {
        ("Standar",850000D,"kamar-standar.jpg"),
        ("Superior",900000D,"kamar-superior.jpg"),
        ("Deluxe",1100000D,"kamar-deluxe.jpg")
    }

    Public Function FotoKamar(tipe As String) As Image
        For Each jenis In JenisKamar
            If jenis.Nama.Equals(tipe.Trim(),StringComparison.OrdinalIgnoreCase) Then Return Aset(jenis.Foto)
        Next
        Return Aset("rumah.jpg")
    End Function

    Private ReadOnly gambarCache As New Dictionary(Of String, Image)

    Public Function Aset(nama As String) As Image
        If Not gambarCache.ContainsKey(nama) Then
            Dim assembly=GetType(PanelHunian).Assembly
            Dim key=assembly.GetManifestResourceNames().Single(Function(k) k.EndsWith("." & nama,StringComparison.Ordinal))
            Using aliran=assembly.GetManifestResourceStream(key), asli=Image.FromStream(aliran)
                gambarCache(nama)=New Bitmap(asli)
            End Using
        End If
        Return gambarCache(nama)
    End Function

    Public Function IkonMenu(halaman As String) As String
        Select Case halaman
            Case "Ringkasan","Kost saya" : Return "ringkasan"
            Case "Denah kamar" : Return "denah"
            Case "Data penghuni" : Return "orang"
            Case "Tagihan","Tagihan saya" : Return "tagihan"
            Case "Laporan bulanan","Pembayaran saya" : Return "laporan"
            Case Else : Return "riwayat"
        End Select
    End Function

    Public Sub Teks(g As Graphics, teksIsi As String, kotak As RectangleF, ukuran As Single, warna As Color,
                    Optional tebal As Boolean=False, Optional keluarga As String="Segoe UI")
        Using f As New Font(keluarga,ukuran,If(tebal,FontStyle.Bold,FontStyle.Regular),GraphicsUnit.Pixel),
                kuas As New SolidBrush(warna), fmt As New StringFormat(StringFormat.GenericTypographic)
            fmt.Trimming=StringTrimming.EllipsisCharacter
            fmt.FormatFlags=StringFormatFlags.NoWrap
            fmt.LineAlignment=StringAlignment.Center
            g.DrawString(teksIsi,f,kuas,kotak,fmt)
        End Using
    End Sub

    Public Sub TeksPas(g As Graphics, isi As String, kotak As RectangleF, ukuran As Single, warna As Color,
                       Optional tebal As Boolean=False)
        If kotak.Width<=0 OrElse kotak.Height<=0 Then Return
        Using f As New Font("Segoe UI",ukuran,If(tebal,FontStyle.Bold,FontStyle.Regular),GraphicsUnit.Pixel),
              fmt As New StringFormat(StringFormat.GenericTypographic)
            Dim lebar=g.MeasureString(isi,f,Integer.MaxValue,fmt).Width
            If lebar>kotak.Width-2 Then ukuran*=Math.Max(1.0F,kotak.Width-2)/lebar
        End Using
        Teks(g,isi,kotak,ukuran,warna,tebal)
    End Sub

    Public Sub KotakBulat(g As Graphics, area As RectangleF, radius As Single, isi As Color, Optional tepi As Color=Nothing)
        Using path As New GraphicsPath(), brush As New SolidBrush(isi)
            path.AddRoundedRectangle(area, New SizeF(radius,radius))
            g.FillPath(brush,path)
            If Not tepi.IsEmpty Then
                Using pen As New Pen(tepi)
                    g.DrawPath(pen,path)
                End Using
            End If
        End Using
    End Sub
End Module

' Satu banner untuk hunian, ringkasan tagihan, atau kamar milik penghuni yang login.
Friend Class PanelHunian
    Inherits Control
    Private ReadOnly judul,nilai,keterangan As String
    Private ReadOnly rasio As Double?
    Private ReadOnly statusHunian As Integer()
    Public Sub New(label As String, angka As String, detail As String, Optional proporsi As Double?=Nothing, Optional jumlahStatus As Integer()=Nothing)
        judul=label
        nilai=angka
        keterangan=detail
        rasio=proporsi
        statusHunian=jumlahStatus
        DoubleBuffered=True
        ResizeRedraw=True
        Dock=DockStyle.Fill
        Margin=New Padding(0,LogicalToDeviceUnits(3),0,LogicalToDeviceUnits(9))
        AccessibleRole=AccessibleRole.Graphic
        AccessibleName=String.Join(". ",judul,nilai,keterangan)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g=e.Graphics
        Dim scale=CSng(DeviceDpi)/96.0F
        Dim w=ClientSize.Width/scale, h=ClientSize.Height/scale
        If w<60 OrElse h<40 Then Return
        g.ScaleTransform(scale,scale)
        g.SmoothingMode=SmoothingMode.AntiAlias
        g.InterpolationMode=InterpolationMode.HighQualityBicubic
        Using path As New GraphicsPath()
            path.AddRoundedRectangle(New RectangleF(0,0,w-1,h-1), New SizeF(14,14))
            g.SetClip(path)
            Using fond As New SolidBrush(Hutan)
                g.FillRectangle(fond,0,0,w,h)
            End Using
            Dim artW=Math.Min(w*0.36F,h*1.5F)
            Dim artH=artW*2.0F/3.0F
            Dim x=w-artW-16
            If w>=505 Then
                g.DrawImage(Aset("rumah.jpg"),x,(h-artH)/2,artW,artH)
                Using fade As New LinearGradientBrush(New RectangleF(x-1,0,28,h),Hutan,Color.FromArgb(0,Hutan),0F)
                    g.FillRectangle(fade,x-1,0,26,h)
                End Using
            Else
                x=w-4
            End If
            Dim lebar=x-34
            TeksPas(g,judul,New RectangleF(24,13,lebar,24),14,Color.FromArgb(212,231,211),True)
            TeksPas(g,nilai,New RectangleF(22,39,lebar,53),If(nilai.Length>9,34,44),Color.White,True)
            If rasio.HasValue Then
                Dim track=Math.Min(230.0F,lebar)
                KotakBulat(g,New RectangleF(25,100,track,6),3,Color.FromArgb(65,98,79))
                Dim filled=CSng(Math.Clamp(rasio.Value,0,1)*track)
                If filled>=6 Then KotakBulat(g,New RectangleF(25,100,filled,6),3,Color.FromArgb(214,224,144))
            End If
            If statusHunian IsNot Nothing AndAlso lebar>=530 Then
                Teks(g,"Kamar terisi",New RectangleF(24,115,200,23),13,Color.FromArgb(231,239,227))
                Dim awal=275.0F
                Dim labels={"Terisi","Kosong","Perawatan"}
                Dim space=Math.Min(94.0F,(lebar-awal)/3.0F)
                Using divider As New Pen(Color.FromArgb(66,99,82))
                    g.DrawLine(divider,awal-16,47,awal-16,110)
                End Using
                For i=0 To 2
                    Dim cx=awal+i*space
                    Teks(g,statusHunian(i).ToString(),New RectangleF(cx,46,space-4,38),27,Color.White,True)
                    Teks(g,labels(i),New RectangleF(cx,88,space-4,22),12,Color.FromArgb(218,231,213))
                Next
            Else
                TeksPas(g,keterangan,New RectangleF(24,If(rasio.HasValue,115,98),lebar,23),13,Color.FromArgb(231,239,227))
            End If
        End Using
    End Sub
End Class

Friend Class PanelDetailKamar
    Inherits Control

    Private ReadOnly nomor,tipe,lantai,status As String
    Private ReadOnly foto As Image

    Public Sub New(kamar As DataRow)
        nomor=CStr(kamar("NomorKamar"))
        tipe=CStr(kamar("TipeKamar"))
        lantai="Lantai " & CStr(kamar("Lantai"))
        status=CStr(kamar("Status"))
        foto=FotoKamar(tipe)
        DoubleBuffered=True
        ResizeRedraw=True
        Dock=DockStyle.Fill
        Margin=New Padding(0,0,0,LogicalToDeviceUnits(8))
        AccessibleRole=AccessibleRole.Graphic
        AccessibleName=String.Join(", ","Kamar " & nomor,tipe,lantai,status)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g=e.Graphics
        Dim skala=DeviceDpi/96.0F
        Dim w=ClientSize.Width/skala,h=ClientSize.Height/skala
        If w<100 OrElse h<80 Then Return
        g.ScaleTransform(skala,skala)
        g.SmoothingMode=SmoothingMode.AntiAlias
        g.InterpolationMode=InterpolationMode.HighQualityBicubic
        Dim batas=w*0.38F
        Using path As New GraphicsPath()
            path.AddRoundedRectangle(New RectangleF(0,0,w-1,h-1),New SizeF(14,14))
            g.SetClip(path)
            Using dasar As New SolidBrush(Hutan)
                g.FillRectangle(dasar,0,0,w,h)
            End Using
            ' Ambil bagian tengah foto sesuai rasio panel, tanpa meregangkan gambar.
            Dim rasio=Math.Min(foto.Width/(w-batas),foto.Height/h)
            Dim lebar=(w-batas)*rasio,tinggi=h*rasio
            Dim sumber As New RectangleF((foto.Width-lebar)/2,(foto.Height-tinggi)/2,lebar,tinggi)
            g.DrawImage(foto,New RectangleF(batas,0,w-batas,h),sumber,GraphicsUnit.Pixel)
            Dim warna=If(status="Perawatan",Aksen,Mint)
            Dim panjang=If(status="Perawatan",105,78)
            KotakBulat(g,New RectangleF(22,22,panjang,26),12,warna)
            Using titik As New SolidBrush(Hutan)
                g.FillEllipse(titik,33,32,6,6)
            End Using
            Teks(g,status,New RectangleF(44,22,panjang-24,26),12,Hutan,True)
            TeksPas(g,nomor,New RectangleF(18,58,batas-36,60),44,Color.White,True)
            TeksPas(g,tipe,New RectangleF(21,119,batas-38,32),21,Color.White,True)
            Teks(g,lantai,New RectangleF(22,152,batas-40,25),15,Mint)
        End Using
    End Sub
End Class

Friend Class TombolKamar
    Inherits Button
    Private ReadOnly nomor,tipe,status,nama,tarif As String
    Private panas As Boolean

    Public Sub New(r As DataRow, lebar As Integer, buka As Action)
        nomor=CStr(r("NomorKamar"))
        tipe=CStr(r("TipeKamar"))
        status=CStr(r("Status"))
        nama=If(r.IsNull("NamaLengkap"),If(status="Perawatan","Dalam perawatan","Tersedia disewa"),CStr(r("NamaLengkap")))
        tarif=CDec(r("TarifStandar")).ToString("C0") & " / bulan"
        AccessibleName=String.Join(", ",nomor,status,tipe,nama,tarif)
        Text=nomor
        AutoSize=False
        ResizeRedraw=True
        DoubleBuffered=True
        FlatStyle=FlatStyle.Flat
        Size=New Size(lebar,140)
        Margin=New Padding(0,2,10,8)
        Cursor=Cursors.Hand
        AddHandler Click, Sub() Aman(buka)
        AddHandler MouseEnter,Sub()
            panas=True
            Invalidate()
        End Sub
        AddHandler MouseLeave,Sub()
            panas=False
            Invalidate()
        End Sub
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g=e.Graphics
        Dim scale=CSng(DeviceDpi)/96.0F
        Dim w=ClientSize.Width/scale, h=ClientSize.Height/scale
        If w<20 OrElse h<30 Then Return
        g.ScaleTransform(scale,scale)
        g.SmoothingMode=SmoothingMode.AntiAlias
        g.Clear(Kertas)
        KotakBulat(g,New RectangleF(1,1,w-2,h-2),10,Color.White,If(panas OrElse Focused,Hijau,Garis))
        Dim fg=Hijau, bg=Mint
        If status="Kosong" Then
            fg=Color.FromArgb(83,97,105)
            bg=Color.FromArgb(236,240,241)
        ElseIf status="Perawatan" Then
            fg=Color.FromArgb(137,78,22)
            bg=Color.FromArgb(250,232,204)
        End If
        Dim pill=If(status="Perawatan",92,71)
        KotakBulat(g,New RectangleF(w-pill-12,13,pill,22),11,bg)
        Using dot As New SolidBrush(fg)
            g.FillEllipse(dot,w-pill-4,21,6,6)
        End Using
        Teks(g,status,New RectangleF(w-pill+6,13,pill-19,22),11,fg,True)
        TeksPas(g,nomor,New RectangleF(13,11,w-pill-31,28),23,Tinta,True)
        Teks(g,tipe,New RectangleF(14,44,w-28,20),13,Redup)
        TeksPas(g,tarif,New RectangleF(14,64,w-28,22),14,Tinta,True)
        Using p As New Pen(Garis)
            g.DrawLine(p,14,h-39,w-14,h-39)
        End Using
        Teks(g,nama,New RectangleF(14,h-34,w-44,23),13,If(status="Terisi",Hijau,Redup))
        Teks(g,"›",New RectangleF(w-25,h-35,16,25),19,Redup,True)
        If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g,New Rectangle(4,4,CInt(w)-8,CInt(h)-8))
    End Sub
End Class
