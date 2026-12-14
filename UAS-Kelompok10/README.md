# Ruang Kost

Proyek UAS Pemrograman Visual Kelompok 10 oleh Tulus, Yunus, Daffa, dan Brando. Aplikasi desktop VB.NET Windows Forms memakai SQL Server LocalDB. Satu instalasi pada satu akun Windows melayani tiga peran aplikasi.

## Menjalankan di Windows x64

1. [Unduh Ruang Kost untuk Windows x64](Aplikasi-Windows/RuangKost-Windows-x64.zip?raw=true). Ekstrak seluruh ZIP ke folder baru. Paket sudah menyertakan .NET 10. Pilih cara membuka aplikasi sesuai kebutuhan.
   - Buka **Demo-5-Penghuni.cmd** untuk mencoba lima penghuni Kelompok 10. Judul halaman masuk memuat tulisan **Demo**. Data disimpan terpisah di **RuangKostK10Demo5**.
   - Buka **RuangKost.exe** untuk melanjutkan penggunaan **RuangKostK10**. Jika database ini sudah ada, data dan akun sebelumnya tetap digunakan. Jika belum ada, aplikasi membuat lima penghuni yang sama.
2. Jika SQL Server Express LocalDB belum terpasang, ikuti petunjuk saat login untuk mengunduh dan menjalankan **SqlLocalDB.msi**, lalu buka kembali aplikasi.
3. Gunakan salah satu akun demo atau pilih **Daftar akun penghuni**. Saat pertama kali masuk atau mendaftar, aplikasi menyiapkan database yang dipilih pada instance **(localdb)\MSSQLLocalDB**. Data contoh dibuat sekali. Buka kembali dengan cara yang sama untuk melihat perubahan yang sudah disimpan.
4. Jika instance LocalDB belum tersedia, jalankan `sqllocaldb info` lewat terminal Windows. Jika daftar belum memuat `MSSQLLocalDB`, jalankan `sqllocaldb create MSSQLLocalDB`. Mulai dengan `sqllocaldb start MSSQLLocalDB`, lalu buka aplikasi kembali. Gunakan akun Windows yang sama untuk semua sesi demo.

| Peran | Username | Kata sandi demo | Tampilan |
|---|---|---|---|
| Pemilik | pemilik01 | KostDemo10! | Denah, tingkat hunian, tagihan dan laporan penerimaan |
| Petugas | petugas01 | KostDemo10! | Data kamar, penghuni, penempatan, tagihan dan pembayaran |
| Penghuni | tulus | KostDemo10! | Tulus, A-01, belum membayar Rp850.000 |
| Penghuni | yunus | KostDemo10! | Yunus, A-02, lunas Rp850.000 |
| Penghuni | daffa | KostDemo10! | Daffa, B-02, belum membayar Rp1.100.000 |
| Penghuni | brando | KostDemo10! | Brando, B-03, belum membayar Rp900.000 |
| Penghuni | alya | KostDemo10! | Alya Putri, A-03, sudah membayar Rp600.000 dari Rp900.000 |

Ketujuh akun di atas khusus demonstrasi. Nomor HP serta kontak darurat adalah data fiktif. Gunakan komputer, akun Windows, dan cara membuka aplikasi yang sama untuk pendaftaran, penempatan kamar, dan pembayaran. Data demo dan data biasa tersimpan terpisah di komputer tersebut.

### Tanggal masuk, pindah, dan keluar

Masuk sebagai **petugas01** untuk mengatur tanggal sewa. Pemilik bisa melihat jadwal dan status. Penghuni bisa melihat riwayatnya sendiri.

- Untuk memulai sewa atau pindah, buka **Data penghuni**, klik nama penghuni, lalu pilih **Masuk / pindah kamar**. Pilih kamar tujuan dan tanggal, lalu tekan **Simpan**.
- Untuk menjadwalkan akhir sewa, buka **Riwayat kamar**, pilih penempatan yang masih aktif, lalu **Ubah tanggal**. Centang **Rencana keluar**, pilih tanggal dan simpan. Boleh memilih bulan atau tahun mendatang. Ubah tanggal dengan cara yang sama atau hilangkan centang untuk membatalkan jadwal.
- **Ringkasan** menampilkan jadwal terdekat atau jumlah sewa yang perlu dikonfirmasi. Tanggal rencana juga terlihat di **Riwayat kamar**, **Data penghuni**, dan detail kamar. Mulai hari yang dijadwalkan, status di riwayat menjadi **Perlu konfirmasi**. Tekan **F5** untuk memuat ulang. Kamar tetap terisi dan sewa tetap aktif sampai petugas mengonfirmasi.
- Saat penghuni benar-benar keluar, pilih baris aktif di **Riwayat kamar → Konfirmasi keluar** atau gunakan **Data penghuni → Akhiri sewa**. Pilih tanggal keluar aktual lalu konfirmasi. Setelah disimpan, kamar kembali kosong.
- Untuk memperbaiki tanggal tersimpan, buka **Riwayat kamar**, pilih catatan, lalu tekan **Ubah tanggal**. Koreksi tanggal pindah memperbarui tanggal keluar di kamar asal dan tanggal masuk di kamar tujuan.

Tanggal aktual untuk masuk, pindah, dan keluar dibatasi sampai hari ini. Petugas dapat memilih tanggal sebelumnya selama tidak bertabrakan dengan penempatan lain atau mendahului bulan tagihan yang sudah terbit untuk sewa tersebut. Tanggal pindah atau keluar boleh sama dengan tanggal masuk. Koreksi tanggal aktual dibatasi pada bulan dan tahun masing-masing tanggal awal agar periode tagihan tidak berubah. Tanggal mulai sewa tidak boleh melewati pembayaran pertama. Jika tanggal mulai sewa berubah, jatuh tempo pertama ikut disesuaikan. Rencana keluar mengikuti sewa saat penghuni pindah kamar dan tidak mengubah tagihan.

### Tipe dan tarif kamar

Masuk sebagai **petugas01**, buka **Denah kamar**, lalu pilih **Tambah kamar**. Isi nomor dan lantai. Saat tipe dipilih, aplikasi mengisi tarif bulanan yang bisa disesuaikan sebelum disimpan.

| Tipe | Tarif awal per bulan |
|---|---:|
| Standar | Rp850.000 |
| Superior | Rp900.000 |
| Deluxe | Rp1.100.000 |

Saat **Ubah kamar** dibuka, tarif tersimpan tetap berlaku. Memilih tipe lain mengisi ulang tarif. Tarif sewa yang sudah disepakati dan tagihan yang terbit tetap sama. Tipe lama di luar daftar tetap tersedia pada kamar asalnya. Pindahkan penghuni sebelum mengaktifkan perawatan.

Di **Denah kamar**, coba cari nama tipe dan pilih status **Kosong**. Klik kartu untuk melihat foto ilustrasi, lantai dan tarif kamar. Ketiga foto tersimpan di aplikasi dan tersedia tanpa internet. Kamar dengan tipe lama di luar daftar memakai ilustrasi bangunan. [Sumber foto](RuangKost/Dokumen/LISENSI.txt)

### Daftar akun penghuni

1. Pilih **Daftar akun penghuni** di bawah tombol **Masuk**. Isi nama lengkap, nomor HP, kontak darurat, username, dan kata sandi dua kali. Gunakan nomor HP 8 sampai 15 digit, username 3 sampai 40 karakter tanpa spasi, dan kata sandi minimal 8 karakter.
2. Tekan **Daftar**. Aplikasi membuat profil dan akun **Penghuni** secara bersamaan. Username sudah terisi saat kembali ke halaman masuk. Masukkan kata sandi lalu pilih **Masuk**.
3. Periksa halaman **Kost saya**. Penghuni baru belum memiliki kamar atau tagihan. Keluar dari akun penghuni, lalu masuk sebagai **petugas01** untuk melanjutkan demo.
4. Di **Data penghuni**, pilih nama pendaftar lalu **Masuk / pindah kamar**. Pilih kamar kosong dan konfirmasi penempatan. Tagihan bulan pertama akan muncul di akun penghuni.

Jika petugas sudah membuat akun lewat **Tambah penghuni**, gunakan akun itu. Username dan nomor HP yang terdaftar tidak bisa dipakai ulang. Pendaftaran mandiri hanya tersedia untuk penghuni. Hak akses berlaku di dalam aplikasi.

### Ekspor dan cetak pembayaran

Buka **Laporan bulanan** sebagai pemilik atau petugas, pilih bulan dan tahun, lalu tekan **Tampilkan**. Penghuni bisa membuka **Pembayaran saya** untuk transaksi sendiri dari seluruh periode.

- Gunakan pencarian untuk menyaring transaksi. **Ekspor CSV** dan **Cetak laporan** mengikuti urutan dan hasil yang terlihat. Kartu ringkasan tetap menampilkan total seluruh periode.
- Untuk bukti satu pembayaran, pilih baris transaksi lalu tekan **Cetak kuitansi**. Setiap cicilan memiliki nomor kuitansi tersendiri. Kuitansi mencantumkan kamar periode sewa, terbilang, nominal transaksi, pembayaran sebelumnya, sisa tagihan saat pembayaran dan ruang tanda tangan petugas. Cetak ulang setelah pelunasan tetap menunjukkan saldo pada transaksi yang dipilih.
- Laporan penerimaan dan riwayat pembayaran memakai kop Ruang Kost, subtotal per halaman untuk laporan panjang, serta rekap seluruh hasil berdasarkan metode pembayaran di halaman terakhir.
- Pada pratinjau, pilih **Simpan PDF** atau **Cetak…**. Penyimpanan PDF dapat digunakan tanpa printer. Aplikasi memakai PDFsharp dan font Noto Sans. [Lihat lisensi](RuangKost/Dokumen/LISENSI.txt).

### Tampilan dan pintasan

Ekstrak pembaruan ke folder baru. Gunakan akun Windows yang sama agar data LocalDB sebelumnya tetap tersedia. Kartu ringkasan menyesuaikan jumlah kolom saat jendela diubah ukurannya. Jika tabel lebih lebar dari jendela, gulir mendatar di bagian bawah tabel untuk melihat kolom berikutnya.

- **Ctrl+F** memilih kolom pencarian pada halaman yang menyediakannya.
- **Esc** mengosongkan pencarian ketika kursor berada di kolom tersebut.
- **F5** memuat ulang halaman aktif.
- Pada **Laporan bulanan**, pilih bulan dan tahun, lalu tekan **Tampilkan**.

## Alur demonstrasi

1. Buka **Demo-5-Penghuni.cmd** dan masuk sebagai **alya**. Buka **Kost saya** lalu **Tagihan saya**. Pada data awal, sisa bulan berjalan Rp300.000. Keluar dan masuk sebagai **tulus** untuk menunjukkan perbedaan data.
2. Masuk sebagai **petugas01**. Di **Tagihan**, pilih Alya, tekan **Catat pembayaran**, pilih Transfer dan bayar sisa Rp300.000. Tagihan menjadi Lunas.
3. Di **Data penghuni**, pilih Alya, tekan **Masuk / pindah kamar**, dan pilih B-01. Lihat perubahan pada **Denah kamar** dan **Riwayat kamar**. Tagihan yang sudah diterbitkan tetap Rp900.000.
4. Masuk sebagai **pemilik01**, buka **Laporan bulanan**. Pada data awal ditambah transaksi langkah 2, penerimaan bulan demo menjadi Rp1.750.000. Daftar menampilkan tiga pembayaran beserta nama petugasnya.
5. Tutup aplikasi, buka kembali dan periksa status tagihan serta penempatan. Untuk demo CRUD, gunakan kamar baru yang belum memiliki riwayat. Hapus melalui **Denah kamar → klik kamar → Hapus**. Untuk penghuni, tombol Hapus tersedia di **Data penghuni**.

## Aturan data

- Satu penghuni memiliki maksimal satu sewa aktif. Satu kamar dapat ditempati satu sewa aktif. Kamar dalam perawatan hanya dapat ditempati setelah status perawatannya berakhir.
- Masuk, pindah, dan keluar mengikuti tanggal yang dipilih petugas. Bulan masuk dikenakan tarif penuh. Pada perpindahan, tarif tujuan berlaku untuk tagihan mulai bulan berikutnya. Riwayat dan nominal yang sudah diterbitkan dipertahankan.
- Tagihan pertama dibuat saat masuk. Tombol **Terbitkan tagihan** mengisi periode yang terlewat sampai bulan berjalan untuk seluruh sewa aktif. Sistem juga mengisi periode yang terlewat sebelum pindah/keluar. Jatuh tempo adalah tanggal 10, atau sembilan hari setelah tanggal masuk untuk bulan pertama.
- Setiap pembayaran menaut ke satu tagihan. Pembayaran melebihi sisa ditolak. Laporan pemasukan dikelompokkan menurut tanggal pembayaran. Angka sisa tagihan di laporan adalah saldo terkini dari tagihan yang diterbitkan pada periode terpilih.
- Skema dan data contoh tersedia di **RuangKost/Database**. Aplikasi menyimpan hash PBKDF2-SHA256 dengan salt acak per akun dan 210.000 iterasi. SQL berparameter dan transaksi database digunakan pada operasi penulisan.

## Pengujian dan screenshot

Untuk mengembangkan aplikasi, gunakan **Visual Studio 2026**, workload **.NET desktop development**, dan .NET SDK 10. Buka **RuangKost.slnx** lalu tekan **F5**.

Untuk memeriksa pilihan tipe, tarif khusus, foto, status perawatan, serta kalender masuk dan keluar di Windows tanpa membuka database, jalankan `dotnet run --project Uji/Tampilan/UjiTampilan.vbproj -- --kalender`. Gunakan `--kamar` untuk pengujian kamar saja.

Jalankan dari folder yang berisi **RuangKost.slnx**, dengan .NET SDK 10. Kedua utilitas Windows membuat database uji sementara dengan nama unik dan menghapus database uji tersebut setelah selesai.

```powershell
dotnet run --project Uji/Data/UjiData.vbproj
dotnet run --project Uji/Tampilan/UjiTampilan.vbproj
```

Perintah pertama menguji pendaftaran, login, CSV, PDF, isolasi data, cicilan, perhitungan pemasukan, pindah/keluar, perlindungan riwayat, dan CRUD melalui LocalDB. Perintah kedua memeriksa ukuran tombol, kartu dan kolom tabel saat lebar jendela berubah pada ketiga peran, lalu menyimpan enam PNG di **Screenshot/<waktu>**. Jika dijalankan dari folder solution, utilitas juga membuat **Laporan-dengan-screenshot.html** di folder hasil. Buka dokumen itu di browser dan pilih Cetak → Simpan sebagai PDF untuk menyertakan gambar asli. Jalankan pada desktop Windows yang terbuka dan biarkan jendela aplikasi terlihat selama pengambilan gambar. Gunakan perintah berikut untuk memeriksa skrip, hash, validasi pendaftaran, dokumen, dan pembatasan peran pada mesin tanpa LocalDB.

```powershell
dotnet run --project Uji/Data/UjiData.vbproj -- --tanpa-db
```

## Dokumen kelompok

[Laporan PDF](Laporan-Kelompok-10.pdf) dan [versi Word](Laporan-Kelompok-10.docx) memuat identitas, pembagian tugas, rancangan sistem, implementasi, dan hasil pengujian. Bagian 4 merangkum 63 pemeriksaan tanpa koneksi database dan 16 pemeriksaan formulir yang lulus. Penyimpanan data antarsesi masih perlu diuji di Windows dengan LocalDB.
