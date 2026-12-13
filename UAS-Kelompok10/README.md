# Ruang Kost

Proyek UAS Pemrograman Visual Kelompok 10 — Tulus, Yunus, Daffa, dan Brando. Aplikasi desktop VB.NET Windows Forms memakai SQL Server LocalDB. Aplikasi dapat digunakan sendiri atau terhubung ke layanan bersama oleh pemilik, petugas, dan penghuni.

## Beberapa laptop

**[Simulasi tiga laptop](Pratinjau-Mac/Contoh-3-Laptop.html?raw=true)** · **[Panduan aktivasi server](Server/PANDUAN.md)** · **[Paket server .NET 10](Aplikasi-Windows/RuangKost-Server.zip?raw=true)**

- **Windows VPS tanpa laptop pusat.** [Unduh paket VPS](Aplikasi-Windows/RuangKost-Windows-VPS.zip?raw=true) dan ikuti [panduan Windows VPS](Server/WINDOWS-VPS.md). Server menjalankan LocalDB, membuat kode RK3 dan sandi awal acak. Di setiap laptop pilih **Koneksi antar laptop**, tempel kode RK3 dan tekan **Gabung**. Periksa IP sebelum masuk. Kalian perlu menyediakan VPS sendiri. Soal menyebut LocalDB, sewa VPS bersifat opsional.
- **Server berdomain.** Untuk layanan HTTPS yang memiliki domain dan sertifikat tepercaya, gunakan [panduan server RK2](Server/PANDUAN.md).
- **Demo Wi-Fi tanpa hosting.** Pasang LocalDB di satu laptop. Pada halaman masuk pilih **Koneksi antar laptop**, pilih alamat Wi-Fi yang sesuai dan tekan **Mulai sebagai pusat**. Salin kode RK1 sesuai peran dan bagikan secara privat. Di laptop lain pilih **Koneksi antar laptop**, tempel kode, lalu pilih **Gabung**. Biarkan pusat tetap menyala. Gunakan jaringan privat tepercaya yang mengizinkan komunikasi antarperangkat. Izinkan aplikasi di firewall jaringan privat jika diminta. Pusat mendengarkan TCP 47110 hanya pada alamat yang dipilih. Gunakan kode baru setiap kali pusat dimulai.
- **Mode lokal.** Login langsung untuk menggunakan LocalDB milik akun Windows ini. Database setiap laptop berdiri sendiri. Data lama tidak digabung otomatis.

Kode penghuni melayani pendaftaran dan login penghuni. Kode pengelola melayani login petugas dan pemilik. Laptop yang bergabung tidak memerlukan LocalDB. Gabung kembali saat membuka aplikasi kembali. Ringkasan dan Kost saya memeriksa perubahan setiap lima detik. Tekan **F5** di halaman lainnya.

## Menjalankan di Windows x64

1. [Unduh Ruang Kost untuk Windows x64](Aplikasi-Windows/RuangKost-Windows-x64.zip?raw=true). Ekstrak seluruh ZIP lalu buka **RuangKost.exe**. Paket sudah menyertakan .NET 10.
2. Untuk penggunaan online, gabung memakai kode RK3 atau RK2 sebelum login. Untuk penggunaan lokal, jika SQL Server Express LocalDB belum terpasang, ikuti petunjuk saat login untuk mengunduh dan menjalankan **SqlLocalDB.msi**, lalu buka kembali aplikasi.
3. Gunakan salah satu akun demo atau pilih **Daftar akun penghuni**. Dalam mode lokal, saat pertama kali masuk atau mendaftar, aplikasi menyiapkan database **RuangKostK10** pada instance **(localdb)\MSSQLLocalDB**. Data contoh dibuat sekali. Pembayaran dan data yang dibuat berikutnya tersimpan setelah aplikasi ditutup.
4. Jika instance LocalDB belum tersedia, jalankan `sqllocaldb info` lewat terminal Windows. Jika daftar belum memuat `MSSQLLocalDB`, jalankan `sqllocaldb create MSSQLLocalDB`. Mulai dengan `sqllocaldb start MSSQLLocalDB`, lalu buka aplikasi kembali. Gunakan akun Windows yang sama untuk semua sesi demo lokal.

**Akun demo lokal** — Untuk VPS gunakan sandi awal privat dari menu 3 pada server.

| Peran | Username | Kata sandi demo | Tampilan |
|---|---|---|---|
| Pemilik | pemilik01 | KostDemo10! | Denah, tingkat hunian, tagihan dan laporan penerimaan |
| Petugas | petugas01 | KostDemo10! | Data kamar, penghuni, penempatan, tagihan dan pembayaran |
| Penghuni | alya | KostDemo10! | Kamar A-03, tagihan Rp900.000, pembayaran awal Rp600.000 |
| Penghuni | bima | KostDemo10! | Kamar A-01 dan tagihan sendiri Rp850.000 |

Keempat akun di atas khusus demonstrasi. Gunakan data fiktif. Semua peserta harus memilih server yang sama agar dapat melihat perubahan dari laptop lain sesuai peran.

### Daftar akun penghuni

1. Pilih **Daftar akun penghuni** di bawah tombol **Masuk**. Isi nama lengkap, nomor HP, kontak darurat, username, dan kata sandi dua kali. Gunakan nomor HP 8–15 digit, username 3–40 karakter tanpa spasi, dan kata sandi minimal 8 karakter.
2. Tekan **Daftar**. Aplikasi membuat profil dan akun **Penghuni** secara bersamaan. Username sudah terisi saat kembali ke halaman masuk. Masukkan kata sandi lalu pilih **Masuk**.
3. Periksa halaman **Kost saya**. Penghuni baru belum memiliki kamar atau tagihan. Di laptop pengelola, masuk sebagai **petugas01** untuk melanjutkan demo. Jika hanya memakai satu laptop lokal, keluar dari akun penghuni terlebih dahulu.
4. Di **Data penghuni**, pilih nama pendaftar lalu **Masuk / pindah kamar**. Pilih kamar kosong dan konfirmasi penempatan. Tagihan bulan pertama akan muncul di akun penghuni.

Jika petugas sudah membuat akun lewat **Tambah penghuni**, gunakan akun itu. Username dan nomor HP yang terdaftar tidak bisa dipakai ulang. Pendaftaran mandiri hanya tersedia untuk penghuni. Hak akses berlaku di dalam aplikasi.

### Ekspor dan cetak pembayaran

Buka **Laporan bulanan** sebagai pemilik atau petugas, pilih bulan dan tahun, lalu tekan **Tampilkan**. Penghuni bisa membuka **Pembayaran saya** untuk transaksi sendiri dari seluruh periode.

- Gunakan pencarian untuk menyaring transaksi. **Ekspor CSV** dan **Cetak laporan** mengikuti urutan dan hasil yang terlihat. Kartu ringkasan tetap menampilkan total seluruh periode.
- Untuk bukti satu pembayaran, pilih baris transaksi lalu tekan **Cetak kuitansi**. Setiap cicilan memiliki nomor kuitansi tersendiri.
- Pada pratinjau, pilih **Simpan PDF** atau **Cetak…**. Penyimpanan PDF dapat digunakan tanpa printer. Aplikasi memakai PDFsharp dan font Noto Sans. [Lihat lisensi](RuangKost/Dokumen/LISENSI.txt).

### Tampilan dan pintasan

Ekstrak pembaruan ke folder baru. Dalam mode lokal, gunakan akun Windows yang sama agar data LocalDB sebelumnya tetap tersedia. Kartu ringkasan menyesuaikan jumlah kolom saat jendela diubah ukurannya. Jika tabel lebih lebar dari jendela, gulir mendatar di bagian bawah tabel untuk melihat kolom berikutnya.

- **Ctrl+F** memilih kolom pencarian pada halaman yang menyediakannya.
- **Esc** mengosongkan pencarian ketika kursor berada di kolom tersebut.
- **F5** memuat ulang halaman aktif.
- Pada **Laporan bulanan**, pilih bulan dan tahun, lalu tekan **Tampilkan**.

## Pratinjau di Mac

Lihat [PDF pratinjau](Pratinjau-Mac/Pratinjau-Ruang-Kost.pdf) atau [unduh galeri HTML](Pratinjau-Mac/Pratinjau-Ruang-Kost.html?raw=true) dan buka di Safari. Galeri HTML memuat pratinjau pendaftaran dan contoh dokumen pembayaran. Pilih **Login → Daftar akun penghuni** untuk melihat formulir simulasi. Pendaftaran sebenarnya dilakukan di aplikasi Windows. Pada denah, cari penghuni, pilih status kamar, lalu klik kartu untuk membuka detail. Model bangunan merupakan ilustrasi.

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

Perintah pertama menguji jaringan lokal, WSS, akses ke database bersama, pendaftaran, login, CSV, PDF, isolasi data, cicilan, perhitungan pemasukan, pindah/keluar, perlindungan riwayat, dan CRUD melalui LocalDB. Perintah kedua memeriksa ukuran tombol, kartu dan kolom tabel saat lebar jendela berubah pada ketiga peran, lalu menyimpan enam PNG di **Screenshot/<waktu>**. Jika dijalankan dari folder solution, utilitas juga membuat **Laporan-dengan-screenshot.html** di folder hasil. Buka dokumen itu di browser dan pilih Cetak → Simpan sebagai PDF untuk menyertakan gambar asli. Jalankan pada desktop Windows yang terbuka dan biarkan jendela aplikasi terlihat selama pengambilan gambar. Gunakan perintah berikut untuk menguji skrip, hash, dokumen, validasi, tiga sesi TLS dan server WSS pada loopback dengan data simulasi tanpa LocalDB.

```powershell
dotnet run --project Uji/Data/UjiData.vbproj -- --tanpa-db
```

Untuk menguji pembuatan sandi awal acak pada database LocalDB sementara di Windows, jalankan `dotnet run --project Uji/Data/UjiData.vbproj -- --vps`.

## Dokumen kelompok

**Laporan-Kelompok-10.pdf** memuat tujuan, rancangan halaman, relasi, implementasi, dan cakupan pengujian. Sebelum pengumpulan, sertakan screenshot dari Windows, hasil uji LocalDB aktual, dan kontribusi nyata masing-masing anggota. Pembagian kerja di laporan merupakan usulan untuk diverifikasi kelompok.
