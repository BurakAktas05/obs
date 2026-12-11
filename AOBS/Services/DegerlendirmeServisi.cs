// Bir şubenin istatistiği tüm öğrencileri için ortaktır. Baraj, harf ölçeğinden önce çalışır.
using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;

namespace AOBS.Services
{
    // Tüm değerlendirme kuralları için ortak şablon.
    public abstract class DegerlendirmeKurali
    {
        public abstract void Uygula(NotSonucu sonuc, KuralProfili profil);
    }

    // Final notu barajın altındaysa doğrudan son harfi atar.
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

    // Şubedeki tamamlanmış notların ortalaması ve standart sapmasına göre harf belirler.
    public sealed class SinifOlcegiKurali : DegerlendirmeKurali
    {
        private readonly int kisi;
        private readonly decimal ortalama, sapma;
        public SinifOlcegiKurali(decimal[] puanlar)
        {
            kisi = puanlar.Length;
            if (kisi == 0)
                return;
            ortalama = puanlar.Average();
            decimal merkez = ortalama;
            sapma = (decimal)Math.Sqrt((double)puanlar.Average(n => (n - merkez) * (n - merkez)));
        }

        public override void Uygula(NotSonucu sonuc, KuralProfili profil)
        {
            decimal puan = sonuc.Basari.Value;
            if (kisi < profil.EnAzKisi || sapma == 0)
            {
                sonuc.Basamak = profil.Basamaklar.First(b => puan >= b.Mutlak);
                sonuc.Gerekce = kisi < profil.EnAzKisi ? $"Mutlak ölçek · {kisi}/{profil.EnAzKisi} tamamlanmış not" : "Mutlak ölçek · sınıf sapması sıfır";
                return;
            }

            decimal z = (puan - ortalama) / sapma;
            sonuc.Basamak = profil.Basamaklar.FirstOrDefault(b => z >= b.Bagil) ?? profil.Basamaklar.Last();
            sonuc.Gerekce = $"Bağıl · n={kisi}, ort={ortalama:0.##}, σ={sapma:0.##}, z={z:0.##}";
        }
    }

    public static class DegerlendirmeServisi
    {
        // Öğrencileri açılan ders kimliğiyle gruplamak farklı şubelerin birbirini etkilemesini önler.
        public static List<NotSonucu> Hesapla(IEnumerable<DersKaydi> kayitlar, KuralProfili profil)
        {
            var sonuclar = new List<NotSonucu>();
            foreach (var sube in kayitlar.GroupBy(k => k.AcilanId))
            {
                var sinif = sube.Select(k => new NotSonucu { Kayit = k, Basari = profil == null ? null : k.Notlar.Agirlikli(profil.VizeYuzdesi) }).ToList();
                var tamamlanan = sinif.Where(s => s.Basari.HasValue).Select(s => s.Basari.Value).ToArray();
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
            }

            return sonuclar;
        }
    }
}
