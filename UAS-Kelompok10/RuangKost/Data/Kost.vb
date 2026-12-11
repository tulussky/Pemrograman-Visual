Imports System.Data
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions

Friend Class Kost
    Private ReadOnly db As Database
    Public ReadOnly Property Nama As String
    Public ReadOnly Property Peran As String
    Private ReadOnly userId As Integer
    Private ReadOnly penghuniId As Integer

    Friend Sub New(database As Database, id As Integer, namaAkun As String, peranAkun As String, idPenghuni As Integer)
        db = database
        userId = id
        Nama = namaAkun
        Peran = peranAkun
        penghuniId = idPenghuni
        If Peran = "Penghuni" AndAlso penghuniId <= 0 Then Throw New UnauthorizedAccessException()
    End Sub

    Private Sub Staf()
        If Peran = "Penghuni" Then Throw New UnauthorizedAccessException("Halaman ini khusus pengelola.")
    End Sub

    Private Sub Petugas()
        If Peran <> "Petugas" Then Throw New UnauthorizedAccessException("Hanya petugas yang dapat mengubah data.")
    End Sub

    Public Function Kamar() As DataTable
        Staf()
        Return db.Read("SELECT * FROM dbo.vKamar ORDER BY Lantai,NomorKamar")
    End Function

    Public Function Penghuni() As DataTable
        Staf()
        Return db.Read("SELECT p.*,u.Username,k.NomorKamar,k.SewaID FROM dbo.Penghuni p
                        LEFT JOIN dbo.Pengguna u ON u.PenghuniID=p.PenghuniID
                        LEFT JOIN dbo.vKamar k ON k.PenghuniID=p.PenghuniID ORDER BY p.NamaLengkap")
    End Function

    Public Function Riwayat() As DataTable
        Return db.Read("SELECT p.NamaLengkap,k.NomorKamar,pk.TanggalMasuk,pk.TanggalKeluar FROM dbo.PenempatanKamar pk
                        JOIN dbo.Kamar k ON k.KamarID=pk.KamarID JOIN dbo.Sewa s ON s.SewaID=pk.SewaID
                        JOIN dbo.Penghuni p ON p.PenghuniID=s.PenghuniID WHERE (@p0=0 OR s.PenghuniID=@p0)
                        ORDER BY pk.TanggalMasuk DESC,pk.PenempatanID DESC", penghuniId)
    End Function

    Public Function Tagihan() As DataTable
        Return db.Read("SELECT TagihanID,PenghuniID,NamaLengkap,Periode,JatuhTempo,NominalTagihan,Dibayar,Sisa,
              CASE WHEN Sisa=0 THEN 'Lunas' WHEN JatuhTempo<CONVERT(date,GETDATE()) THEN 'Menunggak'
                   WHEN Dibayar>0 THEN 'Sebagian' ELSE 'Belum dibayar' END AS Status
              FROM dbo.vTagihan WHERE (@p0=0 OR PenghuniID=@p0) ORDER BY Periode DESC,NamaLengkap", penghuniId)
    End Function

    Public Function Pembayaran(bulan As Date, Optional semuaPeriode As Boolean = False) As DataTable
        Dim awal As New Date(bulan.Year, bulan.Month, 1)
        Return db.Read("SELECT b.PembayaranID,t.NamaLengkap,t.Periode,b.TanggalBayar,b.JumlahBayar,b.MetodeBayar,u.NamaLengkap AS Petugas
                        FROM dbo.Pembayaran b JOIN dbo.vTagihan t ON t.TagihanID=b.TagihanID JOIN dbo.Pengguna u ON u.PenggunaID=b.DicatatOlehID
                        WHERE (@p0=0 OR t.PenghuniID=@p0) AND (@p1=1 OR (b.TanggalBayar>=@p2 AND b.TanggalBayar<@p3))
                        ORDER BY b.TanggalBayar DESC,b.PembayaranID DESC", penghuniId, semuaPeriode, awal, awal.AddMonths(1))
    End Function

    Public Sub SimpanKamar(id As Integer, nomor As String, lantai As Integer, tipe As String, tarif As Decimal, perawatan As Boolean)
        Petugas()
        If nomor.Trim()="" OrElse tipe.Trim()="" OrElse tarif<=0 Then Throw New ArgumentException("Lengkapi nomor, tipe, dan tarif kamar.")
        db.Write(Sub(u)
                     If id=0 Then
                         u.Exec("INSERT dbo.Kamar(NomorKamar,Lantai,TipeKamar,TarifStandar,DalamPerawatan) VALUES(@p0,@p1,@p2,@p3,@p4)", nomor.Trim(), lantai, tipe.Trim(), tarif, perawatan)
                     Else
                         If perawatan AndAlso CInt(u.Scalar("SELECT COUNT(*) FROM dbo.vKamar WHERE KamarID=@p0 AND SewaID IS NOT NULL", id))>0 Then Throw New InvalidOperationException("Pindahkan penghuni sebelum memulai perawatan.")
                         CekBaris(u.Exec("UPDATE dbo.Kamar SET NomorKamar=@p0,Lantai=@p1,TipeKamar=@p2,TarifStandar=@p3,DalamPerawatan=@p4 WHERE KamarID=@p5", nomor.Trim(), lantai, tipe.Trim(), tarif, perawatan, id))
                     End If
                 End Sub)
    End Sub

    Public Sub HapusKamar(id As Integer)
        Petugas()
        db.Write(Sub(u) CekBaris(u.Exec("DELETE dbo.Kamar WHERE KamarID=@p0", id)))
    End Sub

    Public Sub SimpanPenghuni(id As Integer, namaBaru As String, hp As String, darurat As String, username As String, sandi As String)
        Petugas()
        If namaBaru.Trim()="" OrElse darurat.Trim()="" OrElse Not Regex.IsMatch(hp.Trim(),"^\+?[0-9]{8,15}$") Then Throw New ArgumentException("Lengkapi nama, kontak darurat, dan nomor HP 8–15 digit.")
        If Not Regex.IsMatch(username.Trim(),"^[A-Za-z0-9._-]{3,40}$") Then Throw New ArgumentException("Username harus berisi 3–40 huruf, angka, titik, garis bawah, atau tanda hubung.")
        If (id=0 OrElse sandi<>"") AndAlso sandi.Length<8 Then Throw New ArgumentException("Gunakan kata sandi minimal 8 karakter.")
        db.Write(Sub(u)
                     Dim resident = id
                     If resident=0 Then
                         resident=CInt(u.Scalar("INSERT dbo.Penghuni(NamaLengkap,NoHP,KontakDarurat) OUTPUT inserted.PenghuniID VALUES(@p0,@p1,@p2)", namaBaru.Trim(), hp.Trim(), darurat.Trim()))
                         Dim salt=RandomNumberGenerator.GetBytes(16)
                         u.Exec("INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES(@p0,@p1,'Penghuni',@p2,@p3,@p4)", username.Trim(), namaBaru.Trim(), resident, salt, Database.Hash(sandi,salt))
                     Else
                         CekBaris(u.Exec("UPDATE dbo.Penghuni SET NamaLengkap=@p0,NoHP=@p1,KontakDarurat=@p2 WHERE PenghuniID=@p3", namaBaru.Trim(), hp.Trim(), darurat.Trim(), resident))
                         u.Exec("UPDATE dbo.Pengguna SET Username=@p0,NamaLengkap=@p1 WHERE PenghuniID=@p2", username.Trim(), namaBaru.Trim(), resident)
                         If sandi<>"" Then
                             Dim salt=RandomNumberGenerator.GetBytes(16)
                             u.Exec("UPDATE dbo.Pengguna SET Salt=@p0,PasswordHash=@p1 WHERE PenghuniID=@p2",salt,Database.Hash(sandi,salt),resident)
                         End If
                     End If
                 End Sub)
    End Sub

    Public Sub HapusPenghuni(id As Integer)
        Petugas()
        db.Write(Sub(u)
                     u.Exec("DELETE dbo.Pengguna WHERE PenghuniID=@p0",id)
                     CekBaris(u.Exec("DELETE dbo.Penghuni WHERE PenghuniID=@p0",id))
                 End Sub)
    End Sub

    Private Shared Sub CekBaris(jumlah As Integer)
        If jumlah<>1 Then Throw New InvalidOperationException("Data sudah berubah. Muat ulang halaman.")
    End Sub

    Private Shared Sub Terbitkan(u As DbUnit)
        u.Exec("DECLARE @hari date=GETDATE(); EXEC dbo.TerbitkanTagihan @hari")
    End Sub

    Public Sub BuatTagihan()
        Petugas()
        db.Write(AddressOf Terbitkan)
    End Sub

    ' idSewa=0 berarti masuk pertama. kamarTujuan=0 berarti keluar.
    Public Sub UbahPenempatan(resident As Integer, idSewa As Integer, kamarTujuan As Integer)
        Petugas()
        db.Write(Sub(u)
                     Dim lease = idSewa
                     Dim tarif As Decimal
                     If kamarTujuan<>0 Then
                         Dim nilai=u.Scalar("SELECT TarifStandar FROM dbo.vKamar WHERE KamarID=@p0 AND Status='Kosong'",kamarTujuan)
                         If nilai Is Nothing Then Throw New InvalidOperationException("Kamar tujuan sudah terisi atau sedang dirawat.")
                         tarif=CDec(nilai)
                     End If
                     If lease=0 Then
                         If kamarTujuan=0 Then Throw New ArgumentException("Pilih kamar tujuan.")
                         lease=CInt(u.Scalar("INSERT dbo.Sewa(PenghuniID,TanggalMulai,TarifBulananDisepakati) OUTPUT inserted.SewaID VALUES(@p0,GETDATE(),@p1)",resident,tarif))
                     Else
                         ' Terbitkan periode lama sebelum tarif atau status sewa berubah.
                         Terbitkan(u)
                         CekBaris(u.Exec("UPDATE pk SET TanggalKeluar=GETDATE() FROM dbo.PenempatanKamar pk JOIN dbo.Sewa s ON s.SewaID=pk.SewaID
                             WHERE pk.SewaID=@p0 AND s.PenghuniID=@p1 AND pk.TanggalKeluar IS NULL",lease,resident))
                     End If
                     If kamarTujuan=0 Then
                         CekBaris(u.Exec("UPDATE dbo.Sewa SET TanggalSelesai=GETDATE() WHERE SewaID=@p0 AND TanggalSelesai IS NULL",lease))
                     Else
                         u.Exec("INSERT dbo.PenempatanKamar(SewaID,KamarID,TanggalMasuk) VALUES(@p0,@p1,GETDATE())",lease,kamarTujuan)
                         u.Exec("UPDATE dbo.Sewa SET TarifBulananDisepakati=@p0 WHERE SewaID=@p1",tarif,lease)
                         Terbitkan(u)
                     End If
                 End Sub)
    End Sub

    Public Sub Bayar(idTagihan As Integer, jumlah As Decimal, metode As String)
        Petugas()
        If jumlah<=0 OrElse jumlah<>Decimal.Truncate(jumlah) Then Throw New ArgumentException("Masukkan nominal rupiah bulat yang lebih besar dari nol.")
        If Not {"Tunai","Transfer","QRIS"}.Contains(metode) Then Throw New ArgumentException("Pilih metode pembayaran.")
        db.Write(Sub(u)
                     Dim sisa=u.Scalar("SELECT Sisa FROM dbo.vTagihan WHERE TagihanID=@p0", idTagihan)
                     If sisa Is Nothing OrElse jumlah>CDec(sisa) Then Throw New InvalidOperationException("Pembayaran melebihi sisa tagihan atau tagihan sudah lunas.")
                     u.Exec("INSERT dbo.Pembayaran(TagihanID,TanggalBayar,JumlahBayar,MetodeBayar,DicatatOlehID) VALUES(@p0,GETDATE(),@p1,@p2,@p3)", idTagihan,jumlah,metode,userId)
                 End Sub)
    End Sub
End Class
