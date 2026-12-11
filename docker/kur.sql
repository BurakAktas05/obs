-- Docker'ın kendi veri birimindeki akademik sunum veritabanını hazırlar.
IF DB_ID(N'AOBS') IS NULL EXEC(N'CREATE DATABASE AOBS');
GO
USE AOBS;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.AobsSema') IS NULL
BEGIN
    IF EXISTS(SELECT 1 FROM sys.tables WHERE is_ms_shipped=0)
        THROW 50000, N'Dolu veritabanına örnek şema kurulamaz.', 1;
:r /sema/01_TablolariOlustur.sql
END;
COMMIT;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.AobsSema WHERE Surum=1)
    THROW 50001, N'Şema sürümü uyumsuz.', 1;
GO
:r /sunum/ornek.sql
