// Farklı sınav sonuçları aynı öğrenci dosyasında tekrar, baraj ve bekleyen final örneklerini gösterir.
using System.Collections.Generic;
using AOBS.Models;

namespace AOBS.Services
{
    // Salt okunur sunum dosyası. Bu kayıtlar SQL Server'a yazılmaz.
    public static class OrnekDosyaServisi
    {
        public static Ogrenci Ogrenci() => new Ogrenci
        {
            Id = 1,
            Numara = "ÖR-001",
            AdSoyad = "Ekin Aras",
            Program = "Yazılım Mühendisliği (örnek)"
        };
        public static List<DersKaydi> Kayitlar()
        {
            return new List<DersKaydi>
            {
                Satir(1, 1, 1, 1, 1, 90, 40),
                Satir(2, 2, 1, 1, 1, 72, 75),
                Satir(3, 3, 1, 1, 1, 58, 65),
                Satir(4, 1, 2, 2, 1, 70, 80),
                Satir(5, 1, 1, 3, 2, 84, 88),
                Satir(6, 2, 1, 3, 2, 67, 68),
                Satir(7, 3, 1, 3, 2, 55, 60),
                Satir(8, 1, 3, 4, 2, 74, null)
            };
        }

        private static DersKaydi Satir(int id, int ogrenci, int ders, int sube, int donem, decimal vize, decimal? final)
        {
            string[] adlar =
            {
                "Nesne Tabanlı Programlama",
                "Veri Modelleme",
                "Yazılım Atölyesi"
            };
            string[] kodlar =
            {
                "YZ201",
                "YZ203",
                "YZ206"
            };
            return new DersKaydi
            {
                Id = id,
                OgrenciId = ogrenci,
                DersId = ders,
                AcilanId = sube,
                Yil = 2026,
                Donem = donem,
                Kod = kodlar[ders - 1],
                Ad = adlar[ders - 1],
                Kredi = 3,
                Akts = 5,
                Notlar = new SinavNotlari(vize, final)
            };
        }
    }
}
