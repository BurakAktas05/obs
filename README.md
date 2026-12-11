# AÖBS | Akademik Öğrenci Bilgi Sistemi

C# (.NET Framework 4.7.2) ve Windows Forms kullanılarak geliştirilmiş, Microsoft SQL Server (ADO.NET) tabanlı **Akademik Öğrenci Bilgi Sistemi (AÖBS)** masaüstü uygulaması.

> **Sunum öncesi hazırlık notu:** Sunum yapacak arkadaşın canlı demoda sürpriz yaşamaması için sunum öncesinde gereksiz geçici deneme kayıtlarını temizlemesi, veritabanını başlangıç verisine döndürmesi ve koddaki yorumları kendi anlatım diline göre gözden geçirip her satırı kendi cümleleriyle açıklayabilmesi önerilir.

---

## Sunum ve Kurulum Belgeleri (`sunum/`)

Sunum yapacak arkadaşın ek kod yazmadan projeyi kendi bilgisayarında kurup çalışabilmesi ve eksiksiz sunabilmesi için hazırlanmış dosyalar:

1. [**Kendi Bilgisayarında Kurulum ve Çalıştırma Rehberi**](sunum/01_Kendi_Bilgisayarinda_Kurulum.md) — GitHub'dan indirmeden Docker / LocalDB hazır veritabanı kurulumuna kadar adım adım rehber.
2. [**Sunum Akışı ve Canlı Demo Senaryosu**](sunum/02_Sunum_Akisi_ve_Canli_Demo.md) — Değerlendirme kriterlerine (%40 Tasarım/Kod, %30 Fonksiyonellik/Hata Yönetimi, %30 Sunum/Demo) birebir uygun 5 dakikalık canlı demo planı.
3. [**Kod Parçaları, NTP (OOP) Anlatımı ve Soru-Cevap**](sunum/03_Kod_Parcalari_ve_NTP_Anlatimi.md) — W3Schools C# seviyesinde sade kod anlatımları, sunuma kopyalanabilir kod parçaları ve hoca sorularına net cevaplar.
4. [**Hazır Sunum Slayt İçeriği (12 Slayt)**](sunum/AOBS_Sunum_Slaytlari.md) — Slayt başlıkları, mimari/veritabanı şemaları, kısa kod örnekleri ve konuşma notları.
5. [**AÖBS Teknik ve Kullanım Rehberi**](AOBS-Rehber.md) — Dosya haritası ve hesaplama kuralları özeti.

---

## Hızlı Başlangıç (Hazır Veritabanı ile)

### Seçenek 1: Docker Desktop ile Tek Komut (Önerilen)

1. Bilgisayarda **Visual Studio** (`.NET masaüstü geliştirme` + `.NET Framework 4.7.2 hedefleme paketi`) ve **Docker Desktop** (Linux containers aktif) kurulu olmalıdır.
2. Proje klasöründe PowerShell açıp çalıştırın:
   ```powershell
   .\SunumuBaslat.ps1
   ```
   Bu komut otomatik olarak:
   - İlk çalıştırmada `.env` dosyasına güvenli bir veritabanı parolası üretir (`.gitignore` ile Git dışında kalır).
   - `compose.yaml` içindeki **SQL Server 2022** konteynerini başlatır (`127.0.0.1,14333`).
   - `docker/kur.sql` ve `docker/ornek.sql` ile `AOBS` veritabanını, tabloları ve hazır sunum verilerini kurar.
   - `AOBS.sln` çözümünü derleyip uygulamayı başlatır.
3. Açılan pencerede **Veritabanı bağlantısı → Bağlan** tıklayın. Hazır veritabanı doğrudan yüklenir.

Konteyneri durdurmak için `docker compose stop`, veritabanını tamamen sıfırlayıp temiz örnek veriye dönmek için `docker compose down -v` kullanabilirsiniz.

### Seçenek 2: Docker Olmadan (Visual Studio LocalDB ile Hazır Veritabanı)

Docker kurulu olmayan bir bilgisayarda Visual Studio ile gelen SQL Server LocalDB kullanılabilir:

1. Proje klasöründe PowerShell açıp hazır DB kurulum betiğini çalıştırın:
   ```powershell
   .\YerelOrnekVeriYukle.ps1
   ```
   *(Varsayılan olarak `(localdb)\MSSQLLocalDB` üzerine `AOBS` veritabanını, tabloları ve örnek verileri kurar. SQL Express için `.\YerelOrnekVeriYukle.ps1 -Sunucu ".\SQLEXPRESS"` kullanabilirsiniz.)*
2. `AOBS.sln` dosyasını Visual Studio'da açıp **F5** ile çalıştırın.
3. **Veritabanı bağlantısı → Bağlan** ile bağlanın.

### Seçenek 3: Veritabanı Olmadan İnceleme

SQL Server veya Docker erişimi olmayan bir ortamda ana ekrandaki **Örnek transkripti incele** düğmesiyle bellekteki örnek öğrenci dosyasını açıp aynı hesaplama servislerini gösterebilirsiniz.

---

## Proje Özellikleri (10/10 Tam Kapsam)

| # | Özellik | İlgili Sınıflar / Formlar |
|---|---|---|
| 1 | Öğrenci kayıt ve yönetimi | `Ogrenci`, `OgrenciFormu`, `AkademikDepo` |
| 2 | Ders kataloğu, şube açma ve ders kaydı | `Ders`, `AcilanDers`, `DersFormu`, `DersKayitFormu` |
| 3 | Vize–final not girişi ve satır sürümü kontrolü | `SinavNotlari`, `NotGirisFormu`, `Surum (rowversion)` |
| 4 | Ağırlıklı başarı notu hesaplama | `SinavNotlari.Agirlikli(...)` |
| 5 | Bağıl değerlendirme (sınıf ortalaması, $\sigma$, $z$ puanı) | `SinifOlcegiKurali`, `DegerlendirmeServisi` |
| 6 | Harf notu hesaplama ve final barajı kontrolü | `FinalBarajiKurali`, `KuralServisi`, `KuralFormu` |
| 7 | Transkript oluşturma, final provası ve `.txt` aktarımı | `TranskriptServisi`, `TranskriptFormu` |
| 8 | Dönem (DANO) ve genel not ortalaması (GANO) hesabı | `TranskriptServisi.Olustur(...)` |
| 9 | Mezuniyet şartları denetimi | `Transkript.KosullarSaglandi(...)` |
| 10 | Yerel kredi ve AKTS kontrolü | `Ders`, `Transkript`, `KuralProfili` |

---

## Yazılım Mimarisi ve NTP (OOP) İlkeleri

Proje `Models`, `Forms`, `Services` ve `Veritabani` klasörlerine ayrılmıştır:

- **Kapsülleme (Encapsulation):** `SinavNotlari` sınıfında `Vize` ve `Final` yalnızca okunabilir (`get`) özelliklerdir; kurucu metot (`constructor`) 0–100 aralığını doğrulamadan nesne oluşturulmasına izin vermez. Tüm modellerde veri alanları özellik (`{ get; set; }`) üzerinden sunulur.
- **Soyutlama (Abstraction):** `DegerlendirmeKurali` soyut (`abstract`) sınıfı tüm değerlendirme kuralları için ortak `Uygula(NotSonucu, KuralProfili)` sözleşmesini tanımlar.
- **Kalıtım (Inheritance):** `FinalBarajiKurali` ve `SinifOlcegiKurali` sınıfları `DegerlendirmeKurali` sınıfından türetilmiştir; formlar `System.Windows.Forms.Form` sınıfından miras alır.
- **Çok Biçimlilik (Polymorphism):** `DegerlendirmeServisi`, farklı kural nesnelerini `DegerlendirmeKurali[]` dizisinde tutar ve aynı `kural.Uygula(...)` çağrısı çalışma zamanında ilgili alt sınıfın metodunu çalıştırır. Modellerde `ToString()` metodu `override` edilmiştir.
- **Güvenli Veri Erişimi:** Tüm SQL sorguları `SqlParameter` ile parametreli çalışır (`SQL Injection` koruması), eşzamanlı düzenleme çakışmaları `rowversion` ile önlenir, arayüz `async/await` + `Task.Run` ile donmadan çalışır.

---

## Değerlendirme Kriterleriyle Eşleştirme

| Kriter | Ağırlık | Projede Karşılığı |
|---|---|---|
| Proje Tasarımı ve Kod Kalitesi | %40 | 4 NTP ilkesi, 4 klasörlü temiz mimari, parametreli ADO.NET, Designer uyumlu formlar |
| Fonksiyonellik ve Hata Yönetimi | %30 | 10 özelliğin tamamı, 0–100 kontrolü, baraj/bağıl/mutlak geçişi, `SqlException` (2601/2627/547) yakalama, `rowversion` |
| Sunum ve Demo | %30 | Hazır Docker/LocalDB veritabanı, çevrimdışı örnek dosya, değişmeyen final provası, adım adım sunum rehberleri |
