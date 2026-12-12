# Ruang Kost

Proyek UAS Pemrograman Visual Kelompok 10 — Tulus, Yunus, Daffa, dan Brando. Aplikasi desktop VB.NET Windows Forms memakai SQL Server LocalDB. Satu instalasi pada satu akun Windows melayani tiga peran aplikasi.

## Menjalankan di Windows x64

1. [Unduh Ruang Kost untuk Windows x64](Aplikasi-Windows/RuangKost-Windows-x64.zip?raw=true). Ekstrak seluruh ZIP lalu buka **RuangKost.exe**. Paket sudah menyertakan .NET 10.
2. Jika SQL Server Express LocalDB belum terpasang, ikuti petunjuk saat login untuk mengunduh dan menjalankan **SqlLocalDB.msi**, lalu buka kembali aplikasi.
3. Masuk dengan salah satu akun di bawah. Pada percobaan masuk pertama, aplikasi menyiapkan database **RuangKostK10** pada instance **(localdb)\MSSQLLocalDB**. Data contoh dibuat sekali. Pembayaran dan data yang dibuat berikutnya tersimpan setelah aplikasi ditutup.
4. Jika instance LocalDB belum tersedia, jalankan `sqllocaldb info` lewat terminal Windows. Jika daftar belum memuat `MSSQLLocalDB`, jalankan `sqllocaldb create MSSQLLocalDB`. Mulai dengan `sqllocaldb start MSSQLLocalDB`, lalu buka aplikasi kembali. Gunakan akun Windows yang sama untuk semua sesi demo.

| Peran | Username | Kata sandi demo | Tampilan |
|---|---|---|---|
| Pemilik | pemilik01 | KostDemo10! | Denah, tingkat hunian, tagihan dan laporan penerimaan |
| Petugas | petugas01 | KostDemo10! | Data kamar, penghuni, penempatan, tagihan dan pembayaran |
| Penghuni | alya | KostDemo10! | Kamar A-03, tagihan Rp900.000, pembayaran awal Rp600.000 |
| Penghuni | bima | KostDemo10! | Kamar A-01 dan tagihan sendiri Rp850.000 |

Akun ini khusus demonstrasi. Pada halaman **Data penghuni → Tambah penghuni**, petugas bisa membuat identitas dan akun penghuni baru dalam satu penyimpanan. Hak akses berlaku di dalam aplikasi. LocalDB memakai autentikasi Windows dan tersimpan pada komputer pengguna.

### Tampilan dan pintasan

Ekstrak pembaruan ke folder baru. Gunakan akun Windows yang sama agar data LocalDB sebelumnya tetap tersedia. Kartu ringkasan menyesuaikan jumlah kolom saat jendela diubah ukurannya. Jika tabel lebih lebar dari jendela, gulir mendatar di bagian bawah tabel untuk melihat kolom berikutnya.

- **Ctrl+F** memilih kolom pencarian pada halaman yang menyediakannya.
- **Esc** mengosongkan pencarian ketika kursor berada di kolom tersebut.
- **F5** memuat ulang halaman aktif.
- Pada **Laporan bulanan**, pilih bulan dan tahun, lalu tekan **Tampilkan**.

## Pratinjau di Mac

Lihat [PDF pratinjau](Pratinjau-Mac/Pratinjau-Ruang-Kost.pdf) atau [unduh galeri HTML](Pratinjau-Mac/Pratinjau-Ruang-Kost.html?raw=true) dan buka di Safari. Galeri menggambarkan tampilan form dengan data contoh. Pada denah, cari penghuni, pilih status kamar, lalu klik kartu untuk membuka detail. Model bangunan merupakan ilustrasi.

## Alur demonstrasi

1. Masuk sebagai **alya**. Buka **Kost saya** lalu **Tagihan saya**. Pada data awal, sisa bulan berjalan Rp300.000. Keluar dan masuk sebagai **bima** untuk menunjukkan perbedaan data.
2. Masuk sebagai **petugas01**. Di **Tagihan**, pilih Alya, tekan **Catat pembayaran**, pilih Transfer dan bayar sisa Rp300.000. Tagihan menjadi Lunas.
3. Di **Data penghuni**, pilih Alya, tekan **Masuk / pindah kamar**, dan pilih B-01. Lihat perubahan pada **Denah kamar** dan **Riwayat kamar**. Tagihan yang sudah diterbitkan tetap Rp900.000.
4. Masuk sebagai **pemilik01**, buka **Laporan bulanan**. Pada data awal ditambah transaksi langkah 2, penerimaan bulan demo menjadi Rp900.000. Daftar menampilkan kedua pembayaran beserta nama petugasnya.
5. Tutup aplikasi, buka kembali dan periksa status tagihan serta penempatan. Untuk demo CRUD, gunakan kamar baru yang belum memiliki riwayat. Hapus melalui **Denah kamar → klik kamar → Hapus**. Untuk penghuni, tombol Hapus tersedia di **Data penghuni**.

## Aturan data

- Satu penghuni memiliki maksimal satu sewa aktif. Satu kamar dapat ditempati satu sewa aktif. Kamar dalam perawatan hanya dapat ditempati setelah status perawatannya berakhir.
- Masuk, pindah, dan keluar dicatat per hari pada saat operasi. Bulan masuk dikenakan tarif penuh. Pada perpindahan, tarif tujuan berlaku untuk tagihan mulai bulan berikutnya. Riwayat dan nominal yang sudah diterbitkan dipertahankan.
- Tagihan pertama dibuat saat masuk. Tombol **Terbitkan tagihan** mengisi periode yang terlewat sampai bulan berjalan untuk seluruh sewa aktif. Sistem juga mengisi periode yang terlewat sebelum pindah/keluar. Jatuh tempo adalah tanggal 10, atau sembilan hari setelah tanggal masuk untuk bulan pertama.
- Setiap pembayaran menaut ke satu tagihan. Pembayaran melebihi sisa ditolak. Laporan pemasukan dikelompokkan menurut tanggal pembayaran. Angka sisa tagihan di laporan adalah saldo terkini dari tagihan yang diterbitkan pada periode terpilih.
- Skema dan data contoh tersedia di **RuangKost/Database**. Aplikasi menyimpan hash PBKDF2-SHA256 dengan salt acak per akun dan 210.000 iterasi. SQL berparameter dan transaksi database digunakan pada operasi penulisan.

## Pengujian dan screenshot

Untuk mengembangkan aplikasi, gunakan **Visual Studio 2026**, workload **.NET desktop development**, dan .NET SDK 10. Buka **RuangKost.slnx** lalu tekan **F5**.

Jalankan dari folder yang berisi **RuangKost.slnx**, dengan .NET SDK 10. Kedua utilitas Windows membuat database uji sementara dengan nama unik dan menghapus database uji tersebut setelah selesai.

```powershell
dotnet run --project Uji/Data/UjiData.vbproj
dotnet run --project Uji/Tampilan/UjiTampilan.vbproj
```

Perintah pertama menguji login, isolasi data, cicilan, perhitungan pemasukan, pindah/keluar, perlindungan riwayat, dan CRUD melalui LocalDB. Perintah kedua memeriksa ukuran tombol, kartu dan kolom tabel saat lebar jendela berubah pada ketiga peran, lalu menyimpan enam PNG di **Screenshot/<waktu>**. Jika dijalankan dari folder solution, utilitas juga membuat **Laporan-dengan-screenshot.html** di folder hasil. Buka dokumen itu di browser dan pilih Cetak → Simpan sebagai PDF untuk menyertakan gambar asli. Jalankan pada desktop Windows yang terbuka dan biarkan jendela aplikasi terlihat selama pengambilan gambar. Untuk memeriksa skrip, hash, dan pembatasan peran pada mesin tanpa LocalDB:

```powershell
dotnet run --project Uji/Data/UjiData.vbproj -- --tanpa-db
```

## Dokumen kelompok

**Laporan-Kelompok-10.pdf** memuat tujuan, rancangan halaman, relasi, implementasi, dan cakupan pengujian. Sebelum pengumpulan, sertakan screenshot dari Windows, hasil uji LocalDB aktual, dan kontribusi nyata masing-masing anggota. Pembagian kerja di laporan merupakan usulan untuk diverifikasi kelompok.
