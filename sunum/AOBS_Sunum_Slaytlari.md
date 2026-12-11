# AÖBS Sunum Slayt İçeriği (12 Slayt)

Bu dosyadaki her slaytı PowerPoint, Google Slides veya Canva sunumuna doğrudan kopyalayabilirsin. Altlarındaki **Konuşma İpucu** kısımları, o slayt ekrandayken hocaya hangi cümleyi kuracağını söyler.

---

## Slayt 1 — Kapak
**Başlık:** Akademik Öğrenci Bilgi Sistemi (AÖBS)  
**Alt Başlık:** Nesne Tabanlı Programlama Dersi Proje Sunumu  
**Kullanılan Teknolojiler:** C# (.NET Framework 4.7.2) · Windows Forms · ADO.NET · Microsoft SQL Server · Docker  
> **Konuşma İpucu:** *"Hocam merhaba, bugün C# Windows Forms ve SQL Server kullanarak geliştirdiğimiz Akademik Öğrenci Bilgi Sistemi projemizi sunacağım."*

---

## Slayt 2 — Çözdüğümüz Problem ve Tasarım Kararımız
- **Problem:** Bir öğrenci aynı dersi farklı dönemlerde tekrar alabilir; sınıf arkadaşlarının notları öğrencinin bağıl harfini etkiler; tek bir not değişikliği hem DANO/GANO'yu hem de mezuniyet durumunu değiştirir.
- **Çözümümüz:** Öğrenci, Ders Kataloğu, Açılan Şube ve Ders Kaydı kavramlarını ayrı SQL tablolarında tuttuk; bütün hesaplama motorunu arayüzden bağımsız C# servis katmanına aldık.
> **Konuşma İpucu:** *"Eğer notları doğrudan öğrenci tablosunda tutsaydık, dersi ikinci kez aldığında ilk dönemdeki başarısız kaydını kaybederdik. Bu yüzden şube ve kayıt yapısını ayırdık."*

---

## Slayt 3 — Proje Mimarisi (4 Katmanlı Düzen)

```mermaid
flowchart LR
    UI["Forms (Windows Forms Designer)"] --> SVC["Services (İş ve Hesaplama Kuralları)"]
    UI --> DB["Veritabani (ADO.NET / AkademikDepo)"]
    SVC --> MDL["Models (Öğrenci, Ders, Sınav Notları)"]
    DB --> MDL
    DB --> SQL["Microsoft SQL Server (Docker / LocalDB)"]
```

- `Models/` → Veri taşıyan sınıflar ve doğrulama kuralları
- `Services/` → Değerlendirme motoru, kural doğrulama ve transkript hesabı
- `Veritabani/` → SQL şeması (`01_TablolariOlustur.sql`) ve ADO.NET deposu (`AkademikDepo.cs`)
- `Forms/` → Lacivert–beyaz–açık gri temalı, Designer uyumlu 8 form + ortak `Ekran` yardımcısı
> **Konuşma İpucu:** *"Kod tekrarını önlemek ve bakımı kolaylaştırmak için arayüzü, iş kurallarını ve SQL katmanını birbirinden ayırdık."*

---

## Slayt 4 — İlişkisel Veritabanı Şeması

```mermaid
erDiagram
    Ogrenci ||--o{ DersKaydi : "kayıt olur"
    Ders ||--o{ AcilanDers : "dönemde açılır"
    AcilanDers ||--o{ DersKaydi : "şubeye katılır"
    Ogrenci {
        int Id PK
        nvarchar Numara UK
        nvarchar AdSoyad
        nvarchar Program
    }
    Ders {
        int Id PK
        nvarchar Kod UK
        nvarchar Ad
        decimal Kredi
        decimal Akts
    }
    AcilanDers {
        int Id PK
        int DersId FK
        int Yil
        int Donem
        nvarchar Sube
    }
    DersKaydi {
        int Id PK
        int OgrenciId FK
        int AcilanId FK
        decimal Vize
        decimal Final
        rowversion Surum
    }
```

- `KuralProfili` tablosu ağırlıkları, barajı, harf ölçeğini ve mezuniyet hedeflerini tutar.
> **Konuşma İpucu:** *"Aynı öğrenci aynı döneme aynı dersi iki kez ekleyemesin diye `UNIQUE` kısıtlaması, çakışmaları önlemek için de `rowversion` kullandık."*

---

## Slayt 5 — NTP İlkesi 1: Kapsülleme (Encapsulation)

```csharp
public sealed class SinavNotlari
{
    public decimal? Vize { get; }
    public decimal? Final { get; }

    public SinavNotlari(decimal? vize, decimal? final)
    {
        if (vize < 0 || vize > 100 || final < 0 || final > 100)
            throw new ArgumentException("Sınav notları 0 ile 100 arasında olmalı.");
        Vize = vize;
        Final = final;
    }
}
```
- Notlar dışarıdan doğrudan değiştirilemez (`get` salt okunur).
- Geçersiz not (`< 0` veya `> 100`) nesne oluşturulurken engellenir.
- `decimal?` ile boş bırakılan sınav ile `0` alınan sınav birbirinden ayrılır.
> **Konuşma İpucu:** *"Hiçbir form veya sınıf gidip `not.Final = 150` atayamaz; geçersiz veri daha model katmanında durdurulur."*

---

## Slayt 6 — NTP İlkesi 2: Soyutlama ve Kalıtım (Abstraction & Inheritance)

```csharp
public abstract class DegerlendirmeKurali
{
    public abstract void Uygula(NotSonucu sonuc, KuralProfili profil);
}

public sealed class FinalBarajiKurali : DegerlendirmeKurali
{
    public override void Uygula(NotSonucu sonuc, KuralProfili profil)
    {
        if (sonuc.Kayit.Notlar.Final < profil.FinalBaraji)
        {
            sonuc.Basamak = profil.Basamaklar.Last();
            sonuc.Gerekce = $"Final {sonuc.Kayit.Notlar.Final:0.##} < baraj {profil.FinalBaraji:0.##}";
        }
    }
}
```
- `DegerlendirmeKurali` soyut sınıfı kurallar için ortak sözleşmeyi belirler.
- `FinalBarajiKurali` ve `SinifOlcegiKurali` bu sınıftan kalıtım alır; tüm formlar `Form` sınıfından türer.
> **Konuşma İpucu:** *"Soyut sınıf bize her kuralın aynı `Uygula` imzasına sahip olacağını garanti ediyor."*

---

## Slayt 7 — NTP İlkesi 3: Çok Biçimlilik (Polymorphism)

```csharp
DegerlendirmeKurali[] kurallar =
{
    new FinalBarajiKurali(),
    new SinifOlcegiKurali(tamamlanan)
};

foreach (var kural in kurallar)
{
    kural.Uygula(sonuc, profil);
    if (sonuc.Tamam) break;
}
```
- Farklı kural nesneleri ortak `DegerlendirmeKurali[]` dizisinde tutulur.
- Tek bir `kural.Uygula(...)` çağrısı, çalışma zamanında sıradaki nesnenin kendi kuralını işletir.
> **Konuşma İpucu:** *"Yarın devam zorunluluğu gibi üçüncü bir kural eklemek istesek mevcut yapıyı bozmadan yeni bir alt sınıf ekleyip diziye koymamız yeter."*

---

## Slayt 8 — Hesaplama Motoru: Bağıl Değerlendirme, DANO & GANO

- **Ağırlıklı Başarı Puanı:** $\text{Başarı} = (\text{Vize} \times w + \text{Final} \times (100 - w)) / 100$
- **Bağıl Değerlendirme:** Tamamlanmış notlardan sınıf ortalaması ($\mu$) ve standart sapma ($\sigma$) hesaplanır, $z = (\text{puan} - \mu) / \sigma$ ile harf belirlenir.
- **Güvenli Geçiş:** Sınıfta yeterli tam not yoksa veya $\sigma = 0$ ise sıfıra bölme hatası olmaması için otomatik **mutlak ölçeğe** geçilir.
- **DANO / GANO:** DANO o dönemin tamamlanan derslerinden; GANO ise tekrar edilen derslerde yalnızca **son tamamlanan denemeden** kredi ağırlıklı hesaplanır.
> **Konuşma İpucu:** *"Hesaplanan her harfin yanında neden o harfin geldiğini anlatan şeffaf bir gerekçe metni üretiyoruz."*

---

## Slayt 9 — Mezuniyet Kontrolü, Kredi/AKTS ve Final Provası

- **3 Mezuniyet Koşulu:** Kazanılan Yerel Kredi, Kazanılan AKTS ve GANO hedefleri `KuralProfili` üzerinden ayrı ayrı denetlenir.
- **Final Provası (What-If Analizi):** `FinalProvaKopyasi(final)` metodu `MemberwiseClone()` ile geçici kopya üretir; gerçek veritabanı kaydını bozmadan sınıfla birlikte yeni harfi ve GANO'yu simüle eder.
- **Transkript Dışa Aktarma:** Türkçe karakter uyumlu UTF-8 `.txt` transkript çıktısı.
> **Konuşma İpucu:** *"Öğrenci transkript ekranında kendi notunu bozmadan 'Acaba finalden 40 alsaydım ortalamam kaça düşerdi?' diye prova yapabiliyor."*

---

## Slayt 10 — ADO.NET Güvenliği, Kararlılık ve Hata Yönetimi

- **SQL Injection Koruması:** Tüm sorgular `SqlParameter` ile parametreli çalışır.
- **Eşzamanlılık Kontrolü:** `DersKaydi.Surum` (`rowversion`) aynı kaydın iki ekrandan birbirini ezmesini önler.
- **Ortak Hata ve Donmama Yönetimi:** `Ekran.Calistir` tüm veritabanı işlerini `async/await` + `Task.Run` ile çalıştırır; `SqlException` (2601, 2627, 547) ve doğrulama hatalarını anlaşılır Türkçe mesajlara çevirir.
> **Konuşma İpucu:** *"Hata yönetimini tek merkezde topladığımız için 8 formun hiçbirinde kod tekrarı yapmadık."*

---

## Slayt 11 — Docker ile Konteynerleştirme ve Taşınabilir Kurulum

- **`compose.yaml`:** `mcr.microsoft.com/mssql/server:2022-latest` + kalıcı `akademik-veri` volume + otomatik şema & örnek veri (`kurulum` servisi).
- **`SunumuBaslat.ps1`:** `.env` parolası üretir, Docker SQL Server'ı ayağa kaldırır, projeyi derler ve masaüstü uygulamasını başlatır.
- **Alternatif Hazır Kurulum:** Docker olmayan bilgisayarlar için `YerelOrnekVeriYukle.ps1` (LocalDB / SQL Express) ve veritabanısız **Örnek transkripti incele** modu.
> **Konuşma İpucu:** *"Projeyi başka bir bilgisayara taşıdığımızda saatlerce SQL Server kurmak yerine tek komutla hazır veritabanını ayağa kaldırabiliyoruz."*

---

## Slayt 12 — Canlı Demo Akışı ve Teşekkür

1. Hazır veritabanına tek tıkla bağlanma (`OR-001 Ekin Aras`)
2. Öğrenci/Ders/Şube işlemleri ve hata yakalama örnekleri (`120` not ve mükerrer kayıt)
3. Not defterinde Final Barajı (`FF`) ve Bağıl Değerlendirme (`AA`, $z=1{,}33$)
4. Transkript (`GANO 3,50`), Final Provası (`AA → FF`, `3,50 → 1,50`) ve Mezuniyet kontrolü

**Dinlediğiniz için teşekkürler — şimdi canlı demoya geçelim!**
