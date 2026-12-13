CREATE TABLE dbo.Kamar (
    KamarID int IDENTITY PRIMARY KEY,
    NomorKamar nvarchar(12) NOT NULL UNIQUE,
    Lantai int NOT NULL CHECK (Lantai BETWEEN 1 AND 99),
    TipeKamar nvarchar(50) NOT NULL,
    TarifStandar decimal(14,0) NOT NULL CHECK (TarifStandar > 0),
    DalamPerawatan bit NOT NULL DEFAULT 0
);
CREATE TABLE dbo.Penghuni (
    PenghuniID int IDENTITY PRIMARY KEY,
    NamaLengkap nvarchar(90) NOT NULL,
    NoHP nvarchar(22) NOT NULL,
    KontakDarurat nvarchar(90) NOT NULL
);
CREATE TABLE dbo.Pengguna (
    PenggunaID int IDENTITY PRIMARY KEY,
    Username nvarchar(40) NOT NULL UNIQUE,
    NamaLengkap nvarchar(90) NOT NULL,
    Peran varchar(10) NOT NULL CHECK (Peran IN ('Pemilik','Petugas','Penghuni')),
    PenghuniID int REFERENCES dbo.Penghuni,
    Salt binary(16) NOT NULL,
    PasswordHash binary(32) NOT NULL,
    Aktif bit NOT NULL DEFAULT 1,
    CHECK ((Peran='Penghuni' AND PenghuniID IS NOT NULL) OR (Peran<>'Penghuni' AND PenghuniID IS NULL))
);
CREATE UNIQUE INDEX UX_AkunPenghuni ON dbo.Pengguna(PenghuniID) WHERE PenghuniID IS NOT NULL;
CREATE TABLE dbo.Sewa (
    SewaID int IDENTITY PRIMARY KEY,
    PenghuniID int NOT NULL REFERENCES dbo.Penghuni,
    TanggalMulai date NOT NULL,
    TanggalSelesai date NULL,
    RencanaKeluar date NULL,
    TarifBulananDisepakati decimal(14,0) NOT NULL CHECK (TarifBulananDisepakati > 0),
    CHECK (TanggalSelesai >= TanggalMulai)
);
CREATE UNIQUE INDEX UX_SewaAktif ON dbo.Sewa(PenghuniID) WHERE TanggalSelesai IS NULL;
CREATE TABLE dbo.PenempatanKamar (
    PenempatanID int IDENTITY PRIMARY KEY,
    SewaID int NOT NULL REFERENCES dbo.Sewa,
    KamarID int NOT NULL REFERENCES dbo.Kamar,
    TanggalMasuk date NOT NULL,
    TanggalKeluar date,
    CHECK (TanggalKeluar >= TanggalMasuk)
);
CREATE UNIQUE INDEX UX_KamarAktif ON dbo.PenempatanKamar(KamarID) WHERE TanggalKeluar IS NULL;
CREATE UNIQUE INDEX UX_PenempatanAktif ON dbo.PenempatanKamar(SewaID) WHERE TanggalKeluar IS NULL;
CREATE TABLE dbo.Tagihan (
    TagihanID int IDENTITY PRIMARY KEY,
    SewaID int NOT NULL REFERENCES dbo.Sewa,
    Periode date NOT NULL CHECK (DAY(Periode)=1),
    JatuhTempo date NOT NULL,
    NominalTagihan decimal(14,0) NOT NULL CHECK (NominalTagihan > 0),
    CONSTRAINT CK_Tagihan_JatuhTempo CHECK (JatuhTempo >= Periode),
    UNIQUE (SewaID, Periode)
);
CREATE TABLE dbo.Pembayaran (
    PembayaranID int IDENTITY PRIMARY KEY,
    TagihanID int NOT NULL REFERENCES dbo.Tagihan,
    TanggalBayar date NOT NULL,
    JumlahBayar decimal(14,0) NOT NULL CHECK (JumlahBayar > 0),
    MetodeBayar varchar(10) NOT NULL CHECK (MetodeBayar IN ('Tunai','Transfer','QRIS')),
    DicatatOlehID int NOT NULL REFERENCES dbo.Pengguna
);
GO
CREATE VIEW dbo.vKamar AS
SELECT k.*, s.SewaID, p.PenghuniID, p.NamaLengkap, pk.TanggalMasuk,
       CASE WHEN k.DalamPerawatan=1 THEN 'Perawatan' WHEN s.SewaID IS NULL THEN 'Kosong' ELSE 'Terisi' END AS Status
FROM dbo.Kamar k
LEFT JOIN dbo.PenempatanKamar pk ON pk.KamarID=k.KamarID AND pk.TanggalKeluar IS NULL
LEFT JOIN dbo.Sewa s ON s.SewaID=pk.SewaID
LEFT JOIN dbo.Penghuni p ON p.PenghuniID=s.PenghuniID;
GO
CREATE VIEW dbo.vTagihan AS
SELECT t.*, s.PenghuniID, p.NamaLengkap, ISNULL(b.Dibayar,0) AS Dibayar,
       t.NominalTagihan-ISNULL(b.Dibayar,0) AS Sisa
FROM dbo.Tagihan t JOIN dbo.Sewa s ON s.SewaID=t.SewaID
JOIN dbo.Penghuni p ON p.PenghuniID=s.PenghuniID
LEFT JOIN (SELECT TagihanID,SUM(JumlahBayar) AS Dibayar FROM dbo.Pembayaran GROUP BY TagihanID) b
       ON b.TagihanID=t.TagihanID;
GO
CREATE PROCEDURE dbo.TerbitkanTagihan @Hari date AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Bulan date=DATEFROMPARTS(YEAR(@Hari),MONTH(@Hari),1);
    DECLARE @Periode date=(SELECT MIN(DATEFROMPARTS(YEAR(TanggalMulai),MONTH(TanggalMulai),1))
                           FROM dbo.Sewa WHERE TanggalSelesai IS NULL);
    WHILE @Periode <= @Bulan
    BEGIN
        INSERT dbo.Tagihan(SewaID,Periode,JatuhTempo,NominalTagihan)
        SELECT s.SewaID,@Periode,DATEADD(day,9,IIF(s.TanggalMulai>@Periode,s.TanggalMulai,@Periode)),s.TarifBulananDisepakati
        FROM dbo.Sewa s WHERE s.TanggalSelesai IS NULL AND s.TanggalMulai<=EOMONTH(@Periode)
        AND NOT EXISTS (SELECT 1 FROM dbo.Tagihan t WHERE t.SewaID=s.SewaID AND t.Periode=@Periode);
        SET @Periode=DATEADD(month,1,@Periode);
    END;
END;
