# Pertemuan 5: Modul, Fungsi, Prosedur, Array, dan Koleksi Data

Catatan praktikum Pemrograman Visual pertemuan ke-5 mengenai arsitektur modular pada VB.NET, perancangan prosedur (`Sub`) dan fungsi (`Function`), hak akses (*Access Modifier*), struktur data Array (1 Dimensi & Multi-Dimensi), serta jenis-jenis koleksi data dinamis (*List*, *Dictionary*, dan *HashSet*).

---

## 1. Modul dan Hak Akses (*Access Modifier*)

### 1.1 Pengertian Modul (Module)
**Modul (`Module`)** adalah unit kode terpisah dalam VB.NET yang digunakan untuk mengelompokkan variabel global, fungsi, dan prosedur yang dapat digunakan bersama oleh berbagai Form di dalam satu proyek.
- **Tujuan**: Memisahkan logika bisnis (*business logic*) dari logika tampilan (*Form UI*), sehingga arsitektur aplikasi lebih terstruktur, modular, dan terhindar dari duplikasi kode (*reusable*).

### 1.2 Access Modifier (Tingkat Akses)
Menentukan lingkup visibilitas (*scope*) suatu variabel atau metode:
- **`Public`**: Elemen dapat diakses dari mana saja di seluruh proyek (oleh form lain, modul lain, maupun kelas lain).
- **`Private`**: Elemen hanya dapat diakses secara eksklusif dari dalam modul atau kelas tempat elemen tersebut dideklarasikan.

```mermaid
graph TD
    subgraph Modul_ModArray["Module ModArray"]
        F1["Public Function Hitung()"]
        A1["Public nilai()"]
        A2["Public nilai2D(,)"]
        P1["Private varRahasia"]
    end
    subgraph Form_FormArray["Form FormArray"]
        B1["btnTampilkan_Click"]
    end
    B1 -->|Bisa Diakses| F1
    B1 -->|Bisa Diakses| A1
    B1 -->|Bisa Diakses| A2
    B1 -.->|Ditolak / Error| P1
```

---

## 2. Prosedur (`Sub`) vs Fungsi (`Function`)

| Kategori | Prosedur (`Sub`) | Fungsi (`Function`) |
| :--- | :--- | :--- |
| **Definisi** | Blok instruksi yang dirancang untuk menjalankan tugas tertentu tanpa mengembalikan nilai balik. | Blok kode yang menjalankan komputasi dan **mengembalikan suatu nilai** ke pemanggilnya. |
| **Kata Kunci** | `Sub ... End Sub` | `Function ... As TipeData ... End Function` |
| **Pengembalian Nilai** | Tidak mengembalikan nilai (hanya aksi sampingan/mutasi). | Menggunakan instruksi `Return <nilai>` atau menetapkan nama fungsi. |
| **Contoh Penggunaan** | Menampilkan pesan dialog, mereset input formulir, mengatur visibilitas tombol. | Menghitung rumus matematika, memformat teks, memvalidasi dan memfilter koleksi data. |

---

## 3. Struktur Data Array

**Array** adalah struktur data fundamental yang menyimpan kumpulan elemen dengan tipe data yang sama pada blok memori yang berurutan. Karakteristik utama Array di VB.NET adalah:
- **Ukuran Tetap (*Fixed-Size*)**: Jumlah elemen dialokasikan di awal dan tidak dapat diubah secara dinamis tanpa proses realokasi ulang (*ReDim*).
- **Zero-Based Index**: Indeks elemen dimulai dari posisi `0`.

### 3.1 Array Satu Dimensi
Kumpulan data linier satu baris yang diakses menggunakan satu koordinat indeks.
```vb
Public nilai() As Integer = {70, 80, 90, 100}
' Akses elemen pertama : nilai(0) -> 70
' Akses elemen terakhir: nilai(3) -> 100
```

### 3.2 Array Multi-Dimensi (Matriks 2 Dimensi)
Struktur data menyerupai tabel berbaris dan berkolom. Seluruh baris memiliki jumlah kolom yang sama rata.
```vb
Public nilai2D(,) As Integer = {
    {55, 58, 65},   ' Baris 0
    {70, 75, 82},   ' Baris 1
    {84, 86, 90}    ' Baris 2
}
' Akses koordinat: nilai2D(baris, kolom)
' Contoh: nilai2D(1, 2) mengambil Baris 1, Kolom 2 -> Nilai: 82
```

---

## 4. Koleksi Data Lanjutan (.NET Collections)

Selain Array konvensional, .NET menyediakan struktur koleksi data dinamis di namespace `System.Collections.Generic`:

| Jenis Koleksi | Karakteristik Utama | Metode Utama | Contoh Deklarasi |
| :--- | :--- | :--- | :--- |
| **`Array`** | Ukuran tetap, tipe sama, akses via indeks numerik. | `.Length`, `.Clone()` | `Dim arr(4) As Integer` |
| **`List(Of T)`** | Ukuran elastis/dinamis, tipe seragam, akses via indeks numerik berurutan. | `.Add()`, `.Remove()`, `.Count` | `Dim angka As New List(Of Integer)()` |
| **`Dictionary(Of TKey, TValue)`** | Pasangan Kunci-Nilai (*Key-Value*). Kunci unik sebagai pengenal (*identifier*) instan. | `.Add(k, v)`, `.ContainsKey()`, `.Item(k)` | `Dim mhs As New Dictionary(Of String, String)()` |
| **`HashSet(Of T)`** | Himpunan data unik tanpa duplikasi elemen (*set theory*). | `.Add()`, `.Contains()`, `.Remove()` | `Dim setAngka As New HashSet(Of Integer)()` |

---

## 5. Bedah Proyek & Implementasi Kode Praktikum

Praktikum pada folder ini memisahkan logika matematika dan sumber data array ke dalam modul terpisah (`ModArray.vb`), lalu memanfaatkan data tersebut dari antarmuka formulir (`FormArray.vb`).

### 5.1 Modul Logika Data (`ModArray.vb`)

```vb
Module ModArray
    ' Fungsi komputasi dengan percabangan
    Function Hitung(panjang As Integer, lebar As Integer) As Integer
        Dim result As Integer
        If panjang > 50 Then
            result = panjang * lebar          ' Menghitung Luas
        Else
            result = 2 * panjang + 2 * lebar  ' Menghitung Keliling
        End If
        Return result
    End Function

    ' Deklarasi Array 1D yang dapat diakses publik
    Public nilai() As Integer = {70, 80, 90, 100}

    ' Deklarasi Array 2D (Matriks 3x3)
    Public nilai2D(,) As Integer = {
        {55, 58, 65},
        {70, 75, 82},
        {84, 86, 90}
    }
End Module
```

### 5.2 Antarmuka & Event Form (`FormArray.vb`)

```vb
Public Class FormArray
    ' Memanggil dan menampilkan elemen Array 2D ke ListBox
    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        ' Mengambil baris indeks ke-1, kolom indeks ke-2 (bernilai 82)
        lstNilai.Items.Add(nilai2D(1, 2))
    End Sub

    ' Mencegah input selain angka pada kedua TextBox menggunakan multi-handles
    Private Sub txtPanjang_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPanjang.KeyPress, txtLebar.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class
```

### 5.3 Analisis Baris Kode
1. **Akses Data Lintas Berkas**:
   - Variabel `nilai2D` dideklarasikan dengan `Public` di dalam `Module ModArray`, sehingga `FormArray` dapat langsung mengaksesnya tanpa instansiasi objek (`New ModArray`).
2. **Pola Multi-Handles Event**:
   - `Handles txtPanjang.KeyPress, txtLebar.KeyPress` mendemonstrasikan efisiensi satu prosedur event handler untuk menangani validasi keyboard pada lebih dari satu kontrol TextBox secara bersamaan.
3. **Pemanfaatan Nilai Array 2D**:
   - Baris `lstNilai.Items.Add(nilai2D(1, 2))` membaca elemen baris indeks 1 (baris ke-2: `{70, 75, 82}`) pada kolom indeks 2 (kolom ke-3: `82`) dan langsung menambahkannya ke item `lstNilai`.
