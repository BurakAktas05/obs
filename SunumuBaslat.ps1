# Windows masaüstü istemcisini derler ve kurmaca SQL verileriyle açar.
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $parolaDosyasi = Join-Path $PSScriptRoot '.env'
    if (!(Test-Path -LiteralPath $parolaDosyasi)) {
        $parola = 'Ao9!' + [guid]::NewGuid().ToString('N')
        [IO.File]::WriteAllText($parolaDosyasi, "AOBS_DB_PASSWORD=$parola")
    }
    $satir = Get-Content -LiteralPath $parolaDosyasi | Where-Object { $_ -match '^AOBS_DB_PASSWORD=.+' } | Select-Object -First 1
    if (!$satir) { throw 'Yerel .env dosyasında AOBS_DB_PASSWORD değeri eksik.' }
    $parola = $satir.Substring('AOBS_DB_PASSWORD='.Length)
    # Compose ve istemciye aynı değeri ver. Parola komut satırına yazılmaz.
    $oncekiParola = $env:AOBS_DB_PASSWORD
    try {
        $env:AOBS_DB_PASSWORD = $parola
        docker compose up -d --wait sql
        if ($LASTEXITCODE -ne 0) { throw 'SQL Server başlatılamadı. Docker Desktop Linux containers durumunu kontrol edin.' }
        docker compose run --rm --no-deps kurulum
        if ($LASTEXITCODE -ne 0) { throw 'SQL şeması veya örnek kayıtlar hazırlanamadı.' }
    } finally { $env:AOBS_DB_PASSWORD = $oncekiParola }
    $msbuild = $null
    $bulucu = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path -LiteralPath $bulucu) {
        $kurulumlar = & $bulucu -all -prerelease -products '*' -property installationPath
        foreach ($yol in $kurulumlar) {
            $aday = Join-Path $yol 'MSBuild\Current\Bin\MSBuild.exe'
            if (Test-Path -LiteralPath $aday) { $msbuild = $aday; break }
        }
    }
    if (!$msbuild) {
        $komut = Get-Command msbuild -ErrorAction SilentlyContinue
        if ($komut) { $msbuild = $komut.Source }
    }
    if (!$msbuild) { throw 'Visual Studio (veya Build Tools) MSBuild ile .NET Framework 4.7.2 hedefleme paketi gerekli.' }
    & $msbuild AOBS.sln /p:Configuration=Release /nologo /verbosity:minimal
    if ($LASTEXITCODE -ne 0) { throw 'Windows istemcisi derlenemedi.' }
    $baslat = New-Object Diagnostics.ProcessStartInfo
    $baslat.FileName = (Resolve-Path 'AOBS\bin\Release\AOBS.exe').Path
    $baslat.UseShellExecute = $false
    $baslat.EnvironmentVariables['AOBS_DOCKER_SERVER'] = '127.0.0.1,14333'
    $baslat.EnvironmentVariables['AOBS_DOCKER_PASSWORD'] = $parola
    [void][Diagnostics.Process]::Start($baslat)
} finally { Pop-Location }
