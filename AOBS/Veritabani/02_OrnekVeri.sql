-- Yerel SQL Server (LocalDB / SQL Express / SSMS) için hazır sunum verilerini yükler.
-- Önce 01_TablolariOlustur.sql ile tabloların kurulmuş olması gerekir.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.SunumKurulumu', N'U') IS NULL
BEGIN
    IF EXISTS(SELECT 1 FROM dbo.Ogrenci) OR EXISTS(SELECT 1 FROM dbo.Ders) OR EXISTS(SELECT 1 FROM dbo.KuralProfili)
        THROW 50002, N'Örnek veri yüklemek için boş bir AOBS veritabanı gerekir.', 1;

    INSERT INTO dbo.Ogrenci (Numara, AdSoyad, Program) VALUES
        (N'OR-001', N'Ekin Aras', N'Yazılım Mühendisliği'),
        (N'OR-002', N'Deniz Ural', N'Yazılım Mühendisliği'),
        (N'OR-003', N'İpek Tan', N'Yazılım Mühendisliği');

    INSERT INTO dbo.Ders (Kod, Ad, Kredi, Akts) VALUES
        (N'YZ201', N'Nesne Tabanlı Programlama', 3, 5),
        (N'YZ203', N'Veri Modelleme', 3, 5),
        (N'YZ206', N'Yazılım Atölyesi', 3, 5);

    INSERT INTO dbo.AcilanDers (DersId, Yil, Donem, Sube)
    SELECT d.Id, 2026, x.Donem, N'A'
    FROM (VALUES (N'YZ201', 1), (N'YZ203', 1), (N'YZ201', 2), (N'YZ206', 2)) x(Kod, Donem)
    JOIN dbo.Ders d ON d.Kod = x.Kod;

    INSERT INTO dbo.DersKaydi (OgrenciId, AcilanId, DersId, Yil, Donem, Vize, Final)
    SELECT o.Id, a.Id, d.Id, a.Yil, a.Donem, x.Vize, x.Final
    FROM (VALUES
        (N'OR-001', N'YZ201', 1, 90, 40),
        (N'OR-002', N'YZ201', 1, 72, 75),
        (N'OR-003', N'YZ201', 1, 58, 65),
        (N'OR-001', N'YZ203', 1, 70, 80),
        (N'OR-001', N'YZ201', 2, 84, 88),
        (N'OR-002', N'YZ201', 2, 67, 68),
        (N'OR-003', N'YZ201', 2, 55, 60),
        (N'OR-001', N'YZ206', 2, 74, NULL)
    ) x(Numara, Kod, Donem, Vize, Final)
    JOIN dbo.Ogrenci o ON o.Numara = x.Numara
    JOIN dbo.Ders d ON d.Kod = x.Kod
    JOIN dbo.AcilanDers a ON a.DersId = d.Id AND a.Yil = 2026 AND a.Sube = N'A' AND a.Donem = x.Donem;

    INSERT INTO dbo.KuralProfili (Id, Ad, VizeYuzdesi, FinalBaraji, EnAzKisi, GecmeKatsayisi, HedefKredi, HedefAkts, HedefGano, Olcek)
    VALUES (
        1,
        N'Sunum deneyi (kurmaca)',
        40,
        45,
        3,
        1,
        6,
        10,
        2,
        N'AA;4;85;1' + CHAR(10) + N'BB;3;70;0' + CHAR(10) + N'CC;2;60;-0,5' + CHAR(10) + N'DD;1;50;-1' + CHAR(10) + N'FF;0;0;-2'
    );

    CREATE TABLE dbo.SunumKurulumu (Surum int PRIMARY KEY);
    INSERT INTO dbo.SunumKurulumu (Surum) VALUES (1);
END;

COMMIT;
