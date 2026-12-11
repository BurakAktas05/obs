# AÖBS - Akademik Öğrenci Bilgi Sistemi

Nesne Tabanlı Programlama dersi için C# (.NET Framework 4.7.2) ve Windows Forms kullanılarak geliştirilmiş, Microsoft SQL Server (ADO.NET) tabanlı öğrenci bilgi sistemi uygulaması.

## Özellikler

- Öğrenci kartı ekleme, düzenleme, silme ve arama
- Ders kataloğu (yerel kredi ve AKTS) ve dönem bazlı şube açma / ders kaydı
- Vize ve final not girişi (boş bırakılan sınav ile 0 notunun ayrılması, satır sürümü kontrolü)
- Ağırlıklı başarı notu hesaplama
- Sınıf ortalaması ve standart sapmaya göre bağıl değerlendirme (sınıf küçükse veya sapma 0 ise mutlak ölçeğe geçiş)
- Final barajı ve harf notu hesaplama
- Dönem ortalaması (DANO), genel ortalama (GANO) ve tekrar alınan derslerde son denemenin esas alınması
- Kazanılan yerel kredi, AKTS ve GANO hedeflerine göre mezuniyet şartları kontrolü
- Transkript oluşturma, final provası (kayıtları bozmadan deneme) ve `.txt` olarak dışa aktarma

## Klasör Yapısı

- `AOBS/Models/` — Öğrenci, ders, açılan şube, ders kaydı, sınav notları ve kural profili sınıfları
- `AOBS/Services/` — Değerlendirme kuralları, harf ölçeği doğrulama, transkript ve örnek veri servisleri
- `AOBS/Veritabani/` — SQL tablo/örnek veri betikleri ve ADO.NET veritabanı sınıfı (`AkademikDepo`)
- `AOBS/Forms/` — Visual Studio Designer üzerinden düzenlenebilir Windows Forms ekranları
- `docker/` ve `compose.yaml` — SQL Server 2022 konteyneri ve hazır örnek veritabanı kurulumu
- `sunum/` — Bilgisayarda kurulum, demo akışı ve sunum kod örnekleri notları

## Çalıştırma (Hazır Veritabanı ile)

### 1. Docker ile Başlatma (Önerilen)

Bilgisayarda Visual Studio (.NET masaüstü geliştirme + .NET Framework 4.7.2 hedefleme paketi) ve Linux konteyner modunda çalışan Docker Desktop kurulu olmalıdır.

Proje klasöründe PowerShell açıp şu komutu çalıştırın:

```powershell
.\SunumuBaslat.ps1
```

Bu betik ilk çalıştırmada `.env` dosyasında yerel bir parola oluşturur, SQL Server 2022 konteynerini (`127.0.0.1,14333`) başlatır, `AOBS` veritabanı şeması ile örnek verileri yükler, projeyi derler ve uygulamayı açar. Açılan pencerede **Veritabanı bağlantısı → Bağlan** butonuna basmanız yeterlidir.

Konteyneri durdurmak için `docker compose stop`, veritabanını sıfırlayıp temiz örnek veriye dönmek için `docker compose down -v` kullanabilirsiniz.

### 2. Docker Olmadan Başlatma (LocalDB / SQL Express)

Docker olmayan bir bilgisayarda Visual Studio ile gelen SQL Server LocalDB'yi kullanabilirsiniz:

```powershell
.\YerelOrnekVeriYukle.ps1
```

Ardından `AOBS.sln` dosyasını Visual Studio'da açıp **F5** ile çalıştırın ve **Veritabanı bağlantısı → Bağlan** (`(localdb)\MSSQLLocalDB`) seçin.

### 3. Veritabanı Olmadan İnceleme

SQL Server erişimi olmayan bir ortamda ana ekrandaki **Örnek transkripti incele** düğmesiyle bellekteki örnek öğrenci dosyası üzerinden transkript ve final provası incelenebilir.

## Diğer Notlar

- **Hiç yazılım bilmeyen arkadaş için sıfırdan Antigravity + Docker kurulumu, ekran açıklamaları ve sunum metni:** [sunum/Arkadas_Icin_Detayli_Sunum_Rehberi.md](sunum/Arkadas_Icin_Detayli_Sunum_Rehberi.md)
- Ayrıntılı dosya açıklamaları ve hesaplama kuralları için [AOBS-Rehber.md](AOBS-Rehber.md) dosyasına bakabilirsiniz.
- Kısa kurulum özeti ve sunum kod parçaları için [sunum/Kurulum_ve_Demo.md](sunum/Kurulum_ve_Demo.md) ve [sunum/Kod_Ornekleri_ve_Sorular.md](sunum/Kod_Ornekleri_ve_Sorular.md) dosyalarını kullanabilirsiniz.
