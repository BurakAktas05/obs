# AÖBS | Akademik Öğrenci Bilgi Sistemi

Selam! Bu proje **C# (.NET Framework 4.7.2)** ve **Windows Forms** kullanılarak geliştirilmiş, arka planda **Microsoft SQL Server (ADO.NET)** ile konuşan tam teşekküllü bir **Akademik Öğrenci Bilgi Sistemi (AÖBS)** masaüstü uygulamasıdır.

Amacımız sadece "ekranı açılan" bir uygulama yapmak değil; kodu okuyan herkesin mantığını rahatça kavrayabildiği, **Nesne Tabanlı Programlama (NTP / OOP)** ilkelerini gerçek senaryolarla uygulayan, hazır veritabanıyla tek tıkla ayağa kalkan ve sunuma tamamen hazır bir proje ortaya koymaktır.

> **Sunum Öncesi Küçük İpucu:** Hocaya sunuma çıkmadan önce deneme yaparken değiştirdiğin test verilerini sıfırlamayı (`docker compose down -v` veya `YerelOrnekVeriYukle.ps1`), geçici deneme dosyalarını temizlemeyi ve kendi anlatımına göre koddaki yorumları gözden geçirmeyi unutma. Her satırın mantığını kendi cümlelerinle anlatabildiğinde sunum çok rahat geçecektir!

---

## Nereden Başlamalısın? (`sunum/` Klasörü)

Projeye ilk defa bakıyorsan ve "hiç kod yazmadan bunu kendi bilgisayarımda çalıştırıp sunuma hazırlanayım" diyorsan, senin için `sunum/` klasöründe 4 adım adım rehber hazırladık:

1. [**1. Kendi Bilgisayarında Kurulum ve Çalıştırma Rehberi**](sunum/01_Kendi_Bilgisayarinda_Kurulum.md)  
   Projeyi GitHub'dan indirmekten başlayıp Docker veya LocalDB ile hazır veritabanını ayağa kaldırmaya kadar her adımı sıfırdan anlatır.
2. [**2. Sunum Akışı ve Canlı Demo Senaryosu**](sunum/02_Sunum_Akisi_ve_Canli_Demo.md)  
   Değerlendirme kriterlerine (%40 Tasarım ve Kod Kalitesi, %30 Fonksiyonellik ve Hata Yönetimi, %30 Sunum ve Demo) göre dakika dakika neyi tıklayıp neyi söyleyeceğini gösterir.
3. [**3. Kod Parçaları, NTP (OOP) Anlatımı ve Hoca Soru–Cevap**](sunum/03_Kod_Parcalari_ve_NTP_Anlatimi.md)  
   W3Schools C# seviyesinde sade anlatımlarla projenin kalbindeki kod parçalarını tek tek açıklar ve hocadan gelebilecek zor sorulara hazır cevaplar verir.
4. [**4. Hazır Sunum Slayt İçeriği (12 Slayt)**](sunum/AOBS_Sunum_Slaytlari.md)  
   PowerPoint veya Google Slides'a doğrudan kopyalayabileceğin slayt metinleri, mimari/veritabanı diyagramları ve konuşma notlarını içerir.
5. [**AÖBS Teknik Dosya Haritası ve Hesaplama Özeti**](AOBS-Rehber.md)  
   Hangi dosyanın ne iş yaptığını ve not hesaplama formüllerinin mantığını özetler.

---

## Hazır Veritabanı ile 3 Farklı Çalıştırma Yöntemi

Sunum gününde veya çalışırken bilgisayarına göre en uygun yolu seçebilirsin:

### Yöntem 1: Docker Desktop ile Tek Komut (Önerilen)
Bilgisayarında **Visual Studio** (`.NET masaüstü geliştirme` + `.NET Framework 4.7.2 hedefleme paketi`) ve **Docker Desktop** (Linux containers modunda açık) varsa tek komut yeterlidir:

```powershell
.\SunumuBaslat.ps1
```

Bu betik arka planda senin yerine her şeyi halleder:
- İlk seferde `.env` dosyasını oluşturup güvenli bir veritabanı parolası üretir (`.gitignore` sayesinde GitHub'a yüklenmez).
- `compose.yaml` ile **SQL Server 2022** konteynerini (`127.0.0.1,14333`) başlatır.
- `docker/kur.sql` ve `docker/ornek.sql` ile `AOBS` veritabanını, tabloları ve hazır sunum verilerini yükler.
- Projeyi derler ve masaüstü uygulamasını açar.

Açılan ekranda **Veritabanı bağlantısı → Bağlan** dediğinde hazır veriler doğrudan karşına gelir.  
Konteyneri durdurmak için `docker compose stop`, verileri ilk haline sıfırlamak için `docker compose down -v` yazabilirsin.

### Yöntem 2: Docker Olmadan (Visual Studio LocalDB ile Hazır DB)
Okul bilgisayarında veya kendi bilgisayarında Docker yoksa Visual Studio ile hazır gelen **LocalDB**'yi kullanabilirsin:

```powershell
.\YerelOrnekVeriYukle.ps1
```
*(SQL Express kullanıyorsan: `.\YerelOrnekVeriYukle.ps1 -Sunucu ".\SQLEXPRESS"`)*

Ardından `AOBS.sln` dosyasını Visual Studio'da aç, **F5**'e bas ve **Veritabanı bağlantısı → Bağlan** tıkla. Tüm örnek öğrenciler, dersler, şubeler ve notlar hazır gelir!

### Yöntem 3: Veritabanı Olmadan Acil/Çevrimdışı Sunum
SQL Server bağlantısı kuramadığın bir bilgisayarda ana ekrandaki **Örnek transkripti incele** düğmesine basabilirsin. Uygulama bellek üzerindeki örnek öğrenci dosyasını açar ve gerçek hesaplama servislerini kullanarak tüm transkript, harf notu gerekçesi ve final provası özelliklerini gösterir.

---

## Projede Yer Alan 10 Temel Özellik

| # | Özellik | Kısaca Ne Yapar? | İlgili Dosyalar |
|---|---|---|---|
| 1 | **Öğrenci kayıt ve yönetimi** | Öğrenci ekler, düzenler, siler ve arama kutusuyla anlık filtreler. | `Ogrenci`, `OgrenciFormu`, `AkademikDepo` |
| 2 | **Ders kayıt ve yönetimi** | Ders kataloğu oluşturur; dönem/yıl bazlı şube açıp öğrenci kaydeder. | `Ders`, `AcilanDers`, `DersFormu`, `DersKayitFormu` |
| 3 | **Vize–final not girişi** | 0–100 arası notları alır; boş (`null`) ve `0` notu ayırır, çakışmayı önler. | `SinavNotlari`, `NotGirisFormu` |
| 4 | **Ağırlıklı başarı notu** | Profildeki vize/final yüzdelerine göre başarı puanını hesaplar. | `SinavNotlari.Agirlikli` |
| 5 | **Bağıl değerlendirme** | Sınıf ortalaması, standart sapma ($\sigma$) ve $z$ puanıyla harf verir. | `SinifOlcegiKurali`, `DegerlendirmeServisi` |
| 6 | **Harf notu ve final barajı** | Final barajı altındaysa otomatik son harfi (FF) atar, gerekçesini yazar. | `FinalBarajiKurali`, `KuralServisi`, `KuralFormu` |
| 7 | **Transkript oluşturma** | Dersleri dönemlere ayırır, final provası yapar ve `.txt` olarak dışa aktarır. | `TranskriptServisi`, `TranskriptFormu` |
| 8 | **DANO ve GANO hesabı** | Dönem ortalamasını ve ders tekrarını dikkate alarak genel ortalamayı bulur. | `TranskriptServisi.Olustur` |
| 9 | **Mezuniyet şartları denetimi** | Kazanılan kredi, AKTS ve GANO hedeflerini ayrı ayrı denetler. | `Transkript.KosullarSaglandi` |
| 10 | **Yerel kredi ve AKTS kontrolü** | Pozitif kredi/AKTS zorunluluğu ve tekrar derslerde kredinin 1 kez sayılması. | `Ders`, `Transkript`, `01_TablolariOlustur.sql` |

---

## Mimari ve NTP (OOP) Prensipleri Nasıl Uygulandı?

Kodlarımız okunabilirliği artırmak ve sorumlulukları karıştırmamak için 4 ana klasöre ayrıldı:

- **`Models/`** — Veriyi taşıyan sınıflar (`Ogrenci`, `Ders`, `AcilanDers`, `SinavNotlari`, `DersKaydi`, `KuralProfili`).
- **`Services/`** — İş kuralları ve matematiksel hesaplar (`DegerlendirmeServisi`, `TranskriptServisi`, `KuralServisi`).
- **`Veritabani/`** — SQL şeması ve ADO.NET veritabanı işlemleri (`01_TablolariOlustur.sql`, `02_OrnekVeri.sql`, `AkademikDepo.cs`).
- **`Forms/`** — Visual Studio Designer ile düzenlenebilen, lacivert–beyaz–açık gri temalı 8 ekran ve ortak `Ekran` yardımcısı.

**4 Temel OOP İlkesi Tek Bakışta:**
1. **Kapsülleme (Encapsulation):** `SinavNotlari` sınıfında vize ve final dışarıdan değiştirilemez (`get` salt okunur), kurucu metotta `0–100` kontrolünden geçer. Modellerde alanlar `{ get; set; }` özellikleriyle korunur.
2. **Soyutlama (Abstraction):** `DegerlendirmeKurali` soyut (`abstract`) sınıfı tüm kuralların sahip olması gereken ortak `Uygula(...)` şablonunu tanımlar.
3. **Kalıtım (Inheritance):** `FinalBarajiKurali` ve `SinifOlcegiKurali` sınıfları `DegerlendirmeKurali` sınıfından türer. Ayrıca tüm ekranlarımız Windows'un `Form` sınıfından miras alır.
4. **Çok Biçimlilik (Polymorphism):** `DegerlendirmeServisi` farklı kural nesnelerini aynı `DegerlendirmeKurali[]` dizisinde tutar ve `kural.Uygula(...)` çağrısı çalışma zamanında sıradaki nesnenin kendi kuralını çalıştırır.
