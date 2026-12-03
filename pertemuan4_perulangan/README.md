# Pertemuan 4: Struktur Perulangan (Looping)

Catatan praktikum Pemrograman Visual pertemuan ke-4 mengenai teknik perulangan (*looping*), klasifikasi *counted loop* vs *uncounted loop*, perulangan bersarang (*nested loop*), serta implementasi perulangan maju dan mundur menggunakan kontrol `ListBox` pada Windows Forms.

---

## 1. Konsep Dasar Perulangan (Looping)

**Perulangan** adalah struktur kontrol alur yang menjalankan sekumpulan blok perintah berulang kali selama kondisi tertentu bernilai benar (*Boolean True*) atau sebanyak batasan iterasi yang telah ditetapkan sebelumnya.

```mermaid
flowchart TD
    subgraph Counted_Loop["Counted Loop (For...Next)"]
        F1["Inisialisasi Variabel Pengontrol (i = Mulai)"] --> F2{"i <= Akhir ? (atau >= Akhir jika Step negatif)"}
        F2 -- Ya --> F3["Jalankan Blok Perintah"]
        F3 --> F4["Perbarui Nilai i (i = i + Step)"]
        F4 --> F2
        F2 -- Tidak --> F5["Selesai Loop"]
    end
```

### 1.1 Tujuan dan Manfaat
- **Mengautomasi Pekerjaan Berulang**: Menghindari penulisan instruksi berulang secara manual (*Don't Repeat Yourself / DRY*).
- **Pengolahan Data Massal**: Menelusuri seluruh elemen dalam koleksi data (*Array*, *List*, atau baris tabel database).
- **Efisiensi & Pemeliharaan Kode**: Kode menjadi lebih ringkas, mudah dibaca, dan mudah diperbaiki.

---

## 2. Klasifikasi Tipe Perulangan

Secara umum, struktur perulangan terbagi menjadi dua klasifikasi utama:

### 2.1 Counted Loop (Jumlah Terhitung)
Jumlah perulangan telah diketahui secara pasti sebelum perulangan dimulai.
- **`For ... Next`**:
  ```vb
  For i As Integer = 1 To 10 Step 1
      lstHasil.Items.Add(i)
  Next
  ```
  - **Variabel Pengontrol**: Mengatur posisi nilai hitungan saat ini.
  - **`Step`**: Menentukan interval perubahan nilai perulangan.
    - `Step 1` (default): Melangkah naik (increment).
    - `Step -1`: Melangkah turun / hitung mundur (decrement).

### 2.2 Uncounted Loop (Berdasarkan Kondisi)
Jumlah iterasi tidak dapat dipastikan di awal, bergantung pada evaluasi kondisi selama proses komputasi berlangsung.

1. **`While ... End While` (Pengecekan di Awal)**:
   - Kondisi diuji **sebelum** blok kode dieksekusi. Jika sejak awal bernilai `False`, instruksi di dalamnya tidak akan pernah dijalankan sama sekali (0 kali).
   ```vb
   Dim i As Integer = 1
   While i <= 10
       lstHasil.Items.Add(i)
       i += 1
   End While
   ```
2. **`Do ... Loop While` (Pengecekan di Akhir)**:
   - Blok instruksi dijalankan terlebih dahulu, baru kemudian kondisi diuji di akhir iterasi. Menjamin perulangan berjalan **minimal satu kali**.
   ```vb
   Dim i As Integer = 1
   Do
       lstHasil.Items.Add(i)
       i += 1
   Loop While i <= 10
   ```

---

## 3. Nested Loop (Perulangan Bersarang)

**Nested Loop** adalah kondisi di mana terdapat satu struktur perulangan di dalam badan perulangan lainnya.
- Perulangan bagian luar (*outer loop*) akan memicu perulangan bagian dalam (*inner loop*) untuk berjalan penuh sampai selesai pada setiap satu siklus iterasi luar.
- Pola ini lazim digunakan untuk mengolah matriks 2D, tabel baris-kolom, atau kombinasi pasangan data.

```vb
For i As Integer = 1 To 3
    For j As Integer = 1 To 3
        lstHasil.Items.Add(i & " - " & j)
    Next
Next
```

---

## 4. Bedah Proyek & Implementasi Kode Praktikum

Pada praktikum ini dibuat formulir **`FrmPerulangan.vb`** yang memungkinkan pengguna menginput nilai batas awal dan akhir, kemudian menampilkan urutan angka ke dalam kontrol `ListBox` (`lstHasil`).

### 4.1 Desain Antarmuka (`FrmPerulangan.Designer.vb`)
- `txtNilaiAwal` : TextBox untuk memasukkan angka awal perulangan.
- `txtNilaiAkhir` : TextBox untuk memasukkan angka batas akhir perulangan.
- `btnInput` : Button untuk memicu eksekusi perulangan.
- `lstHasil` : ListBox untuk menampung deretan angka output.

### 4.2 Kode Sumber (`FrmPerulangan.vb`)

```vb
Public Class FrmPerulangan
    ' Pembatasan input numerik pada kotak teks
    Private Sub txtNilaiAwal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilaiAwal.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtNilaiAkhir_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilaiAkhir.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' Logika perulangan saat tombol diklik
    Private Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        Dim nilaiAwal As Integer
        Dim nilaiAkhir As Integer

        ' Validasi konversi tipe data
        If Not Integer.TryParse(txtNilaiAwal.Text, nilaiAwal) Then
            MessageBox.Show("Masukkan dalam bentuk Angka")
            txtNilaiAwal.Focus()
            Return
        End If

        If Not Integer.TryParse(txtNilaiAkhir.Text, nilaiAkhir) Then
            MessageBox.Show("Masukkan dalam bentuk Angka")
            txtNilaiAkhir.Focus()
            Return
        End If

        ' Bersihkan item ListBox sebelum mengisi hasil baru
        lstHasil.Items.Clear()

        ' Logika Arah Perulangan
        If nilaiAwal <= nilaiAkhir Then
            ' Hitung Maju (Increment): nilaiAwal ke nilaiAkhir
            For i As Integer = nilaiAwal To nilaiAkhir
                lstHasil.Items.Add(i)
            Next
        Else
            ' Hitung Mundur (Decrement): nilaiAwal ke nilaiAkhir dengan Step -1
            For i As Integer = nilaiAwal To nilaiAkhir Step -1
                lstHasil.Items.Add(i)
            Next
        End If
    End Sub
End Class
```

### 4.3 Analisis Baris Kode
1. **`lstHasil.Items.Clear()`**:
   - Menghapus seluruh elemen yang ada di dalam `ListBox` sebelum perulangan baru dimulai, sehingga data lama tidak bertumpuk.
2. **Kondisi Maju vs Mundur**:
   - Jika nilai awal lebih kecil atau sama dengan nilai akhir ($awal \le akhir$), digunakan perulangan naik standar `For i As Integer = nilaiAwal To nilaiAkhir`.
   - Jika nilai awal lebih besar dari nilai akhir ($awal > akhir$), digunakan parameter `Step -1` untuk menurunkan variabel pengontrol secara bertahap pada setiap iterasi.
3. **`lstHasil.Items.Add(i)`**:
   - Memasukkan nilai hasil iterasi saat ini ke dalam koleksi baris `ListBox`.
