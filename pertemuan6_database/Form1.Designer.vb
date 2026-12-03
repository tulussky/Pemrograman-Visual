<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnTambah = New Button()
        lblNma = New Label()
        lblNIM = New Label()
        lblJurusan = New Label()
        dgvMahasiswa = New DataGridView()
        txtNama = New TextBox()
        txtNIM = New TextBox()
        txtJurusan = New TextBox()
        btnTampilkan = New Button()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnTambah
        ' 
        btnTambah.Font = New Font("Segoe UI", 15F)
        btnTambah.Location = New Point(565, 267)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(127, 63)
        btnTambah.TabIndex = 0
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' lblNma
        ' 
        lblNma.AutoSize = True
        lblNma.Location = New Point(488, 95)
        lblNma.Name = "lblNma"
        lblNma.Size = New Size(39, 15)
        lblNma.TabIndex = 1
        lblNma.Text = "Nama"
        ' 
        ' lblNIM
        ' 
        lblNIM.AutoSize = True
        lblNIM.Location = New Point(488, 134)
        lblNIM.Name = "lblNIM"
        lblNIM.Size = New Size(30, 15)
        lblNIM.TabIndex = 2
        lblNIM.Text = "NIM"
        ' 
        ' lblJurusan
        ' 
        lblJurusan.AutoSize = True
        lblJurusan.Location = New Point(488, 175)
        lblJurusan.Name = "lblJurusan"
        lblJurusan.Size = New Size(47, 15)
        lblJurusan.TabIndex = 3
        lblJurusan.Text = "Jurusan"
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(28, 46)
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.Size = New Size(419, 253)
        dgvMahasiswa.TabIndex = 4
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(549, 92)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(206, 23)
        txtNama.TabIndex = 5
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(549, 131)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(206, 23)
        txtNIM.TabIndex = 6
        ' 
        ' txtJurusan
        ' 
        txtJurusan.Location = New Point(549, 175)
        txtJurusan.Name = "txtJurusan"
        txtJurusan.Size = New Size(206, 23)
        txtJurusan.TabIndex = 7
        ' 
        ' btnTampilkan
        ' 
        btnTampilkan.Location = New Point(200, 326)
        btnTampilkan.Name = "btnTampilkan"
        btnTampilkan.Size = New Size(75, 23)
        btnTampilkan.TabIndex = 8
        btnTampilkan.Text = "Tampilkan"
        btnTampilkan.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnTampilkan)
        Controls.Add(txtJurusan)
        Controls.Add(txtNIM)
        Controls.Add(txtNama)
        Controls.Add(dgvMahasiswa)
        Controls.Add(lblJurusan)
        Controls.Add(lblNIM)
        Controls.Add(lblNma)
        Controls.Add(btnTambah)
        Name = "Form1"
        Text = "Form1"
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnTambah As Button
    Friend WithEvents lblNma As Label
    Friend WithEvents lblNIM As Label
    Friend WithEvents lblJurusan As Label
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents txtJurusan As TextBox
    Friend WithEvents btnTampilkan As Button

End Class
