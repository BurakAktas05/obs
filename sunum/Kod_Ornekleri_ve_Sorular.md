# Sunum İçin Kod Örnekleri ve Olası Sorular

Sunum sırasında ekranda veya slaytta gösterebileceğiniz temel kod parçaları ve kısa açıklamaları aşağıdadır.

## 1. Sınıf, Özellik ve `ToString()` (`AOBS/Models/AkademikModeller.cs`)

```csharp
public sealed class Ogrenci
{
    public int Id { get; set; }
    public string Numara { get; set; }
    public string AdSoyad { get; set; }
    public string Program { get; set; }

    public override string ToString() => Numara + " · " + AdSoyad;
}
```
- Öğrenci, ders ve şube bilgileri ayrı sınıflarda tutulur. `ToString()` metodu `override` edildiği için `ComboBox` içinde doğrudan `"OR-001 · Ekin Aras"` şeklinde görünür.

## 2. Kapsülleme (`AOBS/Models/AkademikModeller.cs`)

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

    public decimal? Agirlikli(decimal vizeYuzdesi) =>
        (Vize * vizeYuzdesi + Final * (100 - vizeYuzdesi)) / 100;
}
```
- `Vize` ve `Final` dışarıdan doğrudan değiştirilemez (`get` salt okunur).
- Kurucu metotta `0–100` kontrolü yapılır; geçersiz notla nesne oluşturulamaz.
- `decimal?` (nullable) kullanımı sayesinde boş bırakılan sınav (`null`) ile sınava girip `0` alınan sınav karışmaz.

## 3. Soyutlama, Kalıtım ve Çok Biçimlilik (`AOBS/Services/DegerlendirmeServisi.cs`)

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

```csharp
DegerlendirmeKurali[] kurallar =
{
    new FinalBarajiKurali(),
    new SinifOlcegiKurali(tamamlanan)
};

foreach (var sonuc in sinif)
{
    sonuc.Gerekce = profil == null ? "Kural profili bekleniyor" : "Sınav notu bekleniyor";
    if (sonuc.Basari.HasValue)
        foreach (var kural in kurallar)
        {
            kural.Uygula(sonuc, profil);
            if (sonuc.Tamam)
                break;
        }
    sonuclar.Add(sonuc);
}
```
- **Soyutlama:** `DegerlendirmeKurali` soyut sınıfı ortak `Uygula` şablonunu belirler.
- **Kalıtım:** `FinalBarajiKurali` ve `SinifOlcegiKurali` bu sınıftan türer (ayrıca formlar `Form` sınıfından türer).
- **Çok Biçimlilik:** `DegerlendirmeKurali[]` dizisi içindeki her kurala aynı `kural.Uygula(...)` çağrısı yapılır; çalışma zamanında ilgili alt sınıfın kodu çalışır.

## 4. Bağıl Değerlendirme ve Tekrar Ders (`DegerlendirmeServisi.cs`, `TranskriptServisi.cs`)

```csharp
decimal z = (puan - ortalama) / sapma;
sonuc.Basamak = profil.Basamaklar.FirstOrDefault(b => z >= b.Bagil) ?? profil.Basamaklar.Last();
```
- Tam notlu sınıf sayısı `EnAzKisi`'den küçükse veya standart sapma `0` ise sıfıra bölme olmaması için mutlak ölçeğe geçilir.
- `TranskriptServisi.Olustur` içinde `GroupBy(s => s.Kayit.DersId).Select(g => g.Last())` kullanılarak ders tekrarında GANO ve kazanılan kredi için sadece son tamamlanan deneme alınır.

## 5. Parametreli ADO.NET Sorgusu ve Hata Yönetimi (`AkademikDepo.cs`, `Ekran.cs`)

```csharp
public void NotKaydet(DersKaydi k, SinavNotlari notlar) =>
    Yaz("UPDATE dbo.DersKaydi SET Vize=@v,Final=@f WHERE Id=@id AND Surum=@s",
        P("@v", notlar.Vize), P("@f", notlar.Final), P("@id", k.Id), P("@s", k.Surum));
```
- Tüm SQL sorguları `SqlParameter` ile çalışır (`SQL Injection` koruması).
- `Surum` (`rowversion`) aynı kaydın iki ekrandan birbirini ezmesini önler.
- `Ekran.Calistir` tüm form işlemlerini `async/await` ile çalıştırır; `SqlException` (2601/2627 mükerrer kayıt, 547 ilişkili kayıt) ve doğrulama hatalarını kullanıcıya Türkçe mesaj olarak gösterir.

## 6. Olası Sorular ve Kısa Cevaplar

- **Boş finalle `0` girilen finalin farkı ne?** Boşsa `decimal?` değeri `null` olur, hesaplanmaz ve bekleyen ders sayılır. `0` ise girilmiş nottur, barajdan FF alır ve ortalamaya girer.
- **Tek öğrencinin transkriptinde neden sınıf arkadaşları da okunuyor?** Bağıl değerlendirmede z puanı sınıf ortalaması ve standart sapmasına bağlı olduğu için şubedeki diğer öğrencilerle birlikte hesaplanır.
- **Final barajından kalan öğrenci sınıf ortalamasına dahil mi?** Evet, sınıf istatistiğine katılır; kendi harfi belirlenirken önce baraj kuralı çalıştığı için FF alır.
- **Final provası gerçek veriyi değiştiriyor mu?** Hayır, `DersKaydi.FinalProvaKopyasi` seçilen satırın geçici bir kopyasını oluşturup hesaplamayı onun üzerinde yapar.
- **Formlar Designer ile düzenlenebiliyor mu?** Evet, her form `.cs` ve `.Designer.cs` parçalarından oluşur ve Visual Studio Designer'da açılır.
