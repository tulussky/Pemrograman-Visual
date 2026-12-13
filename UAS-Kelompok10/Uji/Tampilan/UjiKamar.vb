Imports System.Data
Imports System.Windows.Forms
Imports RuangKost

Friend Module UjiKamar
    Private Sub Cek(benar As Boolean, keterangan As String)
        If Not benar Then Throw New InvalidOperationException(keterangan)
        Console.WriteLine("Lulus - " & keterangan)
    End Sub

    Public Sub Periksa()
        Using f As New EditorKamar(Nothing)
            f.Show()
            Cek(f.Tipe.DropDownStyle=ComboBoxStyle.DropDownList AndAlso f.Tipe.Items.Count=3,"Tiga tipe kamar tersedia")
            Cek(f.Tipe.Text="Standar" AndAlso f.Tarif.Value=850000D,"Tarif awal Standar")
            f.Tipe.SelectedItem="Superior"
            Cek(f.Tarif.Value=900000D,"Tarif otomatis Superior")
            f.Tipe.SelectedItem="Deluxe"
            Cek(f.Tarif.Value=1100000D,"Tarif otomatis Deluxe")
            f.Tarif.Value=1050000D
            f.Lantai.Value=2
            Cek(Not f.Tarif.ReadOnly AndAlso f.Tarif.Value=1050000D,"Tarif manual bertahan saat lantai diubah")
            f.Tipe.SelectedItem="Standar"
            Cek(f.Tarif.Value=850000D,"Pilihan baru mengisi ulang tarif")
            TataLetak.Periksa(f)
        End Using
        Dim tabel As New DataTable()
        For Each nama In {"NomorKamar","Lantai","TipeKamar","TarifStandar","DalamPerawatan","SewaID"}
            tabel.Columns.Add(nama,GetType(Object))
        Next
        Dim kamar=tabel.Rows.Add("C-09",3,"Superior",945000D,False,12)
        Using f As New EditorKamar(kamar)
            f.Show()
            Cek(f.Tipe.Text="Superior" AndAlso f.Tarif.Value=945000D,"Ubah kamar mempertahankan tarif tersimpan")
            Cek(Not f.Rawat.Enabled,"Kamar terisi tidak bisa ditandai dalam perawatan")
        End Using
        kamar("TipeKamar")="Ekonomi"
        kamar("SewaID")=DBNull.Value
        Using f As New EditorKamar(kamar)
            f.Show()
            Cek(f.Tipe.Text="Ekonomi" AndAlso f.Rawat.Enabled,"Tipe lama tetap tersedia pada kamar kosong")
            f.Tipe.SelectedItem="Deluxe"
            f.Tipe.SelectedItem="Ekonomi"
            Cek(f.Tarif.Value=945000D,"Kembali ke tipe lama mengembalikan tarifnya")
        End Using
        Dim foto={"Standar","Superior","Deluxe","Ekonomi"}.Select(Function(t) VisualKamar.FotoKamar(t))
        Cek(foto.Distinct().Count()=4,"Foto setiap tipe berbeda dan tipe lama memakai gambar cadangan")
    End Sub
End Module
