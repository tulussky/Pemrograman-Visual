Imports System.Drawing
Imports System.IO
Imports PdfSharp.Drawing
Imports PdfSharp.Fonts
Imports PdfSharp.Pdf

Friend Class HurufPdf
    Implements IFontResolver

    Public Function ResolveTypeface(familyName As String,isBold As Boolean,isItalic As Boolean) As FontResolverInfo Implements IFontResolver.ResolveTypeface
        Return New FontResolverInfo(If(isBold,"NotoSans-Bold","NotoSans-Regular"))
    End Function

    Public Function GetFont(faceName As String) As Byte() Implements IFontResolver.GetFont
        Dim asm=GetType(HurufPdf).Assembly
        Dim nama=asm.GetManifestResourceNames().Single(Function(n) n.EndsWith("." & faceName & ".ttf",StringComparison.Ordinal))
        Using src=asm.GetManifestResourceStream(nama), data As New MemoryStream()
            src.CopyTo(data)
            Return data.ToArray()
        End Using
    End Function
End Class

Friend Class KanvasPdf
    Inherits Kanvas
    Private ReadOnly g As XGraphics

    Private Sub New(grafis As XGraphics)
        g=grafis
    End Sub

    Public Shared Function Buat(dokumen As DokumenPembayaran) As Byte()
        If GlobalFontSettings.FontResolver Is Nothing Then GlobalFontSettings.FontResolver=New HurufPdf()
        Using pdf As New PdfDocument(), bytes As New MemoryStream()
            pdf.Info.Title=dokumen.Judul
            pdf.Info.Author="Ruang Kost"
            For i=1 To dokumen.JumlahHalaman
                Dim halaman=pdf.AddPage()
                halaman.Width=XUnit.FromPoint(Lebar)
                halaman.Height=XUnit.FromPoint(Tinggi)
                Using grafis=XGraphics.FromPdfPage(halaman)
                    dokumen.Gambar(New KanvasPdf(grafis),i)
                End Using
            Next
            pdf.Save(bytes,False)
            Return bytes.ToArray()
        End Using
    End Function

    Private Shared Function Kuas(warna As Color) As XSolidBrush
        Return New XSolidBrush(XColor.FromArgb(warna.R,warna.G,warna.B))
    End Function

    Public Overrides Sub Kotak(x As Double,y As Double,w As Double,h As Double,warna As Color)
        g.DrawRectangle(Kuas(warna),x,y,w,h)
    End Sub

    Public Overrides Sub Teks(isi As String,x As Double,y As Double,w As Double,h As Double,
                               ukuran As Double,warna As Color,Optional tebal As Boolean=False,Optional kanan As Boolean=False)
        Dim gaya=If(tebal,XFontStyleEx.Bold,XFontStyleEx.Regular)
        Dim font As New XFont("Noto Sans",ukuran,gaya)
        Dim panjang=g.MeasureString(isi,font).Width
        If panjang>w Then
            font=New XFont("Noto Sans",Math.Max(7,ukuran*w/panjang),gaya)
            If g.MeasureString(isi,font).Width>w Then
                Dim n=Math.Min(isi.Length,CInt(w*2))
                While n>0 AndAlso g.MeasureString(isi.Substring(0,n) & "…",font).Width>w
                    n-=1
                End While
                isi=isi.Substring(0,n) & "…"
            End If
        End If
        g.DrawString(isi,font,Kuas(warna),New XRect(x,y,w,h),If(kanan,XStringFormats.CenterRight,XStringFormats.CenterLeft))
    End Sub
End Class
