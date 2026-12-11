# 1. Kendi Bilgisayarında Kurulum ve Çalıştırma Rehberi

Selam! Bu rehber, projeyi GitHub üzerinden kendi Windows bilgisayarına indirip **tek satır kod yazmadan** çalıştırman ve sunuma gönül rahatlığıyla hazırlanman için adım adım yazıldı.

---

## Başlamadan Önce Bilgisayarda Neler Olmalı?

1. **Git:** Projeyi GitHub'dan çekebilmek için (PowerShell'de `git --version` yazınca sürüm görüyorsan tamamdır).
2. **Visual Studio 2022 veya üzeri (Community sürümü ücretsizdir ve yeterlidir):**
   - Kurulum sırasında **".NET masaüstü geliştirme"** kutucuğu işaretli olmalı.
   - Sağdaki bileşenlerde **".NET Framework 4.7.2 hedefleme paketi (Targeting Pack)"** seçili olmalı. *(Eğer daha önce kurduysan Visual Studio Installer → Değiştir menüsünden kolayca ekleyebilirsin.)*
3. **Veritabanı için iki seçenekten biri (ikisi de hazır DB kurar):**
   - **Seçenek A (Önerilen):** **Docker Desktop** (Windows'ta Linux containers modu açık olmalı).
   - **Seçenek B (Docker yoksa):** Visual Studio'yla beraber gelen **SQL Server Express LocalDB** (veya SQL Server Express).

---

## Adım 1: Projeyi Bilgisayarına İndir

PowerShell aç, projeyi koymak istediğin klasöre git (örneğin Masaüstü) ve şu iki satırı yaz:

```powershell
git clone https://github.com/BurakAktas05/obs.git
cd obs
```

Artık tüm proje dosyaları `obs` klasörünün içinde hazır!

---

## Adım 2: Projeyi Hazır Veritabanıyla Çalıştır

Bilgisayarına göre aşağıdaki **3 yöntemden birini** seçebilirsin:

### Yöntem A: Docker Desktop ile Tek Komut (En Rahat Yöntem)

1. **Docker Desktop**'ı aç ve sol altta motorun yeşil ("Engine running") olduğunu gör. Sağ alt sistem tepsisindeki Docker simgesine sağ tıkladığında *"Switch to Windows containers"* yazıyorsa zaten doğru moddasın (Linux modundasın) demektir.
2. `obs` klasöründe PowerShell aç.
3. İlk seferde Windows betik çalıştırma izni isterse şu komutu yaz (sadece o pencere için izin verir):
   ```powershell
   Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
   ```
4. Şimdi tek komutu çalıştır:
   ```powershell
   .\SunumuBaslat.ps1
   ```

**Sen arkana yaslanırken bu komut arka planda şunları yapar:**
- Proje klasöründe `.env` dosyası yoksa otomatik güçlü bir SQL parolası üretip oraya kaydeder (`.gitignore` sayesinde parolan asla GitHub'a gönderilmez).
- `compose.yaml` içindeki **Microsoft SQL Server 2022** konteynerini (`127.0.0.1,14333`) indirip ayağa kaldırır ve veritabanı hazır olana kadar bekler.
- `docker/kur.sql` ve `docker/ornek.sql` betiklerini çalıştırıp `AOBS` veritabanını, tabloları ve örnek sunum verilerini (3 öğrenci, 3 ders, 4 şube, 8 ders kaydı, kural profili) yükler.
- `AOBS.sln` çözümünü Release modunda derler.
- Masaüstü uygulamasını (`AOBS.exe`) Docker sunucu bilgileriyle açar!

5. Uygulama açılınca **Veritabanı bağlantısı → Bağlan** butonuna bas. Adres (`127.0.0.1,14333`) otomatik dolu gelir. Bağlan deyince bütün butonlar açılır.

#### Sunum Pratiği İçin Altın Değerinde Docker Komutları
- İşin bitince konteyneri durdurmak için:
  ```powershell
  docker compose stop
  ```
- Pratik yaparken notları/öğrencileri değiştirdin ve sunumdan hemen önce **ilk tertemiz veritabanına dönmek** istiyorsan:
  ```powershell
  docker compose down -v
  .\SunumuBaslat.ps1
  ```
  *(Bu işlem eski konteyner verisini siler ve örnek veritabanını sıfırdan kurar.)*

---

### Yöntem B: Docker Olmadan (Visual Studio LocalDB ile Hazır Veritabanı)

Diyelim ki okul laboratuvarındaki bilgisayarda Docker yok ya da sanallaştırma kapalı. Hiç sorun değil! Visual Studio ile birlikte gelen **LocalDB** üzerinden de birebir aynı hazır veritabanını 2 saniyede kurabilirsin:

1. `obs` klasöründe PowerShell aç ve şu komutu çalıştır:
   ```powershell
   Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
   .\YerelOrnekVeriYukle.ps1
   ```
   *(Varsayılan olarak `(localdb)\MSSQLLocalDB` örneğine bağlanır, `AOBS` veritabanını ve tabloları açar, hazır sunum verilerini yükler. Bilgisayarında SQL Express varsa `.\YerelOrnekVeriYukle.ps1 -Sunucu ".\SQLEXPRESS"` yazabilirsin.)*
2. Klasördeki `AOBS.sln` dosyasına çift tıkla ve Visual Studio'da aç.
3. Klavyeden **F5**'e bas (veya üstteki yeşil **Başlat / Start** butonuna tıkla).
4. Açılan ekranda **Veritabanı bağlantısı → Bağlan** tıkla (`(localdb)\MSSQLLocalDB` varsayılan olarak hazır gelir). Tüm verilerle kullanıma hazırsın!

---

### Yöntem C: Acil Durum / Veritabanısız Çevrimdışı Sunum

Sunum sırasında SQL Server ile ilgili en ufak bir aksilik yaşarsan bile panik yok:

1. Uygulamayı başlat (**F5** veya `AOBS\bin\Release\AOBS.exe`).
2. Ana ekranda sağ alttaki **Örnek transkripti incele** butonuna bas.
3. Bellek içi örnek öğrenci dosyası (`Ekin Aras`) açılır. Üstelik sahte bir ekran değildir; arka planda gerçek `DegerlendirmeServisi` ve `TranskriptServisi` çalışır. Harf notlarını, bağıl hesap gerekçelerini, **Final Provası**nı ve `.txt` çıktısını buradan da canlı gösterebilirsin.

---

## Visual Studio Tasarım Ekranını (Designer) Gösterme

Hocamız isterse *"Formları Designer'dan açıp görelim"* diyebilir. Nasıl göstereceksin?
1. Visual Studio'nun sağ tarafındaki **Solution Explorer (Çözüm Gezgini)** penceresinde `AOBS → Forms` klasörünü aç.
2. Örneğin `AnaForm.cs` veya `NotGirisFormu.cs` dosyasına çift tıkla.
3. Karşına sürükle-bırak destekli görsel tasarım ekranı gelir. Üstteki lacivert başlığa veya bir butona tıklayıp sağ alttaki **Properties** panelinden `Name` (`btnBaglanti`, `txtVize` vb.) ve renk/font ayarlarını gösterebilirsin.
4. Koduna geçmek için forma sağ tıklayıp **View Code (F7)** demen yeterli.

---

## Takılırsan Diye Sık Karşılaşılan Hatalar ve Çözümleri

| Karşına Çıkan Durum | Neden Olur? | Nasıl Çözesin? |
|---|---|---|
| `SunumuBaslat.ps1 çalıştırılamıyor` / `running scripts is disabled` | Windows PowerShell güvenlik kilidi | Aynı pencerede `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass` yazıp tekrar dene. |
| `Docker Desktop Linux containers durumunu kontrol edin` | Docker kapalı veya Windows modunda | Docker Desktop'ı başlat; sağ tık menüsünde *"Switch to Linux containers"* seçeneği varsa tıkla. |
| `Visual Studio MSBuild ve .NET Framework 4.7.2 hedefleme paketi gerekli` | VS kurulumunda paket eksik | Visual Studio Installer → Değiştir → *.NET masaüstü geliştirme* ve *.NET Framework 4.7.2 targeting pack* yükle. |
| `Örnek veri yüklemek için boş bir AOBS veritabanı gerekir` | `YerelOrnekVeriYukle.ps1` çalıştırırken daha önce aynı DB varmış | SSMS/VS SQL Explorer'dan eski `AOBS` veritabanını sil veya `DROP DATABASE AOBS` yapıp betiği tekrar çalıştır. |
| Pratik yaparken notları değiştirdim, eski haline dönmek istiyorum | Örnek veriler değişti | Docker'da `docker compose down -v` sonrası `.\SunumuBaslat.ps1` çalıştır. |
