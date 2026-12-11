# 3. Kod Parçaları, NTP (OOP) Anlatımı ve Hoca Soru–Cevap Rehberi

Bu rehber, koda baktığında *"Hocam burayı neden böyle yazdınız?"* sorusuna hiç takılmadan, **W3Schools C# kitabındaki sade ve anlaşılır dille** cevap verebilmen için hazırlandı. Aşağıdaki kodların tamamı projenin kendi gerçek dosyalarından alınmıştır.

---

## 1. Sınıf ve Nesne (Class & Object) + `ToString()` Ezme (`override`)

**Dosya:** `AOBS/Models/AkademikModeller.cs`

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

### Bunu Nasıl Anlatırsın?
- **Mantığı:** Gerçek dünyadaki öğrenci, ders, açılan şube gibi kavramları C# sınıfları olarak modelledik. Her özelliğin `get` ve `set` erişimcisi vardır.
- **Neden `override ToString()` var?** Normalde bir `Ogrenci` nesnesini `ComboBox` içine koyduğunda ekranda `AOBS.Models.Ogrenci` yazar. Biz `object` sınıfından gelen `ToString()` metodunu `override` (ezme) ederek kutuda doğrudan `"OR-001 · Ekin Aras"` görünmesini sağladık. *(Bu aynı zamanda temel bir çok biçimlilik örneğidir.)*

---

## 2. Kapsülleme (Encapsulation)

**Dosya:** `AOBS/Models/AkademikModeller.cs` (`SinavNotlari` sınıfı)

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

### Bunu Nasıl Anlatırsın?
- **W3Schools tanımıyla:** Kapsülleme, hassas verinin dışarıdan doğrudan ve kontrolsüz değiştirilmesini önlemektir.
- **Projede nasıl yaptık?**
  1. `Vize` ve `Final` özelliklerinin sadece `get;` kısmı vardır (dışarıdan `not.Final = 250;` yazılamaz).
  2. Değerler yalnızca kurucu metot (`constructor`) içinde `0–100` aralığı kontrol edildikten sonra atanır. Geçersiz not girilirse nesne hiç oluşmaz, `ArgumentException` fırlatılır.
  3. **`decimal?` (nullable) neden önemli?** Üniversitede öğrencinin finali henüz girilmemiş olabilir (`null`), ya da sınava girip `0` almış olabilir (`0`). Eğer normal `decimal` kullansaydık boş kutu `0` gibi görünür ve öğrenciyi haksız yere dersten bırakırdı. `decimal?` sayesinde boş olan sınavın ağırlıklı puanı da otomatik `null` kalır.

---

## 3. Soyutlama (Abstraction) ve Kalıtım (Inheritance)

**Dosya:** `AOBS/Services/DegerlendirmeServisi.cs`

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

### Bunu Nasıl Anlatırsın?
- **Soyutlama (`abstract`):** `DegerlendirmeKurali` soyut bir temel sınıftır; doğrudan `new DegerlendirmeKurali()` şeklinde nesnesi üretilemez. Bütün değerlendirme kurallarına *"Mutlaka `Uygula(NotSonucu, KuralProfili)` adında bir metodun olmalı"* şablonunu zorunlu kılar.
- **Kalıtım (`:`):** `FinalBarajiKurali` ve `SinifOlcegiKurali` sınıfları `DegerlendirmeKurali` sınıfından miras alır ve `override` anahtar kelimesiyle o metodun kendi içini doldurur. Ayrıca tüm ekranlarımız (`AnaForm`, `OgrenciFormu` vb.) Windows Forms'un `Form` sınıfından kalıtım alır.

---

## 4. Çok Biçimlilik (Polymorphism)

**Dosya:** `AOBS/Services/DegerlendirmeServisi.cs` (`Hesapla` metodu)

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

### Bunu Nasıl Anlatırsın?
- İki farklı sınıftan üretilen nesneyi (`FinalBarajiKurali` ve `SinifOlcegiKurali`) aynı üst sınıf türündeki `DegerlendirmeKurali[]` dizisinde topladık.
- Döngü içinde ikisine de **tek bir ortak çağrı** (`kural.Uygula(...)`) yapıyoruz, ama çalışma zamanında nesnenin gerçek türüne göre farklı işlem çalışıyor.
- İlk sırada `FinalBarajiKurali` var: eğer öğrenci barajın altında kaldıysa `sonuc.Basamak` doluyor (`sonuc.Tamam` `true` oluyor) ve `break` ile ikinci kurala geçmeden döngü duruyor. Barajı geçtiyse sıradaki `SinifOlcegiKurali` çalışıp harfi hesaplıyor.
- Yarın yeni bir kural (örneğin *"Devamsızlıktan Kaldı Kuralı"*) eklemek istersek mevcut `Hesapla` yapısını bozmadan `DegerlendirmeKurali` sınıfından türeyen yeni bir sınıf eklememiz yeterli!

---

## 5. Bağıl Değerlendirme ve Mutlak Ölçeğe Geçiş

**Dosya:** `AOBS/Services/DegerlendirmeServisi.cs` (`SinifOlcegiKurali`)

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

### Bunu Nasıl Anlatırsın?
- Bağıl değerlendirmede sınıftaki tam notlu öğrencilerin ortalamasını ve standart sapmasını ($\sigma$) alıyoruz.
- **İki önemli uç durum kontrolü var:**
  1. Sınıfta yeterince tam notlu öğrenci yoksa (`kisi < profil.EnAzKisi`), örneğin 1–2 kişilik sınıfta çan eğrisi sağlıklı olmaz → sistem otomatik **mutlak ölçeğe** geçer.
  2. Sınıftaki herkes aynı notu aldıysa standart sapma `0` çıkar. `z` formülünde paydada `sapma` olduğu için sıfıra bölme hatası (`DivideByZeroException`) almamak adına yine **mutlak ölçeğe** geçer.
- Her durumda `Gerekce` özelliğine bunun nedenini yazar, böylece öğrenci harf notunun neden öyle geldiğini ekranda görür.

---

## 6. Ders Tekrarı, DANO, GANO ve Mezuniyet Kontrolü

**Dosya:** `AOBS/Services/TranskriptServisi.cs`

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

### Bunu Nasıl Anlatırsın?
- **Önce sınıf, sonra öğrenci:** `DegerlendirmeServisi.Hesapla` şubedeki tüm sınıf arkadaşlarıyla birlikte harfleri hesaplar, sonra `.Where(s => s.Kayit.OgrenciId == ogrenci)` ile bizim seçtiğimiz öğrencinin derslerini ayırır.
- **Tekrar ders mantığı:** Öğrenci `YZ201`'i Güz'de alıp kaldıysa ve Bahar'da tekrar alıp geçtiyse `GroupBy(DersId).Select(g => g.Last())` ile GANO hesabına sadece **son tamamlanan deneme** alınır. Güz ortalaması (DANO) ise kendi dönemini yansıttığı için o dönemin hesabında kalır.
- **Kredi ve AKTS çift sayılmaz:** `gecilen` listesi `sonDenemeler` üzerinden süzüldüğü için dersin kredisi ve AKTS'si sadece bir kez kazanılır.

---

## 7. Final Provası (Veritabanını Bozmadan "Ne Olurdu?" Hesabı)

**Dosya:** `AOBS/Models/AkademikModeller.cs` ve `AOBS/Forms/TranskriptFormu.cs`

```csharp
// DersKaydi içinde:
public DersKaydi FinalProvaKopyasi(decimal final)
{
    var kopya = (DersKaydi)MemberwiseClone();
    kopya.Notlar = new SinavNotlari(Notlar.Vize, final);
    return kopya;
}
```

### Bunu Nasıl Anlatırsın?
- Kullanıcı *"Acaba finalden 40 alsaydım GANO'm kaça düşerdi?"* diye denemek istediğinde gerçek kaydın notunu değiştirmiyoruz. `MemberwiseClone()` ile sadece o satırın geçici bir kopyasını üretip `TranskriptServisi.Olustur` metodunu kopya liste üzerinde çalıştırıyoruz. Böylece asıl tablo ve veri tabanı hiç bozulmuyor.

---

## 8. ADO.NET Parametreli Sorgu ve Çakışma (`rowversion`) Kontrolü

**Dosya:** `AOBS/Veritabani/AkademikDepo.cs`

```csharp
private void Yaz(string sql, params SqlParameter[] alanlar)
{
    using var baglanti = BaglantiAc();
    using var komut = new SqlCommand(sql, baglanti);
    komut.Parameters.AddRange(alanlar);
    if (komut.ExecuteNonQuery() == 0)
        throw new InvalidOperationException("Kayıt değişmiş, kullanımda veya artık mevcut değil. Listeyi yenileyin.");
}

public void NotKaydet(DersKaydi k, SinavNotlari notlar) =>
    Yaz("UPDATE dbo.DersKaydi SET Vize=@v,Final=@f WHERE Id=@id AND Surum=@s",
        P("@v", notlar.Vize), P("@f", notlar.Final), P("@id", k.Id), P("@s", k.Surum));
```

### Bunu Nasıl Anlatırsın?
- **SQL Injection Koruması:** Sorguların içine hiçbir zaman `+ txtAd.Text +` şeklinde metin eklemedik; her veriyi `SqlParameter` (`@v`, `@f`, `@id`) ile gönderdik.
- **`using` Blokları:** `SqlConnection` ve `SqlCommand` nesneleri işlem biter bitmez otomatik kapatılıp bellekten temizlenir (bağlantı sızıntısı olmaz).
- **Optimistic Concurrency (`Surum`):** `DersKaydi` tablosunda SQL Server'ın her güncellemede otomatik değiştirdiği `rowversion` sütunu var. İki kişi aynı notu aynı anda açıp düzenlerse, ikinci kaydeden kişinin elindeki `Surum` artık eski kaldığı için `UPDATE` `0` satır günceller ve sistem veri ezmek yerine kullanıcıyı uyarır.

---

## 9. Hata Yönetimi ve Donmayan Arayüz (`async/await`)

**Dosya:** `AOBS/Forms/Ekran.cs`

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

### Bunu Nasıl Anlatırsın?
- **Tekrarı Önleme:** 8 ayrı formun her birine aynı `try-catch` bloklarını kopyalamak yerine tek bir merkezi `Ekran.Calistir` metodu yazdık.
- **Kararlılık:** Veritabanı sorguları `Task.Run` ile arka planda çalıştığı için arayüz donmaz, çift tıklamalar engellenir (`form.Enabled = false`) ve `finally` bloğu sayesinde hata çıksa bile ekran tekrar kullanılabilir hale gelir.
- **Anlamlı Hata Mesajları:** Kullanıcıya karmaşık İngilizce SQL hatası göstermek yerine `SqlException` hata kodlarına (2601/2627 mükerrer kayıt, 547 ilişkili kayıt) göre net Türkçe uyarılar gösteririz.

---

## 10. Hocadan Gelebilecek Zor Sorular ve Hazır Cevaplar

| Hocanın Sorusu | Kendinden Emin Vereceğin Cevap |
|---|---|
| **"Veritabanı olmadan `Örnek transkripti incele` nasıl çalışıyor?"** | *"Hesaplama servislerimizi formlardan ve SQL katmanından ayırdık hocam. `OrnekDosyaServisi` sadece bellekten sahte öğrenci listesi verir; ama tüm harf, bağıl ve GANO hesaplarını aynı gerçek `DegerlendirmeServisi` ve `TranskriptServisi` yapar."* |
| **"Boş bırakılan finalle 0 girilen final arasında fark var mı?"** | *"Var hocam. `SinavNotlari` içinde `decimal?` kullandık. Boş bırakılırsa `null` olur, ağırlıklı puan hesaplanmaz ve bekleyen ders sayılır. `0` girilirse sınava girilip 0 alındığı anlamına gelir, barajdan FF olur ve ortalamaya girer."* |
| **"Tek bir öğrencinin transkriptini açarken neden bütün şubeyi sorguluyorsunuz?"** | *"Çünkü bağıl değerlendirmede öğrencinin $z$ puanı sınıf arkadaşlarının ortalamasına ve standart sapmasına bağlıdır. Sadece o öğrenciyi çekseydik bağıl harfini hesaplayamazdık."* |
| **"Final barajının altında kalan öğrenci sınıf ortalamasına katılıyor mu?"** | *"Evet hocam, önce sınıftaki tamamlanmış notlardan ortalama ve sapma hesaplanır; sonra her öğrenci için sırayla baraj kuralı ve sınıf ölçeği kuralı uygulanır. Baraj altı öğrenci sınıf istatistiğine girer ama kendi harfi barajdan FF olur."* |
| **"Notları girilmiş bir dersi veya şubeden öğrenciyi silebilir miyim?"** | *"Hayır, veri bütünlüğü için engelledik. `DersKayitFormu`'nda notu girilmiş kayıt çıkarılamaz; ayrıca SQL'deki `FOREIGN KEY` sayesinde ders kaydı olan öğrenci veya ders silinmeye çalışıldığında `SqlException 547` yakalanıp kullanıcı uyarılır."* |
| **"Katalogdaki dersin kredisini sonradan değiştirebilir miyim?"** | *"O derse henüz hiç öğrenci kaydolmadıysa değiştirebilirsiniz. Kayıt açıldıktan sonra geçmiş transkriptlerin tutarlılığı bozulmasın diye `AkademikDepo.DersKaydet` kredi/AKTS güncellemesine izin vermez."* |
| **"Bu katsayılar ve baraj hangi üniversitenin yönetmeliği?"** | *"Herhangi bir üniversitenin kurallarını uydurup koda gömmedik hocam. Tüm ağırlıklar, baraj, harf eşikleri ve mezuniyet hedefleri `KuralFormu` üzerinden değiştirilebiliyor. Hazır profili de özellikle 'Sunum deneyi (kurmaca)' diye adlandırdık."* |
| **"Formları Visual Studio Designer ile düzenleyebilir miyiz?"** | *"Evet, her form `.Designer.cs` ve `.cs` şeklinde iki `partial` parçadır. Herhangi bir formu Visual Studio'da çift tıklayınca doğrudan tasarım görünümünde açılıp butonları/renkleri düzenlenebilir."* |
| **"Docker konteynerini neden ve nasıl kullandınız?"** | *"Windows Forms arayüzü masaüstünde çalışırken, Microsoft SQL Server 2022 veritabanını `compose.yaml` ile izole bir Linux konteynerine aldık. `SunumuBaslat.ps1` tek komutla SQL'i kurar, örnek veriyi yükler, projeyi derler ve uygulamayı başlatır. Böylece proje başka bilgisayara taşındığında veritabanı kurulumuyla uğraşılmaz."* |
