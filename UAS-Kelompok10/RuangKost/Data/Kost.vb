Imports System.Data
Imports System.Security.Cryptography

Friend Partial Class Kost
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
        Return db.Read("SELECT k.*,s.RencanaKeluar FROM dbo.vKamar k LEFT JOIN dbo.Sewa s ON s.SewaID=k.SewaID
                        ORDER BY k.Lantai,k.NomorKamar")
    End Function

    Public Function Penghuni() As DataTable
        Staf()
        Return db.Read("SELECT p.PenghuniID,p.NamaLengkap,k.NomorKamar,pk.TanggalMasuk,s.RencanaKeluar,
                        p.NoHP,p.KontakDarurat,u.Username,s.SewaID,pk.PenempatanID FROM dbo.Penghuni p
                        LEFT JOIN dbo.Pengguna u ON u.PenghuniID=p.PenghuniID
                        LEFT JOIN dbo.Sewa s ON s.PenghuniID=p.PenghuniID AND s.TanggalSelesai IS NULL
                        LEFT JOIN dbo.PenempatanKamar pk ON pk.SewaID=s.SewaID AND pk.TanggalKeluar IS NULL
                        LEFT JOIN dbo.Kamar k ON k.KamarID=pk.KamarID ORDER BY p.NamaLengkap")
    End Function

    Public Function Riwayat() As DataTable
        Return db.Read("SELECT pk.PenempatanID,pk.SewaID,p.PenghuniID,p.NamaLengkap,k.NomorKamar,pk.TanggalMasuk,
                        CASE WHEN pk.TanggalKeluar IS NULL THEN s.RencanaKeluar END AS RencanaKeluar,pk.TanggalKeluar,
                        CASE WHEN pk.TanggalKeluar IS NOT NULL THEN 'Selesai'
                             WHEN s.RencanaKeluar IS NULL THEN 'Aktif'
                             WHEN s.RencanaKeluar<=CONVERT(date,GETDATE()) THEN 'Perlu konfirmasi'
                             ELSE 'Terjadwal' END AS Status
                        FROM dbo.PenempatanKamar pk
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
        Return db.Read("SELECT b.PembayaranID,b.TagihanID,t.NamaLengkap,t.Periode,b.TanggalBayar,b.JumlahBayar,b.MetodeBayar,u.NamaLengkap AS Petugas
                        FROM dbo.Pembayaran b JOIN dbo.vTagihan t ON t.TagihanID=b.TagihanID JOIN dbo.Pengguna u ON u.PenggunaID=b.DicatatOlehID
                        WHERE (@p0=0 OR t.PenghuniID=@p0) AND (@p1=1 OR (b.TanggalBayar>=@p2 AND b.TanggalBayar<@p3))
                        ORDER BY b.TanggalBayar DESC,b.PembayaranID DESC", penghuniId, semuaPeriode, awal, awal.AddMonths(1))
    End Function

    ' Cetak ulang tetap menunjukkan saldo pada saat transaksi, termasuk bila ada cicilan sesudahnya.
    Public Function RincianKuitansi(idPembayaran As Integer) As DataRow
        Dim hasil=db.Read("SELECT b.PembayaranID,b.TagihanID,t.NamaLengkap,t.Periode,b.TanggalBayar,
            b.JumlahBayar,b.MetodeBayar,u.NamaLengkap AS Petugas,t.NominalTagihan,
            ISNULL((SELECT SUM(l.JumlahBayar) FROM dbo.Pembayaran l
                    WHERE l.TagihanID=b.TagihanID AND l.PembayaranID<b.PembayaranID),0) AS DibayarSebelumnya,
            (SELECT TOP(1) k.NomorKamar FROM dbo.PenempatanKamar pk JOIN dbo.Kamar k ON k.KamarID=pk.KamarID
             WHERE pk.SewaID=t.SewaID AND pk.TanggalMasuk<=EOMONTH(t.Periode)
             AND (pk.TanggalKeluar IS NULL OR pk.TanggalKeluar>=t.Periode)
             ORDER BY pk.PenempatanID) AS NomorKamar
            FROM dbo.Pembayaran b JOIN dbo.vTagihan t ON t.TagihanID=b.TagihanID
            JOIN dbo.Pengguna u ON u.PenggunaID=b.DicatatOlehID
            WHERE b.PembayaranID=@p0 AND (@p1=0 OR t.PenghuniID=@p1)",idPembayaran,penghuniId)
        If hasil.Rows.Count=0 Then Throw New InvalidOperationException("Kuitansi ini tidak tersedia. Muat ulang halaman.")
        Return hasil.Rows(0)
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
        If id=0 Then
            db.TambahPenghuni(namaBaru,hp,darurat,username,sandi)
            Return
        End If
        Database.ValidasiPenghuni(namaBaru,hp,darurat,username,sandi,True)
        db.Write(Sub(u)
                     Database.PastikanNomorTersedia(u,hp.Trim(),id)
                     CekBaris(u.Exec("UPDATE dbo.Penghuni SET NamaLengkap=@p0,NoHP=@p1,KontakDarurat=@p2 WHERE PenghuniID=@p3", namaBaru.Trim(), hp.Trim(), darurat.Trim(), id))
                     CekBaris(u.Exec("UPDATE dbo.Pengguna SET Username=@p0,NamaLengkap=@p1 WHERE PenghuniID=@p2", username.Trim(), namaBaru.Trim(), id))
                     If sandi<>"" Then
                         Dim salt=RandomNumberGenerator.GetBytes(16)
                         u.Exec("UPDATE dbo.Pengguna SET Salt=@p0,PasswordHash=@p1 WHERE PenghuniID=@p2",salt,Database.Hash(sandi,salt),id)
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

    Private Shared Sub Terbitkan(u As DbUnit, sampai As Date)
        u.Exec("EXEC dbo.TerbitkanTagihan @Hari=@p0",sampai.Date)
    End Sub

    Public Sub BuatTagihan()
        Petugas()
        db.Write(Sub(u) Terbitkan(u,Date.Today))
    End Sub

    ' idSewa=0 berarti masuk pertama. kamarTujuan=0 berarti keluar.
    Public Sub UbahPenempatan(resident As Integer, idSewa As Integer, kamarTujuan As Integer, Optional tanggal As Date?=Nothing,
                              Optional idPenempatan As Integer=0)
        Petugas()
        Dim hari=If(tanggal,Date.Today).Date
        PeriksaTanggal(hari)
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
                         If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.Sewa WHERE PenghuniID=@p0 AND (TanggalSelesai IS NULL OR TanggalSelesai>@p1)",resident,hari))>0 Then
                             Throw New InvalidOperationException("Tanggal masuk bertabrakan dengan sewa lain milik penghuni ini.")
                         End If
                         lease=CInt(u.Scalar("INSERT dbo.Sewa(PenghuniID,TanggalMulai,TarifBulananDisepakati) OUTPUT inserted.SewaID VALUES(@p0,@p1,@p2)",resident,hari,tarif))
                     Else
                         Dim mulai=u.Scalar("SELECT pk.TanggalMasuk FROM dbo.PenempatanKamar pk JOIN dbo.Sewa s ON s.SewaID=pk.SewaID
                             WHERE pk.SewaID=@p0 AND s.PenghuniID=@p1 AND s.TanggalSelesai IS NULL AND pk.TanggalKeluar IS NULL
                             AND (@p2=0 OR pk.PenempatanID=@p2)",lease,resident,idPenempatan)
                         If mulai Is Nothing Then Throw New InvalidOperationException("Sewa sudah berubah. Muat ulang halaman.")
                         PeriksaTanggal(hari,CDate(mulai))
                         If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.Tagihan WHERE SewaID=@p0 AND Periode>@p1",lease,hari))>0 Then
                             Throw New InvalidOperationException("Tagihan untuk bulan sesudah tanggal ini sudah terbit. Periksa periode tagihan sebelum melanjutkan.")
                         End If
                         ' Bulan pindah masih memakai tarif lama. Saat keluar, tagihan berhenti di bulan keluar.
                         Terbitkan(u,hari)
                         CekBaris(u.Exec("UPDATE dbo.PenempatanKamar SET TanggalKeluar=@p1 WHERE SewaID=@p0 AND TanggalKeluar IS NULL",lease,hari))
                     End If
                     If kamarTujuan=0 Then
                         CekBaris(u.Exec("UPDATE dbo.Sewa SET TanggalSelesai=@p1 WHERE SewaID=@p0 AND TanggalSelesai IS NULL",lease,hari))
                     Else
                         If CInt(u.Scalar("SELECT COUNT(*) FROM dbo.PenempatanKamar WHERE KamarID=@p0 AND TanggalKeluar>@p1",kamarTujuan,hari))>0 Then
                             Throw New InvalidOperationException("Kamar tujuan masih ditempati pada tanggal tersebut. Periksa Riwayat kamar.")
                         End If
                         u.Exec("INSERT dbo.PenempatanKamar(SewaID,KamarID,TanggalMasuk) VALUES(@p0,@p1,@p2)",lease,kamarTujuan,hari)
                         u.Exec("UPDATE dbo.Sewa SET TarifBulananDisepakati=@p0 WHERE SewaID=@p1",tarif,lease)
                         Terbitkan(u,Date.Today)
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
