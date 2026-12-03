# Pertemuan 6: Integrasi Database Relasional (PostgreSQL & Supabase via Npgsql di VB.NET)

Catatan praktikum Pemrograman Visual pertemuan ke-6 mengenai konektivitas database relasional, platform *Backend-as-a-Service* (BaaS) Supabase, konfigurasi *Connection String* pada `.NET`, pemanfaatan data provider `Npgsql` (ADO.NET), arsitektur modular database, serta operasi CRUD (*Create, Read, Update, Delete*) yang aman dari serangan SQL Injection.

---

## 1. Konsep Dasar Database & Arsitektur Konektivitas

### 1.1 Database dan PostgreSQL
- **Database**: Kumpulan data terstruktur yang disimpan secara permanen pada sistem penyimpanan agar dapat diakses, dikelola, dimanipulasi, dan dijaga konsistensinya oleh aplikasi.
- **PostgreSQL**: Sistem Manajemen Basis Data Relasional Objek (*Object-Relational Database Management System* / ORDBMS) tingkat enterprise yang bersifat *open-source*, memiliki standar SQL yang kuat, reliabilitas tinggi, serta konkurensi canggih (*ACID compliant*).

### 1.2 Supabase (PostgreSQL Cloud)
**Supabase** adalah platform *Backend-as-a-Service* (BaaS) berbasis cloud yang menyediakan instans PostgreSQL siap pakai. Supabase menyediakan:
- Mesin database PostgreSQL terkelola (*managed database*).
- Dashboard administrasi web untuk membuat tabel, melihat skema, dan menjalankan query SQL.
- Endpoint koneksi fisik (Connection String URI) untuk menghubungkan aplikasi eksternal via port standard (biasanya 5432 atau 6543 untuk transaction pooler).

### 1.3 Npgsql (ADO.NET Data Provider)
**Npgsql** adalah pustaka driver ADO.NET sumber terbuka yang berfungsi sebagai jembatan komunikasi utama antara ekosistem aplikasi .NET (C#, VB.NET) dengan server PostgreSQL.

```mermaid
flowchart LR
    subgraph Client_App["Aplikasi Windows Forms (VB.NET)"]
        UI["Form1 (UI Controls)"] --> Logic["ModQuery / ModFunction"]
    end
    subgraph Data_Provider["Npgsql (ADO.NET Driver)"]
        Conn["NpgsqlConnection"]
        Cmd["NpgsqlCommand (Parameterized)"]
        Adapter["NpgsqlDataAdapter"]
    end
    subgraph Cloud_Backend["Supabase Cloud"]
        PG[("PostgreSQL Database")]
    end

    Logic --> Conn
    Logic --> Cmd
    Logic --> Adapter
    Conn <-->|Koneksi Jaringan TCP/IP & SSL| PG
    Cmd -->|Eksekusi Kueri SQL| PG
    PG -->|Kumpulan Baris Data| Adapter
    Adapter -->|Isi Data| DT["DataTable di Memori"]
    DT -->|Tampilkan| UI
```

---

## 2. Komponen Inti Npgsql (ADO.NET)

1. **`NpgsqlConnection`**:
   - Berfungsi membuat, membuka (`conn.Open()`), mengelola sesi otentikasi jaringan, dan menutup koneksi fisik ke server database.
2. **`NpgsqlCommand`**:
   - Mendefinisikan kueri SQL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) dan mengeksekusinya terhadap database.
   - Metode penting:
     - `ExecuteNonQuery()`: Mengeksekusi perintah manipulasi data (INSERT/UPDATE/DELETE) dan mengembalikan jumlah baris yang terpengaruh.
     - `ExecuteScalar()`: Mengambil satu nilai tunggal (misal `COUNT(*)`).
     - `ExecuteReader()`: Mengambil aliran data baris demi baris (*forward-only stream*).
3. **`NpgsqlDataAdapter`**:
   - Komponen jembatan pembaca data yang mengeksekusi perintah SELECT dan secara otomatis memetakan hasilnya ke dalam objek tabel di memori (`DataTable` / `DataSet`) melalui perintah `adapter.Fill(dataTable)`.
4. **`NpgsqlCommandBuilder`**:
   - Utilitas yang otomatis membangkitkan kueri INSERT, UPDATE, dan DELETE dari perintah SELECT yang ada pada data adapter.

---

## 3. Desain Arsitektur Modular Database

Pada proyek praktikum ini, kode dibagi menjadi tiga modul terpisah untuk menerapkan prinsip pemisahan tanggung jawab (*Separation of Concerns*):

1. **`ModDatabase.vb`**: Mengelola konfigurasi koneksi (`appsettings.json`) dan pembukaan koneksi.
2. **`ModFunction.vb`**: Fungsi generik eksekusi kueri (pengambilan `DataTable` dan eksekusi non-query berparameter).
3. **`ModQuery.vb`**: Berisi kueri SQL spesifik entitas (misal: tambah mahasiswa, tampilkan seluruh mahasiswa).
4. **`Form1.vb`**: Antarmuka antarmuka grafis yang memanggil `ModQuery` dan menampilkan hasilnya pada `DataGridView`.

---

## 4. Bedah Proyek & Implementasi Kode Praktikum

### 4.1 Konfigurasi Koneksi (`appsettings.json`)
Menyimpan kredensial database di luar kode program agar aman dan fleksibel:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=aws-0-ap-southeast-1.pooler.supabase.com;Port=6543;Username=postgres.xxx;Password=xxx;Database=postgres;Pooling=true;"
  }
}
```

### 4.2 Pembacaan Konfigurasi & Modul Koneksi (`ModDatabase.vb`)

```vb
Imports Microsoft.Extensions.Configuration
Imports Npgsql

Module ModDatabase
    ' Membaca Connection String dari berkas appsettings.json
    Public Function GetConnectionString() As String
        Dim config As IConfiguration =
            New ConfigurationBuilder() _
            .SetBasePath(AppContext.BaseDirectory) _
            .AddJsonFile("appsettings.json", optional:=False, reloadOnChange:=True) _
            .Build()

        Return config.GetConnectionString("DefaultConnection")
    End Function

    ' Menguji apakah koneksi fisik ke server database berhasil
    Public Sub DatabaseKoneksi()
        Try
            Using conn As New NpgsqlConnection(GetConnectionString())
                conn.Open()
                MessageBox.Show("Koneksi database berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi database gagal:" & vbCrLf & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module
```
> [!NOTE]
> Blok `Using conn As New NpgsqlConnection(...)` memastikan objek koneksi selalu ditutup (`conn.Close()`) dan dibebaskan dari memori (*disposed*) secara otomatis, bahkan jika terjadi *runtime exception*.

### 4.3 Mesin Eksekusi Kueri Generik (`ModFunction.vb`)

```vb
Imports Npgsql
Imports System.Data

Module ModFunction
    ' Mengambil data dari tabel dan mengisinya ke DataTable di memori
    Public Function AmbilData(query As String) As DataTable
        Dim dt As New DataTable
        Try
            Using conn As New NpgsqlConnection(ModDatabase.GetConnectionString())
                conn.Open()
                Using cmd As New NpgsqlCommand(query, conn)
                    Using adapter As New NpgsqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data:" & vbCrLf & ex.Message, "Error Database")
        End Try
        Return dt
    End Function

    ' Mengeksekusi manipulasi data (INSERT/UPDATE/DELETE) dengan kueri berparameter
    Public Function EksekusiData(query As String, parameters As Dictionary(Of String, Object)) As Boolean
        Try
            Using conn As New NpgsqlConnection(ModDatabase.GetConnectionString())
                conn.Open()
                Using cmd As New NpgsqlCommand(query, conn)
                    ' Menyematkan parameter SQL untuk menangkal SQL Injection
                    For Each parameter In parameters
                        cmd.Parameters.AddWithValue(parameter.Key, parameter.Value)
                    Next
                    cmd.ExecuteNonQuery()
                    Return True
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mengeksekusi data:" & vbCrLf & ex.Message, "Error Database")
            Return False
        End Try
    End Function
End Module
```

### 4.4 Kueri Entitas Spesifik (`ModQuery.vb`)

```vb
Imports System.Data

Module ModQuery
    ' Menyimpan data baru dengan parameter aman
    Public Function TambahData(nim As String, nama As String, jurusan As String) As Boolean
        Dim query As String =
            "INSERT INTO mahasiswa (nim, nama, jurusan) " &
            "VALUES (@nim, @nama, @jurusan)"

        Dim parameters As New Dictionary(Of String, Object) From {
            {"@nim", nim},
            {"@nama", nama},
            {"@jurusan", jurusan}
        }
        Return ModFunction.EksekusiData(query, parameters)
    End Function

    ' Membaca semua data mahasiswa terurut
    Public Function TampilkanData() As DataTable
        Return ModFunction.AmbilData("SELECT * FROM mahasiswa ORDER BY id ASC")
    End Function
End Module
```

### 4.5 Interaksi Form (`Form1.vb`)

```vb
Public Class Form1
    ' Menampilkan data ke DataGridView
    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        dgvMahasiswa.AutoGenerateColumns = True
        dgvMahasiswa.DataSource = ModQuery.TampilkanData()
    End Sub

    ' Menyimpan input ke database
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If ModQuery.TambahData(txtNIM.Text, txtNama.Text, txtJurusan.Text) Then
            MessageBox.Show("Data Berhasil Disimpan", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Refresh data pada grid
            dgvMahasiswa.DataSource = ModQuery.TampilkanData()
        End If
        ' Bersihkan isian
        txtNama.Clear()
        txtNIM.Clear()
        txtJurusan.Clear()
        txtNIM.Focus()
    End Sub
End Class
```

---

## 5. Ringkasan Keamanan & Best Practices
1. **Gunakan Parameterized Queries**: Selalu gunakan `@parameter` dan `cmd.Parameters.AddWithValue`. Jangan pernah menggabungkan string kueri secara manual (`"INSERT ... '" & txtNama.Text & "'"`), karena dapat membuka celah berbahaya **SQL Injection**.
2. **Gunakan Blok `Using`**: Selalu bungkus `NpgsqlConnection`, `NpgsqlCommand`, dan `NpgsqlDataAdapter` dalam blok `Using` agar koneksi database ditutup kembali secara otomatis ke connection pool.
3. **Pemisahan Konfigurasi**: Simpan connection string di `appsettings.json`, bukan ditulis secara *hard-coded* di dalam berkas kode VB.
