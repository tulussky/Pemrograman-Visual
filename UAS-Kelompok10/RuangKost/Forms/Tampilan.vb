Imports Microsoft.Data.SqlClient

Friend Module Tampilan
    Public ReadOnly Hijau As Color = Color.FromArgb(31, 73, 55)
    Public ReadOnly Tinta As Color = Color.FromArgb(27, 45, 42)
    Public ReadOnly Kertas As Color = Color.FromArgb(245, 246, 240)
    Public ReadOnly Redup As Color = Color.FromArgb(78, 99, 86)
    Public ReadOnly Aksen As Color = Color.FromArgb(239, 197, 123)

    Public Function Huruf(ukuran As Single, Optional tebal As Boolean=False) As Font
        Return New Font("Segoe UI", ukuran, If(tebal, FontStyle.Bold, FontStyle.Regular))
    End Function

    Public Function Tulisan(teks As String, ukuran As Single, Optional tebal As Boolean=False) As Label
        Return New Label With {.Text=teks,.AutoSize=True,.ForeColor=Tinta,.Font=Huruf(ukuran,tebal),.Margin=New Padding(0,4,8,5)}
    End Function

    Public Function Tombol(teks As String, aksi As Action, Optional utama As Boolean=False) As Button
        Dim b As New Button With {.Text=teks,.AutoSize=True,.Height=36,.AutoSizeMode=AutoSizeMode.GrowAndShrink,
            .Padding=New Padding(11,5,11,5),.BackColor=If(utama,Hijau,Color.White),.ForeColor=If(utama,Color.White,Tinta),
            .FlatStyle=FlatStyle.Flat,.Cursor=Cursors.Hand,.Font=Huruf(10),.Margin=New Padding(0,3,7,3)}
        b.FlatAppearance.BorderColor=If(utama,Hijau,Color.FromArgb(205,215,207))
        AddHandler b.Click, Sub() Aman(aksi)
        Return b
    End Function

    Public Function Baris() As FlowLayoutPanel
        Return New FlowLayoutPanel With {.AutoSize=True,.AutoSizeMode=AutoSizeMode.GrowAndShrink,.Dock=DockStyle.Fill,.WrapContents=True,.Margin=New Padding(0,5,0,6)}
    End Function

    Public Function Kolom() As TableLayoutPanel
        Dim t As New TableLayoutPanel With {.Dock=DockStyle.Fill,.ColumnCount=1,.RowCount=0,.Margin=Padding.Empty}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent,100))
        Return t
    End Function

    Public Sub Tambah(t As TableLayoutPanel, c As Control, Optional isi As Boolean=False)
        Dim n=t.RowCount
        t.RowCount=n+1
        t.RowStyles.Add(New RowStyle(If(isi,SizeType.Percent,SizeType.AutoSize),If(isi,100,0)))
        t.Controls.Add(c,0,n)
    End Sub

    Public Sub Aman(aksi As Action)
        Try
            aksi()
        Catch ex As OperationCanceledException
            Return
        Catch ex As Exception
            TampilkanError(ex)
        End Try
    End Sub

    Public Sub TampilkanError(ex As Exception)
        Dim pesan=ex.Message
        Dim sql=TryCast(ex,SqlException)
        If sql IsNot Nothing Then
            Select Case sql.Number
                Case 2627,2601
                    pesan="Data tersebut sudah ada. Periksa nomor kamar, username, atau penempatan aktif."
                Case 547
                    pesan="Data tidak dapat diubah karena masih terhubung ke riwayat atau tidak memenuhi ketentuan."
            End Select
        End If
        MessageBox.Show(pesan,"Ruang Kost",MessageBoxButtons.OK,MessageBoxIcon.Warning)
    End Sub

    Public Function Konfirmasi(teks As String) As Boolean
        Return MessageBox.Show(teks,"Konfirmasi",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)=DialogResult.Yes
    End Function

    Public Function Tabel(data As DataTable) As DataGridView
        Dim g As New DataGridView With {.Dock=DockStyle.Fill,.DataSource=data,.ReadOnly=True,.AllowUserToAddRows=False,
            .AllowUserToDeleteRows=False,.AllowUserToResizeRows=False,.RowHeadersVisible=False,.MultiSelect=False,
            .SelectionMode=DataGridViewSelectionMode.FullRowSelect,.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
            .BackgroundColor=Color.White,.BorderStyle=BorderStyle.None,.GridColor=Color.FromArgb(225,232,225),
            .CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,.EnableHeadersVisualStyles=False,.ColumnHeadersHeight=40,
            .ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,.Margin=New Padding(0,6,0,0)}
        g.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(224,235,227)
        g.ColumnHeadersDefaultCellStyle.ForeColor=Tinta
        g.ColumnHeadersDefaultCellStyle.Font=Huruf(9,True)
        g.DefaultCellStyle.Font=Huruf(10)
        g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(202,224,212)
        g.DefaultCellStyle.SelectionForeColor=Tinta
        g.RowTemplate.Height=40
        g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(248,250,246)
        AddHandler g.CellFormatting,Sub(sender,e)
            If e.RowIndex<0 OrElse g.Columns(e.ColumnIndex).Name<>"Status" OrElse e.Value Is Nothing Then Return
            Dim warna=Redup
            Select Case e.Value.ToString()
                Case "Menunggak" : warna=Color.FromArgb(151,64,38)
                Case "Lunas" : warna=Hijau
            End Select
            e.CellStyle.ForeColor=warna
            e.CellStyle.SelectionForeColor=warna
        End Sub
        AddHandler g.DataBindingComplete, Sub()
            For Each c As DataGridViewColumn In g.Columns
                c.Visible=Not c.Name.EndsWith("ID",StringComparison.Ordinal) AndAlso c.Name<>"DalamPerawatan"
                c.HeaderText=System.Text.RegularExpressions.Regex.Replace(c.Name,"(?<=[a-z])(?=[A-Z])"," ")
                If c.ValueType Is GetType(Decimal) Then c.DefaultCellStyle.Format="C0"
                If c.ValueType Is GetType(Date) Then c.DefaultCellStyle.Format=If(c.Name="Periode","MMM yyyy","dd MMM yyyy")
                If c.Visible Then c.MinimumWidth=80
            Next
        End Sub
        Return g
    End Function

    Public Function Pilihan(g As DataGridView) As DataRow
        If g.CurrentRow Is Nothing Then Throw New InvalidOperationException("Pilih satu baris terlebih dahulu.")
        Return DirectCast(g.CurrentRow.DataBoundItem,DataRowView).Row
    End Function

    Public Function Pencarian(g As DataGridView, data As DataTable, hint As String, ParamArray bidang As String()) As TextBox
        Dim cari As New TextBox With {.PlaceholderText=hint,.Width=255,.Margin=New Padding(0,8,12,5),.Font=Huruf(11)}
        AddHandler cari.TextChanged, Sub()
            Dim hasil=data.Clone()
            For Each r As DataRow In data.Rows
                If bidang.Any(Function(k) r(k).ToString().Contains(cari.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)) Then hasil.ImportRow(r)
            Next
            g.DataSource=hasil
        End Sub
        Return cari
    End Function
End Module
