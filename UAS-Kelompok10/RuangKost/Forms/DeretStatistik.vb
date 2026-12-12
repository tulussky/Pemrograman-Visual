Imports System.Drawing.Drawing2D

' Tinggi baris mengikuti lebar yang diberikan TableLayoutPanel, termasuk saat diubah ukurannya.
Friend Class DeretStatistik
    Inherits Control
    Private ReadOnly daftar As New List(Of (Judul As String, Nilai As String, Peringatan As Boolean))
    Private Const Jarak As Integer = 10
    Private Const Tinggi As Integer = 79

    Public Sub New()
        AutoSize=True
        DoubleBuffered=True
        ResizeRedraw=True
        Dock=DockStyle.Fill
        Margin=New Padding(0,LogicalToDeviceUnits(4),0,LogicalToDeviceUnits(10))
        AccessibleRole=AccessibleRole.Grouping
    End Sub

    Public Sub Tambah(judul As String,nilai As String,Optional peringatan As Boolean=False)
        daftar.Add((judul,nilai,peringatan))
        AccessibleName=String.Join(". ",daftar.Select(Function(item) item.Judul & " " & item.Nilai))
    End Sub

    Private Function KolomUntuk(lebar As Integer) As Integer
        Dim minimum=LogicalToDeviceUnits(If(daftar.Count=3,155,170))
        Dim celah=LogicalToDeviceUnits(Jarak)
        If lebar>=(minimum+celah)*daftar.Count-celah Then Return Math.Max(1,daftar.Count)
        If daftar.Count=4 AndAlso lebar>=2*minimum+celah Then Return 2
        Return 1
    End Function

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim kolom=KolomUntuk(If(proposedSize.Width>1,proposedSize.Width,Width))
        Dim baris=Math.Max(1,(daftar.Count+kolom-1) \ kolom)
        Return New Size(1,LogicalToDeviceUnits(baris*(Tinggi+Jarak)-Jarak))
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If Width<20 OrElse daftar.Count=0 Then Return
        Dim g=e.Graphics
        Dim skala=DeviceDpi/96.0F
        Dim kolom=KolomUntuk(ClientSize.Width)
        Dim lebar=(ClientSize.Width/skala-(kolom-1)*Jarak)/kolom
        g.ScaleTransform(skala,skala)
        g.SmoothingMode=SmoothingMode.AntiAlias
        For i=0 To daftar.Count-1
            Dim x=(i Mod kolom)*(lebar+Jarak)
            Dim y=(i \ kolom)*(Tinggi+Jarak)
            Dim item=daftar(i)
            KotakBulat(g,New RectangleF(x+0.5F,y+0.5F,lebar-1,Tinggi-1),10,Color.White,Garis)
            Dim warna=If(item.Peringatan,Color.FromArgb(157,69,34),Hutan)
            TeksPas(g,item.Judul,New RectangleF(x+14,y+9,lebar-28,22),14,Redup)
            TeksPas(g,item.Nilai,New RectangleF(x+13,y+31,lebar-26,37),24,warna,True)
        Next
    End Sub
End Class
