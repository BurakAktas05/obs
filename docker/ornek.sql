-- Tek transaction sayesinde örnek sınıf ya bütünüyle kurulur ya geri alınır.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.SunumKurulumu') IS NULL
BEGIN
    IF EXISTS(SELECT 1 FROM dbo.Ogrenci) OR EXISTS(SELECT 1 FROM dbo.Ders) OR EXISTS(SELECT 1 FROM dbo.KuralProfili)
        THROW 50002, N'Örnek veri için boş bir AOBS veritabanı gerekir.', 1;
    INSERT dbo.Ogrenci(Numara,AdSoyad,Program) VALUES
        (N'OR-001',N'Ekin Aras',N'Yazılım Mühendisliği'),(N'OR-002',N'Deniz Ural',N'Yazılım Mühendisliği'),(N'OR-003',N'İpek Tan',N'Yazılım Mühendisliği');
    INSERT dbo.Ders(Kod,Ad,Kredi,Akts) VALUES
        ('YZ201',N'Nesne Tabanlı Programlama',3,5),('YZ203',N'Veri Modelleme',3,5),('YZ206',N'Yazılım Atölyesi',3,5);
    INSERT dbo.AcilanDers(DersId,Yil,Donem,Sube)
        SELECT d.Id,2026,x.Donem,N'A' FROM (VALUES ('YZ201',1),('YZ203',1),('YZ201',2),('YZ206',2)) x(Kod,Donem)
        JOIN dbo.Ders d ON d.Kod=x.Kod;
    -- Kimlik numaraları SQL Server tarafından üretilir. Kayıtlar öğrenci numarası ve ders koduyla eşlenir.
    INSERT dbo.DersKaydi(OgrenciId,AcilanId,DersId,Yil,Donem,Vize,Final)
        SELECT o.Id,a.Id,d.Id,a.Yil,a.Donem,x.Vize,x.Final FROM (VALUES
        ('OR-001','YZ201',1,90,40),('OR-002','YZ201',1,72,75),('OR-003','YZ201',1,58,65),
        ('OR-001','YZ203',1,70,80),('OR-001','YZ201',2,84,88),('OR-002','YZ201',2,67,68),
        ('OR-003','YZ201',2,55,60),('OR-001','YZ206',2,74,NULL)) x(Numara,Kod,Donem,Vize,Final)
        JOIN dbo.Ogrenci o ON o.Numara=x.Numara JOIN dbo.Ders d ON d.Kod=x.Kod
        JOIN dbo.AcilanDers a ON a.DersId=d.Id AND a.Yil=2026 AND a.Sube=N'A' AND a.Donem=x.Donem;
    INSERT dbo.KuralProfili(Id,Ad,VizeYuzdesi,FinalBaraji,EnAzKisi,GecmeKatsayisi,HedefKredi,HedefAkts,HedefGano,Olcek)
        VALUES(1,N'Sunum deneyi (kurmaca)',40,45,3,1,6,10,2,N'AA;4;85;1'+CHAR(10)+N'BB;3;70;0'+CHAR(10)+N'CC;2;60;-0,5'+CHAR(10)+N'DD;1;50;-1'+CHAR(10)+N'FF;0;0;-2');
    CREATE TABLE dbo.SunumKurulumu (Surum int PRIMARY KEY);
    INSERT dbo.SunumKurulumu VALUES(1);
END;
COMMIT;
