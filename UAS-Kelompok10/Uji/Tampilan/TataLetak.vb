Imports System.Drawing
Imports System.Windows.Forms
Imports RuangKost

Friend Module TataLetak
    ' Ulangi transisi lebar-sempit-lebar pada halaman yang sama untuk menguji pengaturan ulang kontrol.
    Public Sub UjiHalaman(form As UtamaForm)
        Dim menu=Kontrol(form).OfType(Of Button)().Where(Function(b) TypeOf b.Tag Is String).ToList()
        Dim ukuran=form.ClientSize
        For Each pilihanMenu In menu
            pilihanMenu.PerformClick()
            For Each lebar In {ukuran.Width,form.LogicalToDeviceUnits(780),ukuran.Width}
                form.ClientSize=New Size(lebar,ukuran.Height)
                Application.DoEvents()
                Periksa(form)
            Next
        Next
    End Sub

    Private Iterator Function Kontrol(induk As Control) As IEnumerable(Of Control)
        For Each anak As Control In induk.Controls
            Yield anak
            For Each item In Kontrol(anak)
                Yield item
            Next
        Next
    End Function

    Public Sub Periksa(form As Form)
        For Each c In Kontrol(form).Where(Function(item) item.Visible)
            If TypeOf c Is Button OrElse TypeOf c Is Label OrElse TypeOf c Is TextBox Then
                Dim induk=TryCast(c.Parent,ScrollableControl)
                Dim ruang=If(induk Is Nothing,c.Parent.ClientRectangle,induk.DisplayRectangle)
                If Not ruang.Contains(c.Bounds) AndAlso c.Width>0 Then
                    Throw New InvalidOperationException(form.Text & " — kontrol di luar panel " & c.Text & " " & c.Bounds.ToString() & " area " & ruang.ToString() & " panel " & c.Parent.Bounds.ToString())
                End If
            End If
            If TypeOf c Is Button AndAlso Not TypeOf c Is TombolKamar Then
                Dim ukuran=c.PreferredSize
                If c.Width<ukuran.Width OrElse c.Height<ukuran.Height Then Throw New InvalidOperationException("Tombol terpotong " & c.Text)
            ElseIf TypeOf c Is DeretStatistik Then
                If c.Height<c.GetPreferredSize(c.Size).Height Then Throw New InvalidOperationException("Kartu terpotong " & c.AccessibleName)
            ElseIf TypeOf c Is DataGridView Then
                For Each kolom As DataGridViewColumn In DirectCast(c,DataGridView).Columns
                    If kolom.Visible AndAlso kolom.Width<kolom.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells,True) Then
                        Throw New InvalidOperationException("Kolom terpotong " & kolom.Name)
                    End If
                Next
            End If
        Next
    End Sub
End Module
