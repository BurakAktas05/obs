// Model nesneleri öğrenci, ders ve sınav bilgilerini ekranlardan bağımsız taşır.
using System;
using System.Collections.Generic;

namespace AOBS.Models
{
    public sealed class Ogrenci
    {
        public int Id { get; set; }
        public string Numara { get; set; }
        public string AdSoyad { get; set; }
        public string Program { get; set; }

        public override string ToString() => Numara + " · " + AdSoyad;
    }

    public sealed class Ders
    {
        public int Id { get; set; }
        public string Kod { get; set; }
        public string Ad { get; set; }
        public decimal Kredi { get; set; }
        public decimal Akts { get; set; }

        public override string ToString() => Kod + " · " + Ad;
    }

    public sealed class AcilanDers
    {
        public int Id { get; set; }
        public int Yil { get; set; }
        public int Donem { get; set; }
        public string Sube { get; set; }
        public string Ders { get; set; }

        public static string DonemAdi(int donem)
        {
            if (donem < 1 || donem > 3)
                throw new ArgumentOutOfRangeException(nameof(donem), "Dönem değeri 1 (Güz), 2 (Bahar) veya 3 (Yaz) olmalıdır.");

            string[] donemler = { "Güz", "Bahar", "Yaz" };
            return donemler[donem - 1];
        }

        public override string ToString() => Yil + "–" + (Yil + 1) + " " + DonemAdi(Donem) + " / " + Ders + " / " + Sube;
    }

    // Kapsülleme (Encapsulation): Vize ve Final alanları dışarıya salt okunur açılır,
    // kurucu metotta 0-100 aralığı doğrulanmadan nesne oluşturulamaz.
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
        public decimal? Agirlikli(decimal vizeYuzdesi) => (Vize * vizeYuzdesi + Final * (100 - vizeYuzdesi)) / 100;
    }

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
        public byte[] Surum { get; set; }

        // Yeni not nesnesi yalnızca kopyaya atanır; asıl transkript aynı sınavı göstermeye devam eder.
        public DersKaydi FinalProvaKopyasi(decimal final)
        {
            var kopya = (DersKaydi)MemberwiseClone();
            kopya.Notlar = new SinavNotlari(Notlar.Vize, final);
            return kopya;
        }
    }

    public sealed class HarfBasamagi
    {
        public string Harf { get; set; }
        public decimal Katsayi { get; set; }
        public decimal Mutlak { get; set; }
        public decimal Bagil { get; set; }
    }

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

    public sealed class NotSonucu
    {
        public DersKaydi Kayit { get; set; }
        public decimal? Basari { get; set; }
        public HarfBasamagi Basamak { get; set; }
        public string Gerekce { get; set; }
        public bool Tamam => Basamak != null;
    }
}
