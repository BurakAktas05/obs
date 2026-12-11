// Model sınıfları öğrenci, ders, şube ve sınav notu bilgilerini taşır; ekranlardan (Formlardan) bağımsızdır.
using System;
using System.Collections.Generic;

namespace AOBS.Models
{
    // Öğrenci kartı bilgilerini tutan sınıf.
    public sealed class Ogrenci
    {
        public int Id { get; set; }
        public string Numara { get; set; }
        public string AdSoyad { get; set; }
        public string Program { get; set; }

        // Açılır listelerde (ComboBox) sınıf adı yerine "Numara · Ad Soyad" yazsın diye ToString ezilir.
        public override string ToString() => Numara + " · " + AdSoyad;
    }

    // Katalogdaki ders tanımını (kodu, adı, yerel kredisi ve AKTS'si) tutar.
    public sealed class Ders
    {
        public int Id { get; set; }
        public string Kod { get; set; }
        public string Ad { get; set; }
        public decimal Kredi { get; set; }
        public decimal Akts { get; set; }

        public override string ToString() => Kod + " · " + Ad;
    }

    // Bir dersin belirli bir yıl ve dönemde açılmış şubesini temsil eder (ör. 2026 Güz YZ201 A Şubesi).
    public sealed class AcilanDers
    {
        public int Id { get; set; }
        public int Yil { get; set; }
        public int Donem { get; set; }
        public string Sube { get; set; }
        public string Ders { get; set; }

        // Veritabanında 1, 2, 3 olarak tutulan dönem sayısını Türkçe dönem adına çevirir.
        public static string DonemAdi(int donem)
        {
            if (donem < 1 || donem > 3)
                throw new ArgumentOutOfRangeException(nameof(donem), "Dönem değeri 1 (Güz), 2 (Bahar) veya 3 (Yaz) olmalıdır.");

            string[] donemler = { "Güz", "Bahar", "Yaz" };
            return donemler[donem - 1];
        }

        public override string ToString() => Yil + "–" + (Yil + 1) + " " + DonemAdi(Donem) + " / " + Ders + " / " + Sube;
    }

    // Vize ve Final salt okunur tutulur; 0-100 aralığı kurucu metotta doğrulanmadan nesne oluşturulamaz.
    public sealed class SinavNotlari
    {
        // "decimal?" (nullable) olması boş bırakılan sınav (null) ile 0 alınan sınavı ayırmak içindir.
        public decimal? Vize { get; }
        public decimal? Final { get; }

        public SinavNotlari(decimal? vize, decimal? final)
        {
            if (vize < 0 || vize > 100 || final < 0 || final > 100)
                throw new ArgumentException("Sınav notları 0 ile 100 arasında olmalı.");
            Vize = vize;
            Final = final;
        }

        // Vize veya final boşsa sonuç da otomatik olarak boş (null) döner.
        public decimal? Agirlikli(decimal vizeYuzdesi) => (Vize * vizeYuzdesi + Final * (100 - vizeYuzdesi)) / 100;
    }

    // Bir öğrencinin açılmış bir şubeye yaptığı ders kaydını ve sınav notlarını birlikte tutar.
    public sealed class DersKaydi
    {
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public int DersId { get; set; }
        public int AcilanId { get; set; }
        public int Yil { get; set; }
        public int Donem { get; set; }
        public string Kod { get; set; }
        public string Ad { get; set; }
        public string Ogrenci { get; set; }
        public decimal Kredi { get; set; }
        public decimal Akts { get; set; }
        public SinavNotlari Notlar { get; set; }
        // Aynı kaydı iki kişi aynı anda düzenlerse çakışmayı yakalamak için veritabanı sürümü tutulur.
        public byte[] Surum { get; set; }

        // Final provası yaparken gerçek kaydı bozmamak için satırın geçici bir kopyasını oluşturur.
        public DersKaydi FinalProvaKopyasi(decimal final)
        {
            var kopya = (DersKaydi)MemberwiseClone();
            kopya.Notlar = new SinavNotlari(Notlar.Vize, final);
            return kopya;
        }
    }

    // AA, BB gibi bir harf notunun katsayısını ve mutlak/bağıl alt sınırlarını tutar.
    public sealed class HarfBasamagi
    {
        public string Harf { get; set; }
        public decimal Katsayi { get; set; }
        public decimal Mutlak { get; set; }
        public decimal Bagil { get; set; }
    }

    // Vize ağırlığı, final barajı, mezuniyet hedefleri ve harf ölçeğini taşıyan kural profili.
    public sealed class KuralProfili
    {
        public string Ad { get; set; }
        public string Olcek { get; set; }
        public decimal VizeYuzdesi { get; set; }
        public decimal FinalBaraji { get; set; }
        public decimal GecmeKatsayisi { get; set; }
        public decimal HedefKredi { get; set; }
        public decimal HedefAkts { get; set; }
        public decimal HedefGano { get; set; }
        public int EnAzKisi { get; set; }
        public List<HarfBasamagi> Basamaklar { get; set; } = new List<HarfBasamagi>();
    }

    // Bir ders kaydının hesaplandıktan sonraki başarı puanı, harf notu ve hesap gerekçesini taşır.
    public sealed class NotSonucu
    {
        public DersKaydi Kayit { get; set; }
        public decimal? Basari { get; set; }
        public HarfBasamagi Basamak { get; set; }
        public string Gerekce { get; set; }
        public bool Tamam => Basamak != null;
    }
}
