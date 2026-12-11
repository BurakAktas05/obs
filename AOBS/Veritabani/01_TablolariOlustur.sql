-- AOBS veritabanında, uygulamanın kurulum işlemi içindeki transaction ile çalışır.
CREATE TABLE dbo.Ogrenci (
    Id int IDENTITY PRIMARY KEY, Numara nvarchar(24) NOT NULL UNIQUE,
    AdSoyad nvarchar(100) NOT NULL, Program nvarchar(100) NOT NULL
);
CREATE TABLE dbo.Ders (
    Id int IDENTITY PRIMARY KEY, Kod nvarchar(24) NOT NULL UNIQUE, Ad nvarchar(100) NOT NULL,
    Kredi decimal(5,2) NOT NULL CHECK(Kredi > 0), Akts decimal(5,2) NOT NULL CHECK(Akts > 0)
);
CREATE TABLE dbo.AcilanDers (
    Id int IDENTITY PRIMARY KEY, DersId int NOT NULL REFERENCES dbo.Ders(Id),
    Yil int NOT NULL CHECK(Yil BETWEEN 1900 AND 2199), Donem int NOT NULL CHECK(Donem BETWEEN 1 AND 3),
    Sube nvarchar(20) NOT NULL, UNIQUE(DersId,Yil,Donem,Sube),
    UNIQUE(Id,DersId,Yil,Donem)
);
CREATE TABLE dbo.DersKaydi (
    Id int IDENTITY PRIMARY KEY, OgrenciId int NOT NULL REFERENCES dbo.Ogrenci(Id),
    AcilanId int NOT NULL, DersId int NOT NULL, Yil int NOT NULL, Donem int NOT NULL,
    Vize decimal(5,2) NULL CHECK(Vize BETWEEN 0 AND 100),
    Final decimal(5,2) NULL CHECK(Final BETWEEN 0 AND 100),
    Surum rowversion NOT NULL,
    FOREIGN KEY(AcilanId,DersId,Yil,Donem) REFERENCES dbo.AcilanDers(Id,DersId,Yil,Donem),
    UNIQUE(OgrenciId,DersId,Yil,Donem)
);
CREATE INDEX IX_Kayit_Sube ON dbo.DersKaydi(AcilanId);
CREATE TABLE dbo.KuralProfili (
    Id int PRIMARY KEY CHECK(Id=1), Ad nvarchar(120) NOT NULL,
    VizeYuzdesi decimal(5,2) NOT NULL, FinalBaraji decimal(5,2) NOT NULL,
    EnAzKisi int NOT NULL, GecmeKatsayisi decimal(4,2) NOT NULL,
    HedefKredi decimal(8,2) NOT NULL, HedefAkts decimal(8,2) NOT NULL, HedefGano decimal(4,2) NOT NULL,
    Olcek nvarchar(2000) NOT NULL
);
CREATE TABLE dbo.AobsSema(Surum int NOT NULL PRIMARY KEY);
INSERT INTO dbo.AobsSema(Surum) VALUES(1);
