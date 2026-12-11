DECLARE @hari date=CAST(GETDATE() AS date);
DECLARE @bulan date=DATEFROMPARTS(YEAR(@hari),MONTH(@hari),1);
INSERT dbo.Kamar(NomorKamar,Lantai,TipeKamar,TarifStandar,DalamPerawatan) VALUES
 ('A-01',1,'Standar',850000,0),('A-02',1,'Standar',850000,0),('A-03',1,'Superior',900000,0),
 ('A-04',1,'Superior',900000,1),('B-01',2,'Deluxe',1100000,0),('B-02',2,'Deluxe',1100000,0);
INSERT dbo.Penghuni(NamaLengkap,NoHP,KontakDarurat) VALUES
 ('Alya Putri','081200000001','Ibu Alya'),('Bima Pratama','081200000002','Ayah Bima');
INSERT dbo.Sewa(PenghuniID,TanggalMulai,TarifBulananDisepakati)
SELECT p.PenghuniID,@bulan,k.TarifStandar FROM dbo.Penghuni p
JOIN dbo.Kamar k ON k.NomorKamar=CASE WHEN p.NamaLengkap='Alya Putri' THEN 'A-03' ELSE 'A-01' END;
INSERT dbo.PenempatanKamar(SewaID,KamarID,TanggalMasuk)
SELECT s.SewaID,k.KamarID,@bulan FROM dbo.Sewa s JOIN dbo.Penghuni p ON p.PenghuniID=s.PenghuniID
JOIN dbo.Kamar k ON k.NomorKamar=CASE WHEN p.NamaLengkap='Alya Putri' THEN 'A-03' ELSE 'A-01' END;
EXEC dbo.TerbitkanTagihan @hari;
INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES ('pemilik01','Pemilik Kost','Pemilik',NULL,0xea212cb9506daf342667ed71fdb70cae,0xb8cefba8425d8346efe72bd32541c7bbc4b396ca804f0eee579182daafc7333f);
INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES ('petugas01','Petugas Kost','Petugas',NULL,0xf8e52bbcf71ed19e0280eaeb602717ec,0xd04351e113dc0a104500148537a48590c5245a8812e85b4590b8e2c75b3c3a4e);
INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES ('alya','Alya Putri','Penghuni',(SELECT PenghuniID FROM dbo.Penghuni WHERE NamaLengkap='Alya Putri'),0x71b9deb0ca2b8c6411f31d406b74e45c,0x3ce33e31ebb649a5dc9f38961b9bf47b2b558b13c9b0165d1039bf3531e03ec3);
INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES ('bima','Bima Pratama','Penghuni',(SELECT PenghuniID FROM dbo.Penghuni WHERE NamaLengkap='Bima Pratama'),0x927a8465ff2a1f3214f246c6e0c3e8bc,0x45b914dd733576d45e05db607a1e5f5c76ee6a2edfd8a56feb27c25aa230e25b);
INSERT dbo.Pembayaran(TagihanID,TanggalBayar,JumlahBayar,MetodeBayar,DicatatOlehID)
SELECT t.TagihanID,@hari,600000,'Transfer',u.PenggunaID FROM dbo.vTagihan t CROSS JOIN dbo.Pengguna u
WHERE t.NamaLengkap='Alya Putri' AND u.Username='petugas01';
