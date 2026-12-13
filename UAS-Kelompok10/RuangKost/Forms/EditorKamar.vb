Friend Class EditorKamar
    Inherits EditorForm

    Public ReadOnly Nomor As TextBox
    Public ReadOnly Lantai As NumericUpDown
    Public ReadOnly Tipe As ComboBox
    Public ReadOnly Tarif As NumericUpDown
    Public ReadOnly Rawat As CheckBox

    Public Sub New(kamar As DataRow)
        MyBase.New(If(kamar Is Nothing,"Tambah kamar","Ubah kamar"))
        Nomor=Isian("Nomor kamar",If(kamar Is Nothing,"",CStr(kamar("NomorKamar"))),12)
        Lantai=Angka("Lantai",If(kamar Is Nothing,1D,CDec(kamar("Lantai"))),99)
        Tipe=Daftar("Tipe kamar",JenisKamar.Select(Function(p) p.Nama).ToArray())
        Dim tarifAwal=If(kamar Is Nothing,JenisKamar(0).Harga,CDec(kamar("TarifStandar")))
        If kamar IsNot Nothing Then
            ' Kamar lama dapat memiliki tipe yang dahulu diketik bebas.
            Dim nama=CStr(kamar("TipeKamar"))
            If Not Tipe.Items.Contains(nama) Then Tipe.Items.Add(nama)
            Tipe.SelectedItem=nama
            Tipe.DropDownWidth=TextRenderer.MeasureText(nama,Tipe.Font).Width+LogicalToDeviceUnits(32)
        End If
        Tarif=Angka("Tarif bulanan (Rp)",tarifAwal,Math.Max(999999999D,tarifAwal))
        ' Pasang sesudah inisialisasi agar membuka form tidak menimpa tarif khusus.
        AddHandler Tipe.SelectedIndexChanged,Sub()
            Dim i=Tipe.SelectedIndex
            If i>=0 Then Tarif.Value=If(i<JenisKamar.Length,JenisKamar(i).Harga,tarifAwal)
        End Sub
        Rawat=Centang("Dalam perawatan",kamar IsNot Nothing AndAlso CBool(kamar("DalamPerawatan")))
        Rawat.Enabled=kamar Is Nothing OrElse kamar.IsNull("SewaID")
    End Sub
End Class
