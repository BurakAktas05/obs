// Öğrencinin dönem ortalamalarını (DANO), genel ortalamasını (GANO), kazanılan kredi/AKTS ve mezuniyet durumunu hesaplar.
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;

namespace AOBS.Services
{
    public sealed class Transkript
    {
        public List<NotSonucu> Dersler { get; set; } = new List<NotSonucu>();
        public Dictionary<int, decimal?> DonemOrtalamalari { get; set; } = new Dictionary<int, decimal?>();
        public HashSet<int> GenelHesaptakiKayitlar { get; set; } = new HashSet<int>();
        public decimal? Gano { get; set; }
        public decimal KazanilanKredi { get; set; }
        public decimal KazanilanAkts { get; set; }
        public int BekleyenDers { get; set; }

        // Kazanılan kredi, AKTS ve GANO hedeflerinin üçü birden sağlanırsa mezuniyet hesabı geçilir.
        public bool KosullarSaglandi(KuralProfili p) => p != null && Gano >= p.HedefGano && KazanilanKredi >= p.HedefKredi && KazanilanAkts >= p.HedefAkts;
    }

    public static class TranskriptServisi
    {
        // Dönemleri kronolojik sıralamak için yıl ve dönemden tek sayı üretir (ör. 2026 Güz -> 20261).
        public static int DonemSirasi(DersKaydi k) => k.Yil * 10 + k.Donem;

        // Harf notu çıkmış derslerin (katsayı × yerel kredi) toplamını toplam krediye böler. FF de paydaya girer.
        private static decimal? Ortalama(IEnumerable<NotSonucu> satirlar)
        {
            var liste = satirlar.Where(s => s.Tamam).ToList();
            decimal kredi = liste.Sum(s => s.Kayit.Kredi);
            if (kredi == 0)
                return null;
            return liste.Sum(s => s.Basamak.Katsayi * s.Kayit.Kredi) / kredi;
        }

        // Bağıl değerlendirme sınıf arkadaşlarına bağlı olduğu için önce bütün şubeler hesaplanır, sonra seçilen öğrenci ayrılır.
        public static Transkript Olustur(IEnumerable<DersKaydi> siniflar, int ogrenci, KuralProfili profil)
        {
            var dersler = DegerlendirmeServisi.Hesapla(siniflar, profil).Where(s => s.Kayit.OgrenciId == ogrenci).OrderBy(s => DonemSirasi(s.Kayit)).ThenBy(s => s.Kayit.Kod).ToList();
            // Aynı ders birden fazla alındıysa GANO ve kredi hesabı için sadece son tamamlanan deneme alınır.
            var sonDenemeler = dersler.Where(s => s.Tamam).GroupBy(s => s.Kayit.DersId).Select(g => g.Last()).ToList();
            // Sadece geçme katsayısını tutturan son denemeler kredi ve AKTS kazandırır.
            var gecilen = profil == null ? new List<NotSonucu>() : sonDenemeler.Where(s => s.Basamak.Katsayi >= profil.GecmeKatsayisi).ToList();
            return new Transkript
            {
                Dersler = dersler,
                DonemOrtalamalari = dersler.GroupBy(s => DonemSirasi(s.Kayit)).ToDictionary(g => g.Key, g => Ortalama(g)),
                GenelHesaptakiKayitlar = new HashSet<int>(sonDenemeler.Select(s => s.Kayit.Id)),
                Gano = Ortalama(sonDenemeler),
                KazanilanKredi = gecilen.Sum(s => s.Kayit.Kredi),
                KazanilanAkts = gecilen.Sum(s => s.Kayit.Akts),
                BekleyenDers = dersler.Count(s => !s.Tamam)
            };
        }
    }
}
