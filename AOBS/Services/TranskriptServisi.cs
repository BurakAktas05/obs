// Dönem hesabında her dönem kendi içinde kalır; genel hesapta ders tekrarları ayıklanır.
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

        // Üç hedef birlikte sağlanınca profilin mezuniyet kontrolü geçilir.
        public bool KosullarSaglandi(KuralProfili p) => p != null && Gano >= p.HedefGano && KazanilanKredi >= p.HedefKredi && KazanilanAkts >= p.HedefAkts;
    }

    public static class TranskriptServisi
    {
        public static int DonemSirasi(DersKaydi k) => k.Yil * 10 + k.Donem;
        // Başarısız ama tamamlanmış ders de kredisiyle paydaya girer.
        private static decimal? Ortalama(IEnumerable<NotSonucu> satirlar)
        {
            var liste = satirlar.Where(s => s.Tamam).ToList();
            decimal kredi = liste.Sum(s => s.Kayit.Kredi);
            if (kredi == 0)
                return null;
            return liste.Sum(s => s.Basamak.Katsayi * s.Kayit.Kredi) / kredi;
        }

        // Önce şubenin tamamıyla harfleri hesapla, sonra istenen öğrencinin derslerini ayır.
        public static Transkript Olustur(IEnumerable<DersKaydi> siniflar, int ogrenci, KuralProfili profil)
        {
            var dersler = DegerlendirmeServisi.Hesapla(siniflar, profil).Where(s => s.Kayit.OgrenciId == ogrenci).OrderBy(s => DonemSirasi(s.Kayit)).ThenBy(s => s.Kayit.Kod).ToList();
            // Tekrar alınan derslerde GANO ve kredi hesabı için yalnızca son tamamlanan deneme alınır.
            var sonDenemeler = dersler.Where(s => s.Tamam).GroupBy(s => s.Kayit.DersId).Select(g => g.Last()).ToList();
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
