# AÖBS Sunum Slayt İçeriği (12 Slayt)

Bu dosya PowerPoint, Google Slides veya Canva sunumuna doğrudan kopyalanabilecek slayt metinlerini, şemaları ve kod örneklerini içerir.

---

## Slayt 1 — Kapak
**Başlık:** Akademik Öğrenci Bilgi Sistemi (AÖBS)  
**Alt Başlık:** Nesne Tabanlı Programlama Dersi Proje Sunumu  
**Teknolojiler:** C# (.NET Framework 4.7.2) · Windows Forms · ADO.NET · Microsoft SQL Server · Docker  
**Konuşma Notu:** Projemizin amacını ve kullandığımız masaüstü + veritabanı teknolojilerini tanıt.

---

## Slayt 2 — Problem ve Çözüm Yaklaşımı
- **Problem:** Öğrenci aynı dersi farklı dönemlerde tekrar alabilir, sınıf arkadaşlarının notları bağıl harfi etkiler, tek bir not değişikliği transkripti ve mezuniyet durumunu değiştirir.
- **Çözüm:** Öğrenci, Ders Kataloğu, Açılan Şube ve Ders Kaydı kavramlarını ilişkisel SQL Server tablolarıyla birbirinden ayırdık; tüm hesaplama mantığını bağımsız C# servis katmanına aldık.
- **Konuşma Notu:** Tek tabloda tutsaydık tekrar edilen derslerin eski dönem verisini kaybederdik.

---

## Slayt 3 — Proje Mimarisi (4 Katmanlı Klasör Yapısı)

```mermaid
flowchart LR
    UI["Forms (Windows Forms Designer)"] --> SVC["Services (İş ve Hesaplama Kuralları)"]
    UI --> DB["Veritabani (ADO.NET / AkademikDepo)"]
    SVC --> MDL["Models (Öğrenci, Ders, Sınav Notları)"]
    DB --> MDL
    DB --> SQL["Microsoft SQL Server (Docker / LocalDB)"]
```

- `Models/`: Veri modelleri ve doğrulama kuralları (`AkademikModeller.cs`)
- `Services/`: Değerlendirme, kural doğrulama, transkript ve örnek dosya servisleri
- `Veritabani/`: SQL şeması (`01_TablolariOlustur.sql`) ve parametreli ADO.NET deposu (`AkademikDepo.cs`)
- `Forms/`: Lacivert–beyaz–açık gri temalı, Designer uyumlu 8 form + ortak `Ekran` yardımcısı

---

## Slayt 4 — Veritabanı Tasarımı (ER Yapısı)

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

- **Not:** `KuralProfili` tablosu değerlendirme ağırlıklarını, barajı, harf ölçeğini ve mezuniyet hedeflerini saklar.

---

## Slayt 5 — NTP Prensibi 1: Kapsülleme (Encapsulation)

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
- Alanlar dışarıdan doğrudan değiştirilemez (`get` salt okunur).
- Geçersiz sınav notu (`< 0` veya `> 100`) nesne oluşturulurken engellenir.

---

## Slayt 6 — NTP Prensibi 2: Soyutlama ve Kalıtım (Abstraction & Inheritance)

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
- `DegerlendirmeKurali` ortak sözleşmeyi belirler; `FinalBarajiKurali` ve `SinifOlcegiKurali` bu sınıftan kalıtım alır.

---

## Slayt 7 — NTP Prensibi 3: Çok Biçimlilik (Polymorphism)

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
- Aynı `kural.Uygula(...)` çağrısı, çalışma zamanında sıradaki nesnenin türüne göre farklı davranış sergiler.

---

## Slayt 8 — Hesaplama Motoru: Bağıl Değerlendirme, DANO & GANO

- **Ağırlıklı Başarı Puanı:** $\text{Başarı} = (\text{Vize} \times w + \text{Final} \times (100 - w)) / 100$
- **Bağıl Değerlendirme:** Tamamlanmış notlardan $\mu$ (ortalama) ve $\sigma$ (standart sapma) hesaplanır, $z = (\text{puan} - \mu) / \sigma$ ile harf atanır.
- **Güvenli Geçiş:** Tam not sayısı azsa veya $\sigma = 0$ ise otomatik **mutlak ölçeğe** geçilir.
- **DANO / GANO:** DANO o dönemin tamamlanan dersleri üzerinden; GANO ise ders tekrarı durumunda her dersin **son tamamlanan denemesi** üzerinden kredi ağırlıklı hesaplanır.

---

## Slayt 9 — Mezuniyet Şartları, Kredi/AKTS ve Final Provası

- **3 Mezuniyet Koşulu:** Kazanılan Yerel Kredi, Kazanılan AKTS ve GANO hedefleri `KuralProfili` üzerinden ayrı ayrı kontrol edilir.
- **Final Provası (What-If):** `DersKaydi.FinalProvaKopyasi(final)` metodu `MemberwiseClone()` ile geçici kopya üretir; gerçek veritabanı kaydını bozmadan sınıf içi bağıl sonucu ve yeni GANO'yu hesaplar.
- **Dışa Aktarma:** UTF-8 Türkçe karakter destekli `.txt` transkript çıktısı.

---

## Slayt 10 — ADO.NET Güvenliği ve Hata Yönetimi

- **Parametreli Sorgular:** Tüm CRUD işlemleri `SqlParameter` ile çalışır (`SQL Injection` korumalı).
- **Eşzamanlılık Kontrolü:** `DersKaydi.Surum` (`rowversion`) sayesinde aynı kayıt iki ekranda çakışmaz.
- **Donmayan Arayüz:** `Ekran.Calistir` tüm form işlemlerini `async/await` + `Task.Run` ile çalıştırır; `SqlException` (2601, 2627, 547) ve doğrulama hatalarını kullanıcı dostu Türkçe uyarıya çevirir.

---

## Slayt 11 — Docker ile Konteynerleştirme ve Taşınabilir Kurulum

- `compose.yaml`: `mcr.microsoft.com/mssql/server:2022-latest` + kalıcı `akademik-veri` volume + otomatik şema & örnek veri (`kurulum` servisi).
- `SunumuBaslat.ps1`: `.env` parolası üretir, Docker SQL Server'ı ayağa kaldırır, projeyi derler ve istemciyi başlatır.
- **Alternatif Hazır Kurulum:** Docker olmayan bilgisayarlar için `YerelOrnekVeriYukle.ps1` (LocalDB / SQL Express).

---

## Slayt 12 — Canlı Demo Özeti ve Teşekkür

1. SQL bağlantısı ve hazır sunum verileri (`OR-001 Ekin Aras`)
2. Öğrenci/Ders/Şube kayıtları ve hata yakalama örnekleri
3. Not girişi (Baraj `FF` ve Bağıl `AA` gerekçeleri)
4. Transkript, Ders Tekrarı (`GANO 3,50`), Final Provası (`AA → FF`, `3,50 → 1,50`) ve Mezuniyet kontrolü

**Sorularınız için teşekkürler!**
