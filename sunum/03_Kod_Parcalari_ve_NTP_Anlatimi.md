# 3. Kod Parçaları, NTP (OOP) Anlatımı ve Hoca Soru–Cevap Rehberi

Bu dosya, sunumu yapacak arkadaşın **her satır kodu W3Schools C# seviyesinde sade ve doğru** şekilde açıklayabilmesi için hazırlanmıştır. Aşağıdaki kod blokları doğrudan projenin gerçek kaynak dosyalarından alınmıştır ve slaytlarına birebir koyabilirsin.

---

## 1. Sınıf ve Nesne (Class & Object) + `override ToString()`

**Nerede?** `AOBS/Models/AkademikModeller.cs`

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

**Sunumda nasıl anlatırsın?**
> "Öğrenci, Ders, Şube gibi varlıkları ayrı modeller olarak tanımladık. `ComboBox` içinde öğrenci nesnesi listelendiğinde ekranda sınıf adı yerine `'OR-001 · Ekin Aras'` yazması için `object` sınıfından gelen `ToString()` metodunu `override` ettik."

---

## 2. Kapsülleme (Encapsulation)

**Nerede?** `AOBS/Models/AkademikModeller.cs` (`SinavNotlari` sınıfı)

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

    // Bir sınav eksikse nullable aritmetik sonucu da boş bırakır.
    public decimal? Agirlikli(decimal vizeYuzdesi) =>
        (Vize * vizeYuzdesi + Final * (100 - vizeYuzdesi)) / 100;
}
```

**Sunumda nasıl anlatırsın?**
> "Kapsüllemede amaç veriyi dışarıdan gelebilecek geçersiz değerlere karşı korumaktır. `SinavNotlari` sınıfında `Vize` ve `Final` sadece okunabilir (`get`) özelliklerdir, dışarıdan `not.Final = 250` yazılamaz. Değerler yalnızca kurucu metotta (`constructor`) 0–100 kontrolünden geçtikten sonra atanır. Ayrıca `decimal?` (nullable) kullandık; çünkü hiç girilmemiş boş sınav ile `0` girilmiş sınav farklı şeylerdir."

**Ek bilgi:** Modellerimizdeki diğer tüm sınıflarda (`DersKaydi`, `HarfBasamagi`, `KuralProfili`, `NotSonucu`, `Transkript`) alanlar doğrudan açık `field` olarak değil, C# `get; set;` özellikleri (`property`) olarak tanımlanmıştır.

---

## 3. Soyutlama (Abstraction) ve Kalıtım (Inheritance)

**Nerede?** `AOBS/Services/DegerlendirmeServisi.cs`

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

**Sunumda nasıl anlatırsın?**
> "`DegerlendirmeKurali` soyut (`abstract`) bir temel sınıftır; tek başına `new` ile nesnesi oluşturulamaz. Sadece bütün değerlendirme kurallarının `Uygula` adında bir metoda sahip olması gerektiğini zorunlu kılar. `FinalBarajiKurali` ve `SinifOlcegiKurali` bu soyut sınıftan kalıtım (`:`) alır ve `override` ile kendi kurallarını uygular. Ayrıca tüm formlarımız da Windows Forms'un `Form` sınıfından kalıtım alır (`AnaForm : Form`)."

---

## 4. Çok Biçimlilik (Polymorphism)

**Nerede?** `AOBS/Services/DegerlendirmeServisi.cs` (`Hesapla` metodu)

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
    {
        foreach (var kural in kurallar)
        {
            kural.Uygula(sonuc, profil);
            if (sonuc.Tamam)
                break;
        }
    }
    sonuclar.Add(sonuc);
}
```

**Sunumda nasıl anlatırsın?**
> "Farklı türdeki kural nesnelerini (`FinalBarajiKurali` ve `SinifOlcegiKurali`) aynı üst sınıf türü olan `DegerlendirmeKurali[]` dizisinde topladık. Döngü içinde hepsine aynı `kural.Uygula(sonuc, profil)` çağrısını yapıyoruz. Çalışma zamanında sıradaki nesne baraj kuralıysa baraj kontrolü, sınıf ölçeğiyse bağıl/mutlak harf hesabı çalışıyor. Eğer baraj kuralı öğrenciyi FF bıraktıysa `sonuc.Tamam` `true` oluyor ve `break` ile ikinci kurala geçmeden döngü duruyor."

---

## 5. Bağıl Değerlendirme ve Mutlak Ölçeğe Güvenli Geçiş

**Nerede?** `AOBS/Services/DegerlendirmeServisi.cs` (`SinifOlcegiKurali`)

```csharp
public override void Uygula(NotSonucu sonuc, KuralProfili profil)
{
    decimal puan = sonuc.Basari.Value;
    if (kisi < profil.EnAzKisi || sapma == 0)
    {
        sonuc.Basamak = profil.Basamaklar.First(b => puan >= b.Mutlak);
        sonuc.Gerekce = kisi < profil.EnAzKisi
            ? $"Mutlak ölçek · {kisi}/{profil.EnAzKisi} tamamlanmış not"
            : "Mutlak ölçek · sınıf sapması sıfır";
        return;
    }

    decimal z = (puan - ortalama) / sapma;
    sonuc.Basamak = profil.Basamaklar.FirstOrDefault(b => z >= b.Bagil)
        ?? profil.Basamaklar.Last();
    sonuc.Gerekce = $"Bağıl · n={kisi}, ort={ortalama:0.##}, σ={sapma:0.##}, z={z:0.##}";
}
```

**Sunumda nasıl anlatırsın?**
> "Bağıl değerlendirme için önce sınıftaki tamamlanmış notların ortalamasını ve standart sapmasını ($\sigma$) alıyoruz. Sınıftaki öğrenci sayısı `EnAzKisi` sınırının altındaysa veya herkes aynı notu aldığı için standart sapma `0` ise sıfıra bölme hatası oluşmaması için sistem otomatik olarak mutlak ölçeğe geçiyor. Aksi halde $z = (\text{puan} - \text{ortalama}) / \sigma$ formülüyle harf belirleniyor ve gerekçesi kullanıcıya yazdırılıyor."

---

## 6. Ders Tekrarı, DANO, GANO ve Mezuniyet Denetimi

**Nerede?** `AOBS/Services/TranskriptServisi.cs`

```csharp
var dersler = DegerlendirmeServisi.Hesapla(siniflar, profil)
    .Where(s => s.Kayit.OgrenciId == ogrenci)
    .OrderBy(s => DonemSirasi(s.Kayit))
    .ThenBy(s => s.Kayit.Kod)
    .ToList();

var sonDenemeler = dersler.Where(s => s.Tamam)
    .GroupBy(s => s.Kayit.DersId)
    .Select(g => g.Last())
    .ToList();

var gecilen = profil == null
    ? new List<NotSonucu>()
    : sonDenemeler.Where(s => s.Basamak.Katsayi >= profil.GecmeKatsayisi).ToList();
```

**Sunumda nasıl anlatırsın?**
> "Dönem ortalaması (DANO) o dönemdeki tamamlanmış tüm derslerden hesaplanır. Genel ortalamada (GANO) ise bir öğrenci aynı dersi birden fazla kez aldıysa sadece `GroupBy(DersId).Select(g => g.Last())` ile **son tamamlanmış denemeyi** alıyoruz. Kazanılan kredi ve AKTS için ise bu son denemelerden geçme katsayısını sağlayanları topluyoruz. Böylece aynı dersi iki kez alan öğrencinin kredisi iki kez sayılmıyor."

---

## 7. ADO.NET Parametreli Sorgu ve Satır Sürümü (`rowversion`)

**Nerede?** `AOBS/Veritabani/AkademikDepo.cs`

```csharp
private void Yaz(string sql, params SqlParameter[] alanlar)
{
    using var baglanti = BaglantiAc();
    using var komut = new SqlCommand(sql, baglanti);
    komut.Parameters.AddRange(alanlar);
    if (komut.ExecuteNonQuery() == 0)
        throw new InvalidOperationException("Kayıt değişmiş, kullanımda veya artık mevcut değil. Listeyi yenileyin.");
}

// Satır sürümü son okumadan beri değişmişse güncelleme yapılmaz.
public void NotKaydet(DersKaydi k, SinavNotlari notlar) =>
    Yaz("UPDATE dbo.DersKaydi SET Vize=@v,Final=@f WHERE Id=@id AND Surum=@s",
        P("@v", notlar.Vize), P("@f", notlar.Final), P("@id", k.Id), P("@s", k.Surum));
```

**Sunumda nasıl anlatırsın?**
> "SQL sorgularında string birleştirme yapmadık, her yerde `SqlParameter` (`@v`, `@f`, `@id`) kullandık. Bu hem SQL Injection açıklarını önler hem de Türkçe karakter/ondalık sorunlarını engeller. Ayrıca `DersKaydi` tablosunda SQL Server'ın `rowversion` sütununu (`Surum`) tuttuk; iki pencereden aynı öğrencinin notu aynı anda değiştirilmeye çalışılırsa eski sürümü gönderen işlem `0` satır etkiler ve kullanıcıyı veriyi yenilemesi için uyarır."

---

## 8. Hata Yönetimi ve Arayüz Kararlılığı

**Nerede?** `AOBS/Forms/Ekran.cs`

```csharp
public static async Task Calistir(Form form, Func<Task> islem)
{
    if (!form.Enabled) return;
    form.Enabled = false;
    form.UseWaitCursor = true;
    try
    {
        await islem();
    }
    catch (Exception hata)
    {
        var sql = hata as SqlException;
        string mesaj = hata.Message;
        if (sql != null)
        {
            if (sql.Number == 2601 || sql.Number == 2627)
                mesaj = "Bu numara, kod, şube veya dönem kaydı zaten var.";
            else if (sql.Number == 547)
                mesaj = "Bu işlem ilişkili kayıtları veya veri kurallarını etkiliyor. Önce kayıtları kontrol edin.";
            else
                mesaj = "SQL Server işlemi tamamlanamadı...\n\n" + sql.Message;
        }
        MessageBox.Show(form, mesaj, "AÖBS · İşlem bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    finally
    {
        if (!form.IsDisposed)
        {
            form.UseWaitCursor = false;
            form.Enabled = true;
        }
    }
}
```

**Sunumda nasıl anlatırsın?**
> "Tüm formlar bu ortak `Ekran.Calistir` metodunu kullanır; böylece her formda aynı `try-catch` kodunu tekrarlamadık. Veritabanı işlemleri `Task.Run` ile arka planda çalışırken arayüz donmaz, çift tıklamalar engellenir, `finally` bloğuyla da hata olsa bile form tekrar kullanılabilir hale döner. SQL Server hata numaralarını (2601/2627 mükerrer kayıt, 547 ilişkili kayıt) yakalayıp kullanıcıya anlaşılır Türkçe mesaj gösteriyoruz."

---

## 9. Hocadan Gelebilecek Olası Sorular ve Net Cevaplar

| Hoca Sorusu | Net ve Doğru Cevap |
|---|---|
| **Veritabanı olmadan neden `Örnek transkripti incele` çalışıyor?** | İş kurallarını (`DegerlendirmeServisi`, `TranskriptServisi`) formlardan ve SQL'den ayırdık. `OrnekDosyaServisi` sadece bellekte sahte kayıt listesi üretir, ama hesaplamayı birebir aynı servis sınıfları yapar. |
| **Boş bırakılan final ile `0` girilen final arasındaki fark nedir?** | `SinavNotlari` içinde `decimal?` (nullable) kullanıyoruz. Boşsa `null` olur, ağırlıklı puan `null` kalır ve ders bekleyen ders sayılır. `0` girilirse sınava girilip 0 alınmış kabul edilir, barajdan FF olur ve ortalamaya girer. |
| **Neden tek bir öğrencinin transkriptini açarken şubedeki diğer öğrencileri de çekiyorsun?** | Çünkü bağıl değerlendirmede öğrencinin $z$ puanı, şubesindeki diğer öğrencilerin ortalamasına ve standart sapmasına bağlıdır. Sadece kendi notunu çekseydik bağıl harfi hesaplayamazdık. |
| **Final barajından kalan öğrenci sınıf ortalamasına katılıyor mu?** | Evet. `DegerlendirmeServisi` önce sınıfın tamamlanmış notlarından ortalamayı ve sapmayı hesaplar; ardından her öğrenciye kuralları sırayla uygular ve baraj altında kalanı FF olarak işaretler. |
| **Kendi üniversitemizin yönetmeliğiyle birebir aynı mı?** | Hayır, gerçek bir üniversitenin yönetmeliğini uydurmadık. Değerlendirme ağırlıkları, baraj, harf eşikleri ve mezuniyet hedefleri `KuralFormu` üzerinden değiştirilebilen profil yapısındadır. Örnek profil açıkça *"Sunum deneyi (kurmaca)"* olarak adlandırılmıştır. |
| **Katalogdaki bir dersin kredisini sonradan değiştirebilir miyim?** | Eğer o derse henüz öğrenci kaydı (`DersKaydi`) yoksa güncellenebilir. Kayıt açıldıktan sonra geçmiş transkriptlerin bozulmaması için `AkademikDepo.DersKaydet` kredi/AKTS değişikliğine izin vermez. |
| **Formları Visual Studio Designer ile düzenleyebilir miyiz?** | Evet, her form `FormAdi.cs` (davranış) ve `FormAdi.Designer.cs` (görsel bileşenler) şeklinde iki `partial` parçadan oluşur. Visual Studio'da çift tıklayarak doğrudan Designer'da açılabilir. |
| **Docker burada tam olarak neyi çalıştırıyor?** | Windows Forms masaüstü arayüzü Windows'ta çalışır; Microsoft SQL Server 2022 veritabanı ise `compose.yaml` ile Linux konteynerinde izole olarak çalışır ve `kur.sql` + `ornek.sql` ile otomatik hazır hale gelir. |
