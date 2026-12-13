Friend Class EditorForm
    Inherits Form
    Private ReadOnly bidang As New TableLayoutPanel With {.ColumnCount=2,.RowCount=0,.AutoSize=True,.AutoSizeMode=AutoSizeMode.GrowAndShrink}

    Public Sub New(judul As String)
        SuspendLayout()
        AutoScaleDimensions=New SizeF(96,96)
        AutoScaleMode=AutoScaleMode.Dpi
        Text=judul
        StartPosition=FormStartPosition.CenterParent
        FormBorderStyle=FormBorderStyle.FixedDialog
        MinimizeBox=False
        MaximizeBox=False
        AutoSize=True
        AutoSizeMode=AutoSizeMode.GrowAndShrink
        BackColor=Kertas
        Font=Huruf(10)
        Padding=New Padding(20)
        bidang.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute,165))
        bidang.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute,290))
        bidang.Location=New Point(Padding.Left,Padding.Top)
        Controls.Add(bidang)
        Dim header=Tulisan(judul,18,True)
        header.MaximumSize=New Size(445,0)
        bidang.Controls.Add(header,0,0)
        bidang.SetColumnSpan(header,2)
        bidang.RowCount=1
        ResumeLayout(True)
    End Sub

    Private Sub Field(nama As String,c As Control,Optional judul As Control=Nothing)
        Dim n=bidang.RowCount
        bidang.RowCount+=1
        Dim label As Control=If(judul,Tulisan(nama,10))
        label.Anchor=AnchorStyles.Left
        bidang.Controls.Add(label,0,n)
        c.AccessibleName=nama
        c.Anchor=AnchorStyles.Left Or AnchorStyles.Right
        c.Margin=New Padding(0,4,0,6)
        bidang.Controls.Add(c,1,n)
    End Sub

    Public Function Isian(nama As String, awal As String, maksimal As Integer, Optional rahasia As Boolean=False) As TextBox
        Dim x As New TextBox With {.Text=awal,.MaxLength=maksimal,.UseSystemPasswordChar=rahasia}
        Field(nama,x)
        Return x
    End Function

    Public Function Angka(nama As String, awal As Decimal, maks As Decimal) As NumericUpDown
        Dim x As New NumericUpDown With {.Maximum=maks,.Minimum=1,.ThousandsSeparator=True,.Value=Math.Min(maks,Math.Max(1D,awal))}
        Field(nama,x)
        Return x
    End Function

    Public Function Daftar(nama As String, items As String()) As ComboBox
        Dim x As New ComboBox With {.DropDownStyle=ComboBoxStyle.DropDownList}
        x.Items.AddRange(items)
        If items.Length>0 Then x.SelectedIndex=0
        Field(nama,x)
        Return x
    End Function

    Public Function Centang(nama As String, awal As Boolean) As CheckBox
        Dim x As New CheckBox With {.Checked=awal}
        Field(nama,x)
        Return x
    End Function

    Public Function Tanggal(nama As String, Optional minimum As Date?=Nothing, Optional tersimpan As Date?=Nothing) As DateTimePicker
        Dim x As New DateTimePicker With {.Format=DateTimePickerFormat.Custom,.CustomFormat="dd MMMM yyyy",
                                         .MaxDate=Date.Today,.Value=If(tersimpan,Date.Today).Date}
        If minimum.HasValue Then x.MinDate=minimum.Value.Date
        If tersimpan.HasValue Then
            Dim awalBulan=New Date(x.Value.Year,x.Value.Month,1)
            x.MinDate=awalBulan
            Dim akhirBulan=awalBulan.AddMonths(1).AddDays(-1)
            If akhirBulan<x.MaxDate Then x.MaxDate=akhirBulan
        End If
        Field(nama,x)
        Return x
    End Function

    Public Function RencanaKeluar(masuk As DateTimePicker, awal As Date?) As DateTimePicker
        Dim pakai As New CheckBox With {.Text="Rencana keluar",.AutoSize=True,.Checked=awal.HasValue,.Margin=Padding.Empty}
        Dim kalender As New DateTimePicker With {.Format=DateTimePickerFormat.Custom,.Value=If(awal,Date.Today).Date}
        Dim tampilkan As Action=Sub()
            kalender.Enabled=pakai.Checked
            kalender.CustomFormat=If(pakai.Checked,"dd MMMM yyyy","'Belum dijadwalkan'")
        End Sub
        AddHandler pakai.CheckedChanged,Sub() tampilkan()
        AddHandler masuk.ValueChanged,Sub() kalender.MinDate=masuk.Value.Date
        kalender.MinDate=If(kalender.Value<masuk.Value,kalender.Value.Date,masuk.Value.Date)
        tampilkan()
        Field(pakai.Text,kalender,pakai)
        Return kalender
    End Function

    Public Sub Keterangan(teks As String)
        Dim info=Tulisan(teks,10)
        info.ForeColor=Redup
        info.MaximumSize=New Size(LogicalToDeviceUnits(445),0)
        info.Margin=New Padding(0,2,0,LogicalToDeviceUnits(12))
        bidang.RowCount+=1
        bidang.Controls.Add(info,0,bidang.RowCount-1)
        bidang.SetColumnSpan(info,2)
    End Sub

    Public Sub Jalankan(owner As Form, simpan As Action, Optional teksTombol As String="Simpan")
        Dim actions=Baris()
        Dim ok=Tombol(teksTombol,Sub()
                                    simpan()
                                    DialogResult=DialogResult.OK
                                End Sub,True)
        Dim batal=Tombol("Batal",Sub() DialogResult=DialogResult.Cancel)
        actions.Controls.AddRange({ok,batal})
        bidang.RowCount+=1
        bidang.Controls.Add(actions,1,bidang.RowCount-1)
        AcceptButton=ok
        CancelButton=batal
        ShowDialog(owner)
    End Sub
End Class
