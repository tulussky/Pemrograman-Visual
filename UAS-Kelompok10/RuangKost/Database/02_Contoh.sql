DECLARE @hari date=CAST(GETDATE() AS date);
DECLARE @bulan date=DATEFROMPARTS(YEAR(@hari),MONTH(@hari),1);
INSERT dbo.Kamar(NomorKamar,Lantai,TipeKamar,TarifStandar,DalamPerawatan) VALUES
 ('A-01',1,'Standar',850000,0),('A-02',1,'Standar',850000,0),('A-03',1,'Superior',900000,0),
 ('A-04',1,'Superior',900000,1),('B-01',2,'Deluxe',1100000,0),('B-02',2,'Deluxe',1100000,0),
 ('B-03',2,'Superior',900000,0),('B-04',2,'Standar',850000,0);

-- Nomor dan kontak hanya digunakan untuk demonstrasi.
DECLARE @contoh TABLE (
    Nama nvarchar(90), HP nvarchar(16), Darurat nvarchar(90), Kamar nvarchar(12),
    Akun nvarchar(40), Salt binary(16), HashSandi binary(32), Bayar int, Metode varchar(10)
);
INSERT @contoh (Nama,HP,Darurat,Kamar,Akun,Salt,HashSandi,Bayar,Metode) VALUES
 ('Alya Putri','081200000001','Keluarga Alya','A-03','alya',
  0xc59150a8883a2d86fa7199b469ff9618,0x5d3982faf797fc4c81dbf57d2901aa8eab662f70655f6296c7eb1a1b9d16b625,600000,'Transfer'),
 ('Tulus','081200000002','Keluarga Tulus','A-01','tulus',
  0x9f1f68d2489794b3f21a3b7ccfebf332,0x5f083c17a3223b7092eb8f47defbc89daa3b09de00535c70490ca574f9d29961,0,NULL),
 ('Yunus','081200000003','Keluarga Yunus','A-02','yunus',
  0x992c70d70ccaadd6c66cd3ad47df1c6c,0xbf6718ce1fff6d5e4074acb5f083aa1fb414e3175072e2fda563e810706e87c9,850000,'Tunai'),
 ('Daffa','081200000004','Keluarga Daffa','B-02','daffa',
  0x05683259fed9ac9ad21eca9e3d20c856,0x24a1efda132dc618010c48a761b7ff6a92b238955022bf022e374b44298ae766,0,NULL),
 ('Brando','081200000005','Keluarga Brando','B-03','brando',
  0x49e4ee7820ba6aee5b7c1c77d6489a14,0xd5f22a676d8021bc8967bf36f3c4f6fe4e31f44e70c7f972c047b0b1285aa9f3,0,NULL);

INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES ('pemilik01','Pemilik Kost','Pemilik',NULL,0xea212cb9506daf342667ed71fdb70cae,0xb8cefba8425d8346efe72bd32541c7bbc4b396ca804f0eee579182daafc7333f);
INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash) VALUES ('petugas01','Petugas Kost','Petugas',NULL,0xf8e52bbcf71ed19e0280eaeb602717ec,0xd04351e113dc0a104500148537a48590c5245a8812e85b4590b8e2c75b3c3a4e);

INSERT dbo.Penghuni(NamaLengkap,NoHP,KontakDarurat)
SELECT Nama,HP,Darurat FROM @contoh;
INSERT dbo.Pengguna(Username,NamaLengkap,Peran,PenghuniID,Salt,PasswordHash)
SELECT c.Akun,c.Nama,'Penghuni',p.PenghuniID,c.Salt,c.HashSandi
FROM @contoh c JOIN dbo.Penghuni p ON p.NoHP=c.HP;
INSERT dbo.Sewa(PenghuniID,TanggalMulai,TarifBulananDisepakati)
SELECT p.PenghuniID,@bulan,k.TarifStandar FROM @contoh c
JOIN dbo.Penghuni p ON p.NoHP=c.HP JOIN dbo.Kamar k ON k.NomorKamar=c.Kamar;
INSERT dbo.PenempatanKamar(SewaID,KamarID,TanggalMasuk)
SELECT s.SewaID,k.KamarID,@bulan FROM @contoh c
JOIN dbo.Penghuni p ON p.NoHP=c.HP JOIN dbo.Sewa s ON s.PenghuniID=p.PenghuniID
JOIN dbo.Kamar k ON k.NomorKamar=c.Kamar;
EXEC dbo.TerbitkanTagihan @hari;
INSERT dbo.Pembayaran(TagihanID,TanggalBayar,JumlahBayar,MetodeBayar,DicatatOlehID)
SELECT t.TagihanID,@hari,c.Bayar,c.Metode,u.PenggunaID FROM @contoh c
JOIN dbo.Penghuni p ON p.NoHP=c.HP JOIN dbo.vTagihan t ON t.PenghuniID=p.PenghuniID
CROSS JOIN dbo.Pengguna u
WHERE c.Bayar>0 AND t.Periode=@bulan AND u.Username='petugas01';
