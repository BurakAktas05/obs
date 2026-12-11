// Bir şubedeki bütün öğrencilerin notları birlikte değerlendirilir.
// Önce final barajı kontrol edilir, barajı geçenler sınıf ölçeğine göre harf notu alır.
using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;

namespace AOBS.Services
{
    // Tüm değerlendirme kuralları için ortak temel sınıf (tek başına nesnesi üretilmez, kalıtım alınır).
    public abstract class DegerlendirmeKurali
    {
        public abstract void Uygula(NotSonucu sonuc, KuralProfili profil);
    }

    // Final notu profildeki baraj değerinin altındaysa öğrenciyi doğrudan son harfe (FF) düşürür.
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

    // Şubedeki tamamlanmış notların ortalamasını ve standart sapmasını hesaplayıp harf notunu bulur.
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
            // Sınıfta yeterli tam not yoksa veya herkes aynı puanı alıp sapma 0 çıktıysa mutlak ölçek kullanılır.
            if (kisi < profil.EnAzKisi || sapma == 0)
            {
                sonuc.Basamak = profil.Basamaklar.First(b => puan >= b.Mutlak);
                sonuc.Gerekce = kisi < profil.EnAzKisi ? $"Mutlak ölçek · {kisi}/{profil.EnAzKisi} tamamlanmış not" : "Mutlak ölçek · sınıf sapması sıfır";
                return;
            }

            // Aksi halde öğrencinin z puanına göre bağıl harf verilir.
            decimal z = (puan - ortalama) / sapma;
            sonuc.Basamak = profil.Basamaklar.FirstOrDefault(b => z >= b.Bagil) ?? profil.Basamaklar.Last();
            sonuc.Gerekce = $"Bağıl · n={kisi}, ort={ortalama:0.##}, σ={sapma:0.##}, z={z:0.##}";
        }
    }

    public static class DegerlendirmeServisi
    {
        // Öğrencileri açılan ders kimliğiyle (AcilanId) gruplamak farklı şubelerin birbirini etkilemesini önler.
        public static List<NotSonucu> Hesapla(IEnumerable<DersKaydi> kayitlar, KuralProfili profil)
        {
            var sonuclar = new List<NotSonucu>();
            foreach (var sube in kayitlar.GroupBy(k => k.AcilanId))
            {
                var sinif = sube.Select(k => new NotSonucu { Kayit = k, Basari = profil == null ? null : k.Notlar.Agirlikli(profil.VizeYuzdesi) }).ToList();
                var tamamlanan = sinif.Where(s => s.Basari.HasValue).Select(s => s.Basari.Value).ToArray();
                // Kurallar sırayla uygulanır: önce final barajı, barajı geçtiyse sınıf ölçeği çalışır.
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
                            // İlk kural (ör. baraj) harfi kesinleştirdiyse ikinci kurala gerek kalmaz.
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
