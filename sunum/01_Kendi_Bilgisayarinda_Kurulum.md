# 1. Kendi Bilgisayarında Kurulum ve Çalıştırma Rehberi

Bu rehber, projeyi GitHub üzerinden indirip kendi Windows bilgisayarında **sıfırdan hiç kod yazmadan** çalıştırmak ve sunuma hazırlanmak için hazırlanmıştır.

---

## Gereksinimler

Bilgisayarınızda şu bileşenlerin bulunması gerekir:

1. **Git:** Projeyi indirmek için (`git --version` ile kontrol edebilirsiniz).
2. **Visual Studio 2022 veya üzeri (Community yeterlidir):**
   - Kurulumda **".NET masaüstü geliştirme"** iş yükü seçili olmalıdır.
   - Bireysel bileşenlerde **".NET Framework 4.7.2 hedefleme paketi (Targeting Pack)"** işaretli olmalıdır.
3. **Veritabanı için iki seçenekten biri:**
   - **Seçenek A (Önerilen):** **Docker Desktop** (Windows'ta Linux containers modu açık).
   - **Seçenek B (Docker yoksa):** Visual Studio ile gelen **SQL Server Express LocalDB** (veya SQL Server Express).

---

## Adım 1: Projeyi Bilgisayara İndirme

PowerShell veya Terminal açıp projeyi indirmek istediğiniz klasöre gidin ve şu komutu çalıştırın:

```powershell
git clone https://github.com/BurakAktas05/obs.git
cd obs
```

---

## Adım 2: Projeyi Çalıştırma

### Yöntem A: Docker Desktop ile Tek Komutla Başlatma (Hazır Veritabanı Dahil)

1. **Docker Desktop** uygulamasını açın ve sağ alttaki simgenin yeşil ("Engine running") olmasını bekleyin. Linux konteyner modunda olduğundan emin olun.
2. Proje klasöründe (`obs`) PowerShell açın.
3. Eğer PowerShell betik çalıştırma izni hatası verirse önce şu komutu çalıştırın:
   ```powershell
   Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
   ```
4. Ardından başlatıcıyı çalıştırın:
   ```powershell
   .\SunumuBaslat.ps1
   ```

**Bu betik sizin yerinize neleri otomatik yapar?**
- Proje klasöründe `.env` dosyası yoksa otomatik bir SQL parolası oluşturur (bu dosya `.gitignore` içindedir, GitHub'a gitmez).
- `compose.yaml` içindeki **SQL Server 2022** konteynerini (`127.0.0.1,14333`) ayağa kaldırır ve hazır olmasını bekler.
- `docker/kur.sql` ve `docker/ornek.sql` betiklerini çalıştırarak `AOBS` veritabanını, tabloları ve örnek sunum verilerini otomatik oluşturur.
- `AOBS.sln` çözümünü Release modunda derler.
- `AOBS.exe` masaüstü uygulamasını Docker bağlantı bilgileriyle başlatır.

5. Uygulama açılınca **Veritabanı bağlantısı → Bağlan** tıklayın. Sunucu adresi (`127.0.0.1,14333`) otomatik dolu gelir. Bağlanınca tüm düğmeler açılır ve hazır verilerle çalışmaya başlarsınız.

#### Docker Yararlı Komutları
- Konteyneri durdurmak için:
  ```powershell
  docker compose stop
  ```
- Veritabanını tamamen silip ilk tertemiz sunum verisine dönmek için (örneğin pratik yaparken notları değiştirdiyseniz sunumdan önce çok işe yarar):
  ```powershell
  docker compose down -v
  .\SunumuBaslat.ps1
  ```

---

### Yöntem B: Docker Olmadan (LocalDB / SQL Express ile Hazır Veritabanı)

Bilgisayarınızda Docker Desktop çalışmıyorsa (örneğin okul laboratuvarında veya sanallaştırma kapalı bir bilgisayarda):

1. Proje klasöründe PowerShell açın ve hazır veritabanı kurulum betiğini çalıştırın:
   ```powershell
   Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
   .\YerelOrnekVeriYukle.ps1
   ```
   - Varsayılan olarak Visual Studio'nun `(localdb)\MSSQLLocalDB` örneğine bağlanır, `AOBS` veritabanını ve tabloları oluşturur, hazır sunum verilerini yükler.
   - SQL Server Express kullanıyorsanız: `.\YerelOrnekVeriYukle.ps1 -Sunucu ".\SQLEXPRESS"` yazın.
2. `AOBS.sln` dosyasını Visual Studio'da çift tıklayarak açın.
3. Klavyeden **F5**'e basın (veya üstten **Başlat / Start** tıklayın).
4. Açılan ana ekranda **Veritabanı bağlantısı → Bağlan** tıklayın. `(localdb)\MSSQLLocalDB` varsayılan olarak gelir; **Bağlan** deyin.

---

### Yöntem C: Acil Durum / Veritabanısız Çevrimdışı Sunum

Sunum sırasında SQL Server veya Docker ile ilgili beklenmedik bir sorun çıkarsa uygulama yine de çalışır:

1. Uygulamayı açın (Visual Studio'dan **F5** veya `AOBS\bin\Release\AOBS.exe`).
2. Ana ekranda sağ alttaki **Örnek transkripti incele** düğmesine basın.
3. Bellekteki kurmaca öğrenci dosyası (`Ekin Aras`) üzerinden **Transkript, Hesap İzi, Final Provası ve Metin Belgesine Aktarma** özelliklerinin tamamını aynı gerçek hesaplama servisleriyle gösterebilirsiniz.

---

## Visual Studio Designer'ı Görme (Hocaya Gösterilecek Kısım)

Formların Visual Studio Designer üzerinden düzenlenebilir olduğu proje şartıdır. Sunumda gerekirse göstermek için:
1. Visual Studio'da **Çözüm Gezgini (Solution Explorer)** panelinden `AOBS → Forms → AnaForm.cs` (veya `NotGirisFormu.cs`) üzerine çift tıklayın.
2. Tasarım görünümü açılır. Üstteki lacivert başlık paneli veya bir buton seçildiğinde sağdaki **Properties** penceresinde `Name` (`btnBaglanti`, `pnlUstBaslik` vb.) ve renk/konum ayarları doğrudan görünür.
3. Kod kısmını görmek için forma sağ tıklayıp **View Code (F7)** diyebilirsiniz.

---

## Sık Karşılaşılan Sorunlar ve Çözümleri

| Sorun | Nedeni | Çözümü |
|---|---|---|
| `SunumuBaslat.ps1 çalıştırılamıyor / digitally signed` hatası | Windows PowerShell betik kısıtlaması | Aynı pencerede `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass` çalıştırıp tekrar deneyin. |
| `Docker Desktop Linux containers durumunu kontrol edin` | Docker kapalı veya Windows containers modunda | Docker Desktop'ı başlatın; sağ tık menüsünde *"Switch to Linux containers"* varsa ona basın. |
| `Visual Studio MSBuild ve .NET Framework 4.7.2 hedefleme paketi gerekli` | VS eksik bileşen | Visual Studio Installer → Değiştir → *.NET masaüstü geliştirme* ve *.NET Framework 4.7.2 targeting pack* kurun. |
| `AOBS adı başka tablolar içeren bir veritabanında kullanılıyor` | Daha önce aynı adda başka tablo içeren `AOBS` DB kalmış | SQL Server'da eski `AOBS` veritabanını silin veya farklı bir SQL örneği kullanın. |
| Notları deneme yaparken değiştirdim, ilk haline döndürmek istiyorum | Örnek veriler güncellendi | Docker'da `docker compose down -v` yapıp `.\SunumuBaslat.ps1` çalıştırın. LocalDB'de `sqllocaldb stop MSSQLLocalDB` / veritabanını silip `.\YerelOrnekVeriYukle.ps1` çalıştırın. |
