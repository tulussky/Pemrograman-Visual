# Ruang Kost di beberapa laptop

Penghuni, petugas dan pemilik dapat menggunakan jaringan berbeda. Semua aplikasi Windows terhubung ke satu layanan melalui WebSocket terenkripsi (WSS). Server memeriksa peran lalu mengakses database. Setiap laptop boleh dimatikan setelah dipakai. Hosting dan database harus tersedia saat pengguna ingin terhubung.

**Contoh untuk Kelompok 10** — Daffa mendaftar dari tempat kos, Yunus memilihkan A-02 dari kampus, dan Tulus melihat penerimaan dari rumah. Ketika laptop Yunus dimatikan, Tulus dan Daffa masih bisa melihat data. [Unduh simulasi offline untuk Mac atau Windows](../Pratinjau-Mac/Contoh-3-Laptop.html?raw=true) dan buka di browser.

**Windows VPS dengan IP publik** — Pilih [paket dan panduan RK3](WINDOWS-VPS.md) jika memakai Windows VPS dengan LocalDB. Aplikasi server RK3 sudah menyertakan runtime dan dapat dipakai tanpa domain. Petunjuk di bawah untuk koneksi RK2 berdomain.

## Pilih tempat menjalankan server

| Pilihan | Database | Yang perlu disiapkan |
|---|---|---|
| Server Windows kampus atau mesin virtual Windows | SQL Server Express LocalDB | Akun Windows biasa dengan profil aktif, .NET 10 ASP.NET Core Runtime, domain dan HTTPS |
| Azure App Service dan Azure SQL Database | Azure SQL | Akun Azure, satu web app .NET 10 dan satu database kosong |
| Demo satu Wi-Fi tanpa hosting | LocalDB pada satu laptop | Buka **Koneksi antar laptop → Mulai sebagai pusat**. Laptop itu harus tetap menyala |

Soal UAS menyebut LocalDB. Pilihan Windows dengan LocalDB mempertahankan syarat tersebut. Azure SQL adalah opsi tambahan yang memakai mesin database berbeda. Pastikan dosen menerima opsi tersebut jika dipakai untuk penilaian. Periksa biaya, kuota dan waktu tidur layanan di portal penyedia sebelum membuat sumber daya. Paket ini tidak menyediakan akun hosting, domain, atau kredit cloud.

## Contoh aktivasi di Azure

1. Di [portal Azure](https://portal.azure.com/), siapkan **SQL database** khusus yang masih kosong. Tentukan akses jaringan database untuk web app, misalnya lewat jaringan privat atau alamat keluar web app yang diizinkan. Pilih koneksi ADO.NET terenkripsi dengan sertifikat valid. Gunakan akun khusus untuk database tersebut. Pada penggunaan pertama, aplikasi perlu membuat tabel, indeks, view, prosedur dan properti database.
2. Siapkan **App Service → Web App** dengan ASP.NET Core **.NET 10**. Gunakan satu instans untuk demo. Aktifkan HTTPS Only dan dukungan WebSockets. Catat domain yang diberikan penyedia. Pastikan paket mendukung jumlah koneksi serentak kelompok dan proses tetap aktif selama demo.
3. Buka [Siapkan-Kode.html](Siapkan-Kode.html?raw=true) secara lokal di browser. Masukkan domain tanpa protokol atau garis miring. Klik **Buat dua kode**. Simpan kedua kunci dan kedua kode lengkap secara privat. Kode tidak disimpan oleh halaman.
4. Di pengaturan variabel lingkungan web app, masukkan nilai berikut lalu simpan. Rahasia database hanya disimpan di server. Jangan memasukkannya ke aplikasi Windows, GitHub, atau percakapan.

| Variabel | Nilai |
|---|---|
| `RK_SQL` | Connection string ADO.NET database khusus, termasuk nama database, autentikasi, `Encrypt=True` dan `TrustServerCertificate=False` |
| `RK_PENGELOLA` | Kunci pengelola 48 karakter dari halaman pembuat kode |
| `RK_PENGHUNI` | Kunci penghuni 48 karakter yang berbeda |
| `RK_PROXY_HTTPS` | `1` jika layanan hanya dapat diakses melalui proksi tepercaya yang mewajibkan HTTPS dan menetapkan `X-Forwarded-Proto: https`. Untuk Kestrel dengan HTTPS langsung, kosongkan |

5. Gunakan [ZIP Deploy](https://learn.microsoft.com/azure/app-service/deploy-zip) untuk mengunggah **RuangKost-Server.zip** yang berisi hasil publish. File `RuangKostServer.dll` berada di akar ZIP. Pada App Service Linux, bila perlu gunakan perintah startup `dotnet RuangKostServer.dll`. Pastikan proksi mendukung WebSocket di `/ruangkost` pada port 443.
6. Buka alamat HTTPS web app. Bila berhasil, halaman menampilkan **Server Ruang Kost aktif.** Aplikasi membuat skema dan contoh akun sekali di database target. Akun yang pernah dibuat pada database lokal masing-masing laptop tidak otomatis dipindahkan.
7. Bagikan kode RK2 pengelola secara privat kepada pemilik dan petugas. Berikan kode penghuni kepada penghuni. Kode memuat alamat server dan kunci khusus peran. Gunakan data latihan karena akun demo dan sandinya tercantum dalam README. Untuk mengganti kode yang bocor, ganti kunci terkait di server, mulai ulang, dan bagikan kode baru kepada pihak yang berhak.

## Jika tersedia server Windows dengan LocalDB

Jalankan hasil publish pada akun Windows biasa yang memiliki LocalDB. Gunakan `RK_SQL=LocalDB` serta kedua kunci di atas. Siapkan domain yang memiliki sertifikat tepercaya. Untuk konfigurasi proksi HTTPS, jalankan proses di belakang proksi pada loopback, aktifkan WebSocket, dan teruskan header protokol dari proksi tepercaya. Contoh perintah setelah variabel diatur pada server Windows dengan PowerShell adalah sebagai berikut.

```powershell
$env:ASPNETCORE_URLS = "http://127.0.0.1:5010"
$env:RK_PROXY_HTTPS = "1"
dotnet RuangKostServer.dll
```

Pastikan proksi mewajibkan HTTPS dari luar dan hanya meneruskan ke port lokal tersebut. Atur proses agar tetap berjalan di bawah akun yang sama saat administrator log out. Jangan membuka port SQL ke internet. Nama LocalDB yang dipakai adalah **RuangKostK10**. Untuk data lama, gunakan profil Windows yang memang memiliki database tersebut atau pindahkan lewat backup dan restore SQL dengan bantuan administrator.

## Di laptop pengguna

1. Ekstrak **RuangKost-Windows-x64.zip** dan jalankan **RuangKost.exe**. Laptop pengguna cukup menjalankan aplikasi, tanpa instalasi LocalDB jika selalu memakai server.
2. Sebelum masuk atau mendaftar, tekan **Koneksi antar laptop**. Tempel kode lengkap RK2, tekan **Gabung**, dan pastikan domain sesuai dengan yang diberikan pengelola. Gunakan kode dari sumber tepercaya.
3. Gunakan akun aplikasi. Kode penghuni dapat dipakai untuk mendaftar. Kode pengelola hanya dapat dipakai dengan akun petugas atau pemilik. Kode hanya diingat selama aplikasi terbuka. Saat membuka aplikasi kembali, gabung lagi sebelum login.
4. **Ringkasan** dan **Kost saya** memeriksa perubahan setiap lima detik. Untuk halaman lain tekan **F5** atau **Muat ulang**. Bila koneksi putus, masuk lagi, lalu cek riwayat sebelum mengulang pembayaran. Gunakan **Koneksi antar laptop → Putuskan sambungan** untuk mengganti server atau kembali ke mode lokal.

## Membangun sendiri

Dari folder solution, dengan SDK .NET 10, jalankan perintah ini lalu kompres isi folder hasil publish untuk deploy.

```powershell
dotnet publish Server/Server.vbproj -c Release -p:UseAppHost=false -o ../hasil-server
```

Paket server memerlukan ASP.NET Core Runtime .NET 10. Aplikasi Windows sudah menyertakan runtime sendiri. Server menerima sampai 20 sesi serentak per proses. Koneksi yang tidak aktif selama 30 menit akan ditutup. Batas dari penyedia hosting juga berlaku.
