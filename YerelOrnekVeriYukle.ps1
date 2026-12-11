# Docker olmadan yerel SQL Server (LocalDB veya SQL Express) için hazır sunum veritabanını kurar.
param(
    [string]$Sunucu = '(localdb)\MSSQLLocalDB'
)

$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    Add-Type -AssemblyName System.Data

    function Invoke-Sql([string]$veritabani, [string]$komutMetni) {
        $ayar = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
        $ayar['Data Source'] = $Sunucu
        $ayar['Initial Catalog'] = $veritabani
        $ayar['Integrated Security'] = $true
        $ayar['Connect Timeout'] = 8
        $baglanti = New-Object System.Data.SqlClient.SqlConnection($ayar.ConnectionString)
        $baglanti.Open()
        try {
            $komut = $baglanti.CreateCommand()
            $komut.CommandText = $komutMetni
            [void]$komut.ExecuteNonQuery()
        } finally {
            $baglanti.Close()
        }
    }

    Write-Host "1/3 · Veritabanı kontrol ediliyor ($Sunucu)..."
    Invoke-Sql 'master' "IF DB_ID(N'AOBS') IS NULL CREATE DATABASE [AOBS];"

    Write-Host "2/3 · Tablolar kontrol ediliyor..."
    $semaSql = [IO.File]::ReadAllText((Resolve-Path 'AOBS\Veritabani\01_TablolariOlustur.sql').Path, [Text.Encoding]::UTF8)
    $kurulumKontrol = @"
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.AobsSema', N'U') IS NULL
BEGIN
    IF EXISTS(SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
        THROW 50000, N'AOBS veritabanında başka tablolar var. İşlem durduruldu.', 1;
    $semaSql
END;
COMMIT;
"@
    Invoke-Sql 'AOBS' $kurulumKontrol

    Write-Host "3/3 · Hazır sunum verileri yükleniyor..."
    $ornekSql = [IO.File]::ReadAllText((Resolve-Path 'AOBS\Veritabani\02_OrnekVeri.sql').Path, [Text.Encoding]::UTF8)
    Invoke-Sql 'AOBS' $ornekSql

    Write-Host "Hazır! Artık Visual Studio'da AOBS.sln'yi açıp F5 ile çalıştırabilir, Bağlan penceresinde '$Sunucu' seçebilirsiniz." -ForegroundColor Green
} finally {
    Pop-Location
}
