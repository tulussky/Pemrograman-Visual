# Ruang Kost di Windows VPS

Di bagian A soal UAS, baris **Database** menyebut **SQL Server LocalDB**. Windows VPS adalah pilihan untuk berbagi data lewat internet. Kalian bisa memakai satu laptop lokal untuk demonstrasi tanpa menyewa server.

## Dua file yang berbeda

| Lokasi | Unduh dan ekstrak | Jalankan |
|---|---|---|
| Windows VPS | [Paket Windows VPS](../Aplikasi-Windows/RuangKost-Windows-VPS.zip?raw=true) | RuangKostServer.exe |
| Laptop tiap anggota | [Aplikasi Windows x64](../Aplikasi-Windows/RuangKost-Windows-x64.zip?raw=true) | RuangKost.exe |

Kedua paket menyertakan runtime .NET. Untuk koneksi VPS, hanya server yang memerlukan SQL Server Express LocalDB. Paket tidak menyertakan sewa server atau alamat internet aktif.

## 1. Siapkan server

- Gunakan Windows Server x64 yang didukung SQL Server Express LocalDB dan .NET 10, misalnya Windows Server 2022 dengan tampilan Desktop Experience. Sediakan satu alamat IPv4 publik yang stabil. Paket ini bisa bekerja tanpa domain. Jika penyedia memakai NAT, TCP 443 harus diarahkan ke TCP 443 pada VPS.
- Masuk melalui Remote Desktop. Gunakan akun Windows biasa yang memiliki profil pengguna sendiri untuk menjalankan aplikasi. Gunakan akun yang sama setiap kali menjalankan server. Jangan gunakan akun SYSTEM.
- Pasang [SQL Server Express LocalDB dari Microsoft](https://download.microsoft.com/download/3/8/d/38de7036-2433-4207-8eae-06e247e17b25/SqlLocalDB.msi) pada VPS. Jika perlu, gunakan pemasang SQL Server 2022 Express lalu pilih Download Media dan LocalDB. Selengkapnya ada di [dokumentasi Microsoft](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb).
- Simpan hasil ekstraksi paket server di folder tetap. Izinkan koneksi masuk ke RuangKostServer.exe melalui TCP 443 pada firewall VPS dan panel penyedia. Batasi ke alamat anggota jika memungkinkan. Pastikan port tersebut tidak dipakai aplikasi lain. Tidak perlu membuka port SQL. Batasi juga akses Remote Desktop ke administrator.
- Gunakan data latihan. Gunakan zona waktu yang sesuai untuk pencatatan pembayaran dan tanggal jatuh tempo.

## 2. Jalankan di VPS

1. Buka **RuangKostServer.exe**. Pilih **1** dan masukkan IPv4 publik dari panel penyedia. Gunakan angka IP saja tanpa protokol dan port. Aplikasi membuat database terpisah **RuangKostK10VPS**, sertifikat, dua kode dan sandi awal acak. Tidak ada pemindahan otomatis dari database laptop.
2. Pilih **2** untuk menjalankan server. Biarkan jendela tersebut terbuka. Jika server dijalankan manual dalam sesi Remote Desktop, gunakan **Disconnect** saat meninggalkannya. **Sign out** atau restart dapat menghentikan proses.
3. Buka **RuangKostServer.exe** sekali lagi dengan akun Windows yang sama. Di jendela kedua, pilih **4** untuk memeriksa kedua kode, sambungan terenkripsi, login pemilik dan pembacaan kamar dari LocalDB. Tes ini berlangsung di dalam VPS.
4. Di jendela kedua, pilih **3** lalu pilih **1** untuk penghuni atau **2** untuk pengelola. Salin seluruh kode RK3 sesuai peran melalui pesan pribadi. Jika perlu memakai akun awal, bagikan hanya nama dan sandi milik penerimanya. Jangan membagikan tangkapan layar semua sandi, isi profil, atau kredensial Remote Desktop.
5. Penghuni bisa mendaftar sendiri. Pemilik memakai **pemilik01** dan petugas memakai **petugas01**. Gunakan sandi dari menu 3. Sandi contoh di README berlaku untuk demo lokal. Jika petugas sudah mengganti sandi penghuni, gunakan sandi terbaru.

## 3. Jalankan di setiap laptop Windows

1. Buka **RuangKost.exe → Koneksi antar laptop** sebelum login. Tempel kode RK3 lalu pilih **Gabung**. Cocokkan alamat yang muncul dengan IP VPS milik kelompok. Ambil kode hanya dari pengelola yang dikenal.
2. Masuk dengan akun sesuai peran. Jika pendaftar baru, pakai kode penghuni lalu pilih **Daftar akun penghuni**. Setelah menutup aplikasi, gabung kembali sebelum masuk. Login langsung dari mode lokal membuka data laptop itu sendiri.
3. Untuk uji jarak jauh, daftarkan penghuni dari laptop pertama. Di laptop kedua, petugas menekan **F5** di **Data penghuni**, memilih pendaftar, lalu **Masuk / pindah kamar**. Catat satu pembayaran uji. Periksa **Ringkasan** pemilik dari laptop ketiga. Halaman Ringkasan dan Kost saya memeriksa perubahan setiap lima detik. Jika sambungan terputus, periksa riwayat sebelum mengulangi transaksi.

## Agar aplikasi aktif setelah restart

Sesudah uji manual berhasil, hentikan proses manual dengan Ctrl+C dan keluar dari menu. Pada VPS, buka **Task Scheduler → Create Task**. Pilih akun Windows yang dipakai pada langkah 1, **Run whether user is logged on or not**, dan pemicu **At startup**. Pada **Start a program**, arahkan ke lokasi tetap RuangKostServer.exe. Isi kolom **Add arguments** dengan `--vps`. Jangan memasukkan kode RK3 atau sandi di argumen. Nonaktifkan batas waktu penghentian tugas, lalu simpan sesuai instruksi Windows. Jalankan tugas dan ulangi menu 4. Setelah restart, periksa lagi dari laptop lain. Hanya satu proses server yang bisa memakai port 443.

## Perawatan

- Pengaturan tersimpan di `%LOCALAPPDATA%\RuangKostVPS\profil.dat` dan dilindungi Windows DPAPI untuk profil pengguna yang sama. Cadangkan database melalui SQL Server dan simpan cadangan lingkungan Windows dengan aman. Salinan profil saja tidak memindahkan database atau kunci ke akun baru.
- Kode berisi alamat server, sidik SHA-256 sertifikat dan kunci peran. Sertifikat berlaku satu tahun. Jika IP berubah, sertifikat mendekati kedaluwarsa atau kode bocor, hentikan server dan pilih **5** dengan akun Windows yang sama. Konfirmasi lalu masukkan IP. Mulai lagi dan bagikan kode pengganti. Sandi akun serta data transaksi tetap tersimpan.
- Bila menu 4 berhasil tetapi laptop tidak bisa masuk, cek IP, kode aktif, waktu pada VPS dan laptop, TCP 443 serta jaringan penyedia. Jika LocalDB tidak ditemukan, periksa `sqllocaldb info` dan `sqllocaldb start MSSQLLocalDB` dari akun yang menjalankan server.
- Server menggunakan WebSocket terenkripsi dengan pemeriksaan sidik sertifikat di aplikasi. Uji dengan aplikasi melalui kode RK3. Kode RK2 tetap tersedia bagi pengelola yang menjalankan [versi server berdomain](PANDUAN.md).
