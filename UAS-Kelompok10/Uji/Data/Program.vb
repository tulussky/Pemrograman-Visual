Imports System.Data
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient
Imports Microsoft.SqlServer.TransactSql.ScriptDom

Module Program
    Private lulus As Integer

    Sub Main(args As String())
        CekMandiri()
        CekTanggal()
        CekPendaftaran()
        CekDokumen()
        If Not args.Contains("--tanpa-db") Then
            Dim master As New SqlConnectionStringBuilder(Database.Lokal) With {.InitialCatalog="master"}
            Dim nama="RuangKost_Uji_" & Guid.NewGuid().ToString("N")
            Using conn As New SqlConnection(master.ConnectionString)
                conn.Open()
                Using buat As New SqlCommand("CREATE DATABASE [" & nama & "]",conn)
                    buat.ExecuteNonQuery()
                End Using
                Try
                    Dim target As New SqlConnectionStringBuilder(master.ConnectionString) With {.InitialCatalog=nama}
                    CekDatabase(New Database(target.ConnectionString))
                Finally
                    SqlConnection.ClearAllPools()
                    Using drop As New SqlCommand("DROP DATABASE [" & nama & "]",conn)
                        drop.ExecuteNonQuery()
                    End Using
                End Try
            End Using
        End If
        Console.WriteLine(lulus & " pemeriksaan lulus.")
    End Sub

    Private Sub CekTanggal()
        Dim staf As New Kost(New Database(),2,"Petugas","Petugas",0)
        Dim pemilik As New Kost(New Database(),1,"Pemilik","Pemilik",0)
        Dim penghuni As New Kost(New Database(),3,"Penghuni","Penghuni",1)
        Dim hari=Date.Today
        Dim awal=New Date(hari.Year,hari.Month,1)
        Kost.PeriksaTanggal(hari,hari)
        Kost.PeriksaKoreksi(awal,hari)
        Cek(True,"Tanggal masuk dan keluar boleh sama")
        Kost.PeriksaRencana(hari,hari.AddYears(2))
        Cek(True,"Rencana keluar boleh melewati tahun berjalan")
        Ditolak(Of ArgumentException)(Sub() staf.KoreksiTanggal(1,hari,Nothing,hari.AddDays(-1)),"Rencana keluar sebelum masuk ditolak")
        Ditolak(Of ArgumentException)(Sub() staf.KoreksiTanggal(1,hari,hari,hari.AddMonths(1)),"Jadwal tidak bisa menggantikan tanggal keluar aktual")
        Ditolak(Of ArgumentException)(Sub() staf.UbahPenempatan(1,1,0,hari.AddDays(1)),"Konfirmasi keluar aktual tidak bisa dilakukan untuk tanggal mendatang")
        Ditolak(Of UnauthorizedAccessException)(Sub() pemilik.KoreksiTanggal(1,hari,Nothing,hari.AddMonths(1)),"Pemilik hanya melihat rencana keluar")
        Ditolak(Of ArgumentException)(Sub() staf.UbahPenempatan(1,0,1,hari.AddDays(1)),"Tanggal masuk mendatang ditolak")
        Ditolak(Of ArgumentException)(Sub() Kost.PeriksaTanggal(hari.AddDays(-1),hari),"Keluar sebelum masuk ditolak")
        Ditolak(Of ArgumentException)(Sub() staf.KoreksiTanggal(1,hari,hari.AddDays(-1)),"Koreksi urutan tanggal tidak valid ditolak")
        Ditolak(Of ArgumentException)(Sub() Kost.PeriksaKoreksi(awal,awal.AddDays(-1)),"Perubahan periode tagihan ditolak")
        Ditolak(Of ArgumentException)(Sub() Kost.PeriksaKoreksi(awal,awal.AddYears(-1)),"Bulan sama pada tahun lain ditolak")
        Ditolak(Of UnauthorizedAccessException)(Sub() pemilik.KoreksiTanggal(1,hari,Nothing),"Pemilik tidak bisa mengoreksi tanggal")
        Ditolak(Of UnauthorizedAccessException)(Sub() penghuni.KoreksiTanggal(1,hari,hari),"Penghuni tidak bisa mengoreksi tanggal")
    End Sub

    Private Sub Cek(kondisi As Boolean, nama As String)
        If Not kondisi Then Throw New Exception("Gagal - " & nama)
        lulus+=1
        Console.WriteLine("Lulus - " & nama)
    End Sub

    Private Sub Ditolak(Of T As Exception)(aksi As Action, nama As String)
        Try
            aksi()
        Catch ex As T
            Cek(True,nama)
            Return
        End Try
        Throw New Exception("Operasi semestinya ditolak - " & nama)
    End Sub

    Private Sub CekMandiri()
        Dim assembly=GetType(Database).Assembly
        Dim parser As New TSql160Parser(True)
        Dim resourceNames=assembly.GetManifestResourceNames().Where(Function(n) n.EndsWith(".sql")).ToArray()
        Cek(resourceNames.Length=2,"Dua skrip SQL disertakan")
        For Each resource In resourceNames
            Using r As New StreamReader(assembly.GetManifestResourceStream(resource))
                Dim sql=r.ReadToEnd()
                Dim errors As IList(Of ParseError)=Nothing
                Dim skrip=DirectCast(parser.Parse(New StringReader(sql),errors),TSqlScript)
                If errors.Count>0 Then Throw New Exception(String.Join(vbLf,errors.Select(Function(e) e.Line & " " & e.Message)))
                Cek(True,"Sintaks T-SQL " & resource.Split("."c).Reverse().Skip(1).First())
                If resource.EndsWith("01_Skema.sql") Then
                    Dim tabel=skrip.Batches.SelectMany(Function(b) b.Statements).OfType(Of CreateTableStatement)()
                    Dim sewa=tabel.Single(Function(t) t.SchemaObjectName.BaseIdentifier.Value="Sewa")
                    Cek(sewa.Definition.ColumnDefinitions.Any(Function(c) c.ColumnIdentifier.Value="RencanaKeluar"),"Jadwal terpisah dari tanggal selesai sewa")
                    Dim tagihan=tabel.Single(Function(t) t.SchemaObjectName.BaseIdentifier.Value="Tagihan")
                    Dim aturan=tagihan.Definition.TableConstraints.OfType(Of CheckConstraintDefinition)()
                    Cek(aturan.Any(Function(c) c.ConstraintIdentifier?.Value="CK_Tagihan_JatuhTempo"),
                        "CHECK jatuh tempo yang membandingkan dua kolom berada di tingkat tabel Tagihan")
                End If
                If resource.EndsWith("02_Contoh.sql") Then
                    Dim hashes=Regex.Matches(sql,"0x([0-9a-f]{32}),0x([0-9a-f]{64})")
                    Cek(hashes.Count=7,"Dua pengelola dan lima akun penghuni")
                    For Each nama In {"Tulus","Yunus","Daffa","Brando","Alya Putri"}
                        Cek(sql.Contains("('" & nama & "','0812",StringComparison.Ordinal),"Contoh penghuni " & nama)
                    Next
                    For Each m As Match In hashes
                        Dim salt=Convert.FromHexString(m.Groups(1).Value)
                        Dim ref=Convert.FromHexString(m.Groups(2).Value)
                        Cek(CryptographicOperations.FixedTimeEquals(Database.Hash("KostDemo10!",salt),ref),"Sandi contoh cocok dengan hash SQL")
                        Cek(Not CryptographicOperations.FixedTimeEquals(Database.Hash("salah",salt),ref),"Sandi keliru menghasilkan hash berbeda")
                    Next
                End If
            End Using
        Next
        Dim viewer As New Kost(New Database(),4,"Alya","Penghuni",1)
        Ditolak(Of UnauthorizedAccessException)(Sub() viewer.Kamar(),"Penghuni tidak bisa membaca daftar kamar pengelola")
        Ditolak(Of UnauthorizedAccessException)(Sub() viewer.Penghuni(),"Penghuni tidak bisa membaca daftar penghuni lain")
        Ditolak(Of UnauthorizedAccessException)(Sub() viewer.Bayar(1,50000,"Tunai"),"Penghuni tidak bisa mencatat penerimaan")
        Dim owner As New Kost(New Database(),1,"Pemilik","Pemilik",0)
        Ditolak(Of UnauthorizedAccessException)(Sub() owner.BuatTagihan(),"Pemilik hanya membaca data")
    End Sub

    Private Sub CekPendaftaran()
        For Each gagal In {"","1234567","        ",New String("x"c,129)}
            Dim sandi=gagal
            Ditolak(Of ArgumentException)(Sub() Database.ValidasiPenghuni("Ayu","081234567890","Ibu","ayu",sandi),"Sandi pendaftaran tidak valid ditolak")
        Next
        Ditolak(Of ArgumentException)(Sub() Database.ValidasiPenghuni("Ayu","abc","Ibu","ayu","KostUji10!"),"Nomor HP salah ditolak")
        Ditolak(Of ArgumentException)(Sub() Database.ValidasiPenghuni("Ayu","081234567890","Ibu","dua kata","KostUji10!"),"Username dengan spasi ditolak")
        Database.ValidasiPenghuni("Ayu","081234567890","Ibu","ayu","KostUji10!")
        Ditolak(Of ArgumentException)(Sub() Database.ValidasiPenghuni(" ","081234567890","Ibu","ayu","KostUji10!"),"Nama kosong ditolak")
        Ditolak(Of ArgumentException)(Sub() Database.ValidasiPenghuni("Ayu","081234567890"," ","ayu","KostUji10!"),"Kontak darurat kosong ditolak")
        Dim acak=RandomNumberGenerator.GetBytes(16)
        Dim hash=Database.Hash("Sandi-Uji-01",acak)
        Cek(hash.Length=32 AndAlso CryptographicOperations.FixedTimeEquals(hash,Database.Hash("Sandi-Uji-01",acak)) AndAlso
            Not CryptographicOperations.FixedTimeEquals(hash,Database.Hash("Sandi-Uji-01",RandomNumberGenerator.GetBytes(16))),"Sandi sama dengan salt berbeda menghasilkan hash berbeda")
    End Sub

    Private Sub CekDokumen()
        Dim data As New DataTable()
        For Each nama In {"PembayaranID","TagihanID","NamaLengkap","Periode","TanggalBayar","JumlahBayar","MetodeBayar","Petugas",
                          "NominalTagihan","DibayarSebelumnya","NomorKamar"}
            data.Columns.Add(nama,GetType(Object))
        Next
        Dim periode=New Date(2026,12,1)
        Dim metode={"Transfer","Tunai","QRIS"}
        For i=1 To 27
            data.Rows.Add(i,5,"Alya Putri",periode,periode.AddDays(5),600000D,metode((i-1) Mod 3),"Petugas Kost",900000D,0D,"A-03")
        Next
        Dim satu As New DokumenPembayaran(data.Rows(0))
        Cek(satu.NamaFile="Kuitansi-RK-000001" AndAlso satu.Total=600000D,"Kuitansi hanya memuat satu transaksi")
        Cek(DokumenPembayaran.Terbilang(600000D)="Enam ratus ribu rupiah","Terbilang cicilan sewa")
        Cek(DokumenPembayaran.Terbilang(1101000D)="Satu juta seratus satu ribu rupiah","Terbilang jutaan dan ratusan ribu")
        Cek(DokumenPembayaran.Terbilang(1000000001012D)="Satu triliun seribu dua belas rupiah","Terbilang triliun dan belasan")
        Dim semua As New DokumenPembayaran(data.AsEnumerable(),periode,"","Pemilik Kost")
        Dim pribadi As New DokumenPembayaran(data.AsEnumerable().Take(20),Nothing,"Alya","Alya Putri")
        Cek(pribadi.JumlahHalaman=2 AndAlso pribadi.Total=12000000D,"Dua halaman penuh untuk pembayaran penghuni")
        Cek(semua.JumlahHalaman=3 AndAlso semua.Total=16200000D,"Hitungan penerimaan lintas halaman")
        For Each dok In {satu,semua,pribadi}
            Using aliran As New MemoryStream(KanvasPdf.Buat(dok)), baca=PdfSharp.Pdf.IO.PdfReader.Open(aliran,PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import)
                Cek(baca.PageCount=dok.JumlahHalaman,"PDF terbaca dengan jumlah halaman sesuai")
            End Using
        Next
        data.Rows(1)("NamaLengkap")="=CONTOH, ""nama"" " & vbLf & "kedua"
        Dim hasil As New DokumenPembayaran({data.Rows(1)},Nothing,"CONTOH")
        Dim csv=System.Text.Encoding.UTF8.GetString(hasil.Csv())
        Cek(csv.Contains("RK-000002") AndAlso Not csv.Contains("RK-000001") AndAlso csv.Contains(",600000,"),"CSV hanya memuat transaksi yang dipilih dan rupiah bulat")
        Cek(csv.Contains("'=CONTOH, """"nama"""" ") AndAlso csv.Contains(vbLf & "kedua"),"CSV melindungi rumus, petik, koma dan baris baru")
        Ditolak(Of InvalidOperationException)(Sub()
            Dim kosong As New DokumenPembayaran(Array.Empty(Of DataRow)(),Nothing,"")
        End Sub,"Dokumen kosong ditolak")
    End Sub

    Private Sub CekDatabase(db As Database)
        db.Prepare()
        db.Prepare()
        Dim staf=db.Login("petugas01","KostDemo10!")
        Dim pemilik=db.Login("pemilik01","KostDemo10!")
        Dim alya=db.Login("alya","KostDemo10!")
        Dim tulus=db.Login("tulus","KostDemo10!")
        Cek(staf.Peran="Petugas" AndAlso pemilik.Peran="Pemilik","Login akun pengelola")
        Dim awal=staf.Penghuni()
        Cek(awal.Rows.Count=5 AndAlso awal.AsEnumerable().Select(Function(r) CStr(r("NomorKamar"))).Distinct().Count()=5,"Lima penghuni dengan kamar berbeda setelah dua kali persiapan")
        For Each contoh In {("tulus","Tulus","A-01",850000D),("yunus","Yunus","A-02",0D),
                             ("daffa","Daffa","B-02",1100000D),("brando","Brando","B-03",900000D),
                             ("alya","Alya Putri","A-03",300000D)}
            Dim penghuniDemo=db.Login(contoh.Item1,"KostDemo10!")
            Dim tempat=penghuniDemo.Riwayat().AsEnumerable().Single()
            Dim tagihanDemo=penghuniDemo.Tagihan().AsEnumerable().Single()
            Cek(penghuniDemo.Peran="Penghuni" AndAlso penghuniDemo.Nama=contoh.Item2 AndAlso
                CStr(tempat("NamaLengkap"))=contoh.Item2 AndAlso CStr(tempat("NomorKamar"))=contoh.Item3 AndAlso
                CDec(tagihanDemo("Sisa"))=contoh.Item4,"Login, kamar dan sisa tagihan " & contoh.Item2)
        Next
        Cek(db.Login("alya","salah") Is Nothing,"Login dengan sandi keliru ditolak")
        db.TambahPenghuni("Ayu","081230000007","Ibu","ayu.baru","KostUji10!")
        Dim akunBaru=db.Login("ayu.baru","KostUji10!")
        Cek(akunBaru.Peran="Penghuni" AndAlso akunBaru.Riwayat().Rows.Count=0 AndAlso akunBaru.Pembayaran(Today,True).Rows.Count=0 AndAlso akunBaru.Tagihan().Rows.Count=0,"Akun baru tanpa akses ke sewa dan tagihan orang lain")
        Ditolak(Of UnauthorizedAccessException)(Sub() akunBaru.BuatTagihan(),"Pendaftar tidak dapat menerbitkan tagihan")
        Ditolak(Of InvalidOperationException)(Sub() db.TambahPenghuni("Tes","081230000008","Ibu","petugas01","KostUji10!"),"Nama petugas tidak dapat digunakan kembali")
        Ditolak(Of InvalidOperationException)(Sub() db.TambahPenghuni("Tes","+6281230000007","Ibu","penghuni2","KostUji10!"),"Nomor yang sama dengan awalan +62 ditolak")
        Cek(staf.Penghuni().Rows.Count=6,"Tidak ada profil tambahan setelah pendaftaran gagal")
        Dim idBaru=CInt(staf.Penghuni().Select("Username='ayu.baru'").Single()("PenghuniID"))
        Ditolak(Of UnauthorizedAccessException)(Sub() akunBaru.UbahPenempatan(idBaru,0,1),"Pendaftar tidak bisa menempatkan dirinya sendiri")
        Dim tag=alya.Tagihan().Rows.Cast(Of DataRow)().Single()
        Cek(CDec(tag("Sisa"))=300000D AndAlso tulus.Tagihan().Rows.Count=1 AndAlso tulus.Pembayaran(Today,True).Rows.Count=0,"Pemisahan data Alya dan Tulus")
        Dim id=CInt(tag("TagihanID"))
        Dim pertama=CInt(alya.Pembayaran(Today,True).Rows(0)("PembayaranID"))
        Ditolak(Of InvalidOperationException)(Sub() tulus.RincianKuitansi(pertama),"Kuitansi Alya tidak dapat dibuka penghuni lain")
        Try
            db.Write(Sub(u) u.Exec("UPDATE dbo.Tagihan SET JatuhTempo=DATEADD(day,-1,Periode) WHERE TagihanID=@p0",id))
            Throw New Exception("Tanggal jatuh tempo sebelum periode semestinya ditolak")
        Catch ex As SqlException When ex.Number=547 AndAlso ex.Message.Contains("CK_Tagihan_JatuhTempo")
            Cek(True,"SQL Server menolak jatuh tempo sebelum periode tagihan")
        End Try
        staf.Bayar(id,100000,"Tunai")
        Ditolak(Of InvalidOperationException)(Sub() staf.Bayar(id,300000,"Tunai"),"Pembayaran berlebih ditolak")
        staf.Bayar(id,200000,"QRIS")
        Dim akhir=staf.RincianKuitansi(CInt(alya.Pembayaran(Today,True).Rows(0)("PembayaranID")))
        Cek(CDec(akhir("DibayarSebelumnya"))=700000D AndAlso CDec(akhir("JumlahBayar"))=200000D,"Kuitansi terakhir menghitung pembayaran terdahulu")
        Cek(CStr(alya.Tagihan().Rows(0)("Status"))="Lunas" AndAlso alya.Pembayaran(Today,True).Rows.Count=3,"Dua pembayaran baru melunasi tagihan")
        Dim totals=pemilik.Pembayaran(Today).AsEnumerable().Sum(Function(r) CDec(r("JumlahBayar")))
        Cek(totals=1750000D,"Laporan pemilik berdasarkan kas masuk")
        staf.BuatTagihan()
        staf.BuatTagihan()
        Cek(staf.Tagihan().Rows.Count=5,"Penerbitan tagihan berulang tidak menggandakan data")
        Dim aktif=staf.Penghuni().Select("Username='alya'").Single()
        Dim kosong=staf.Kamar().Select("NomorKamar='B-01'").Single()
        Dim terisi=staf.Kamar().Select("NomorKamar='A-01'").Single()
        Dim penghuni=CInt(aktif("PenghuniID")), sewa=CInt(aktif("SewaID"))
        Ditolak(Of InvalidOperationException)(Sub() staf.UbahPenempatan(penghuni,sewa,CInt(terisi("KamarID"))),"Pindah ke kamar terisi ditolak")
        staf.UbahPenempatan(penghuni,sewa,CInt(kosong("KamarID")))
        Cek(alya.Riwayat().Rows.Count=2 AndAlso CStr(alya.Riwayat().Rows(0)("NomorKamar"))="B-01","Pindah kamar mempertahankan riwayat")
        Cek(CDec(alya.Tagihan().Rows(0)("NominalTagihan"))=900000D,"Tarif baru tidak mengubah tagihan lama")
        Dim cetakUlang=alya.RincianKuitansi(pertama)
        Cek(CStr(cetakUlang("NomorKamar"))="A-03" AndAlso CDec(cetakUlang("DibayarSebelumnya"))=0D AndAlso
            CDec(cetakUlang("NominalTagihan"))-CDec(cetakUlang("JumlahBayar"))=300000D,"Cetak ulang mempertahankan kamar dan saldo sebelum pelunasan")
        staf.UbahPenempatan(penghuni,sewa,0)
        Cek(staf.Kamar().Select("NomorKamar='B-01'").Single()("Status").ToString()="Kosong","Keluar mengosongkan kamar")
        Ditolak(Of SqlException)(Sub() staf.HapusPenghuni(penghuni),"Penghapusan penghuni dengan riwayat ditolak")
        Cek(db.Login("alya","KostDemo10!") IsNot Nothing,"Rollback mempertahankan akun penghuni")
        staf.SimpanPenghuni(0,"Penghuni Uji","0812345678","Keluarga","uji","KostUji10!")
        Dim baru=CInt(staf.Penghuni().Select("Username='uji'").Single()("PenghuniID"))
        staf.SimpanPenghuni(baru,"Penghuni Uji 2","0812345678","Keluarga","uji","")
        Cek(db.Login("uji","KostUji10!").Nama="Penghuni Uji 2","Perubahan data dan akun konsisten")
        staf.HapusPenghuni(baru)
        Cek(db.Login("uji","KostUji10!") Is Nothing,"Hapus akun penghuni yang belum mempunyai riwayat")
        staf.SimpanKamar(0,"Z-01",3,"Standar",850000,False)
        Dim room=CInt(staf.Kamar().Select("NomorKamar='Z-01'").Single()("KamarID"))
        staf.SimpanKamar(room,"Z-01",3,"Superior",945000,True)
        Dim hasilUbah=staf.Kamar().Select("NomorKamar='Z-01'").Single()
        Cek(CStr(hasilUbah("TipeKamar"))="Superior" AndAlso CDec(hasilUbah("TarifStandar"))=945000D,"Tipe dan tarif khusus kamar tersimpan")
        Cek(CStr(hasilUbah("Status"))="Perawatan","Status perawatan tercatat")
        Ditolak(Of InvalidOperationException)(Sub() staf.SimpanKamar(CInt(terisi("KamarID")),"A-01",1,"Standar",850000,True),
                                               "Kamar terisi tidak bisa diubah menjadi perawatan")
        Dim idTujuan=CInt(staf.Kamar().Select("NomorKamar='B-01'").Single()("KamarID"))
        staf.UbahPenempatan(idBaru,0,idTujuan)
        Cek(akunBaru.Riwayat().Rows.Count=1 AndAlso akunBaru.Riwayat().Rows(0)("NomorKamar").ToString()="B-01" AndAlso akunBaru.Tagihan().Rows.Count=1,"Penempatan pendaftar oleh petugas memulai sewa dan membuat tagihan pertama")
        staf.HapusKamar(room)
        Cek(staf.Kamar().Select("NomorKamar='Z-01'").Length=0,"Kamar kosong tanpa riwayat dapat dihapus")
        CekPenempatan(db,staf)
    End Sub

    Private Sub CekPenempatan(db As Database, staf As Kost)
        Dim bulan=New Date(Today.Year,Today.Month,1).AddMonths(-2)
        staf.SimpanPenghuni(0,"Uji Kalender","08123456789","Keluarga","kalender","KostUji10!")
        Dim orang=db.Login("kalender","KostUji10!")
        Dim id=CInt(staf.Penghuni().Select("Username='kalender'").Single()("PenghuniID"))
        staf.SimpanKamar(0,"U-01",2,"Standar",850000,False)
        staf.SimpanKamar(0,"U-02",2,"Deluxe",1100000,False)
        Dim asal=CInt(staf.Kamar().Select("NomorKamar='U-01'").Single()("KamarID"))
        Dim tujuan=CInt(staf.Kamar().Select("NomorKamar='U-02'").Single()("KamarID"))
        staf.UbahPenempatan(id,0,asal,bulan.AddDays(1))
        Dim aktif=staf.Kamar().Select("NomorKamar='U-01'").Single()
        Dim sewa=CInt(aktif("SewaID"))
        Cek(CDate(aktif("TanggalMasuk"))=bulan.AddDays(1) AndAlso orang.Tagihan().Rows.Count=3,"Masuk pada tanggal pilihan menagih semua bulan sewa")
        Ditolak(Of ArgumentException)(Sub() staf.UbahPenempatan(id,sewa,0,bulan),"Keluar sebelum penempatan ditolak")
        Ditolak(Of InvalidOperationException)(Sub() staf.UbahPenempatan(id,sewa,0,bulan.AddDays(4)),"Keluar tidak menghapus tagihan yang terbit")
        Dim catatan=CInt(orang.Riwayat().Rows(0)("PenempatanID"))
        Dim jadwal=Today.AddMonths(3)
        staf.KoreksiTanggal(catatan,bulan.AddDays(2),Nothing,jadwal)
        db.Prepare()
        Dim pemilik=db.Login("pemilik01","KostDemo10!")
        Dim terjadwal=pemilik.Riwayat().Select("PenempatanID=" & catatan).Single()
        Cek(CDate(terjadwal("RencanaKeluar"))=jadwal AndAlso terjadwal.IsNull("TanggalKeluar") AndAlso
            terjadwal("Status").ToString()="Terjadwal" AndAlso orang.Tagihan().Rows.Count=3,"Jadwal terlihat pemilik tanpa menutup sewa atau menagih bulan depan")
        staf.KoreksiTanggal(catatan,bulan.AddDays(2),Nothing,Nothing)
        Cek(orang.Riwayat().Rows(0).IsNull("RencanaKeluar"),"Jadwal bisa dibatalkan")
        staf.KoreksiTanggal(catatan,bulan.AddDays(2),Nothing,Today.AddDays(-1))
        Cek(orang.Riwayat().Rows(0)("Status").ToString()="Perlu konfirmasi" AndAlso
            pemilik.Kamar().Select("NomorKamar='U-01'").Single()("Status").ToString()="Terisi" AndAlso
            CDate(pemilik.Penghuni().Select("Username='kalender'").Single()("RencanaKeluar"))=Today.AddDays(-1),
            "Kamar tetap terisi saat jadwal terlewat")
        Cek(CDate(orang.Tagihan().Rows(2)("JatuhTempo"))=bulan.AddDays(11),"Jatuh tempo pertama mengikuti koreksi tanggal masuk")
        staf.UbahPenempatan(id,sewa,0,Today,catatan)
        Cek(CDate(orang.Riwayat().Rows(0)("TanggalKeluar"))=Today AndAlso
            pemilik.Kamar().Select("NomorKamar='U-01'").Single()("Status").ToString()="Kosong","Konfirmasi petugas menyimpan tanggal aktual dan mengosongkan kamar")

        ' Simulasikan sewa lama yang belum ditagih untuk menguji perpindahan dan keluar lintas bulan.
        Dim lama=bulan.AddMonths(-4)
        Dim pindah=lama.AddMonths(1).AddDays(3)
        Dim kontrak As Integer
        db.Write(Sub(u)
            kontrak=CInt(u.Scalar("INSERT dbo.Sewa(PenghuniID,TanggalMulai,TarifBulananDisepakati)
                OUTPUT inserted.SewaID VALUES(@p0,@p1,850000)",id,lama))
            u.Exec("INSERT dbo.PenempatanKamar(SewaID,KamarID,TanggalMasuk,TanggalKeluar) VALUES(@p0,@p1,@p2,@p3)",kontrak,tujuan,lama,pindah)
            u.Exec("INSERT dbo.PenempatanKamar(SewaID,KamarID,TanggalMasuk) VALUES(@p0,@p1,@p2)",kontrak,asal,pindah)
        End Sub)
        Dim selesai=lama.AddMonths(2).AddDays(10)
        staf.UbahPenempatan(id,kontrak,0,selesai)
        Dim akhir=orang.Riwayat().Rows(1)
        Dim idLama=CInt(akhir("PenempatanID"))
        Cek(CDate(akhir("TanggalKeluar"))=selesai AndAlso orang.Tagihan().Rows.Count=6,"Sewa lampau hanya ditagih sampai bulan keluar")
        staf.KoreksiTanggal(idLama,pindah.AddDays(1),selesai.AddDays(-1))
        Cek(CDate(db.Read("SELECT TanggalSelesai FROM dbo.Sewa WHERE SewaID=@p0",kontrak).Rows(0)(0))=selesai.AddDays(-1),"Koreksi tanggal keluar juga memperbarui sewa")
        Dim sebelum=orang.Riwayat().Rows(2)
        Cek(CDate(sebelum("TanggalKeluar"))=pindah.AddDays(1),"Koreksi tanggal masuk memperbarui tanggal keluar kamar asal")
        staf.KoreksiTanggal(CInt(sebelum("PenempatanID")),lama,pindah)
        Cek(CDate(orang.Riwayat().Rows(1)("TanggalMasuk"))=pindah,"Koreksi tanggal keluar memperbarui tanggal masuk kamar tujuan")
        Ditolak(Of InvalidOperationException)(Sub() staf.UbahPenempatan(id,0,tujuan,pindah),"Sewa dengan periode tumpang tindih ditolak")
        ' Perpindahan dua kamar dalam periode yang masih terbuka.
        staf.UbahPenempatan(id,0,tujuan,Today)
        Dim terakhir=CInt(staf.Kamar().Select("NomorKamar='U-02'").Single()("SewaID"))
        Dim sebelumnya=CInt(orang.Riwayat().Rows(0)("PenempatanID"))
        staf.KoreksiTanggal(sebelumnya,Today,Nothing,jadwal)
        staf.UbahPenempatan(id,terakhir,asal,Today)
        Dim riwayat=orang.Riwayat()
        Ditolak(Of InvalidOperationException)(Sub() staf.UbahPenempatan(id,terakhir,0,Today,sebelumnya),"Konfirmasi di baris lama tidak menutup kamar baru")
        Cek(CDate(riwayat.Rows(0)("RencanaKeluar"))=jadwal AndAlso riwayat.Rows(1).IsNull("RencanaKeluar"),"Jadwal mengikuti sewa saat penghuni pindah kamar")
        Cek(CDate(riwayat.Rows(0)("TanggalMasuk"))=Today AndAlso CDate(riwayat.Rows(1)("TanggalKeluar"))=Today,"Tanggal pindah sama pada kedua kamar")
    End Sub
End Module
