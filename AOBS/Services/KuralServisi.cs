// Metin olarak girilen harf ölçeğini sıralı ve doğrulanmış eşiklere dönüştürür.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AOBS.Models;

namespace AOBS.Services
{
    public static class KuralServisi
    {
        // Yalnızca kullanıcı örnek düğmesine bastığında açılan, kurmaca bir sınıf senaryosu.
        public static KuralProfili SunumOrnegi() => new KuralProfili
        {
            Ad = "Sunum deneyi (kurmaca)",
            VizeYuzdesi = 40,
            FinalBaraji = 45,
            EnAzKisi = 3,
            GecmeKatsayisi = 1,
            HedefKredi = 6,
            HedefAkts = 10,
            HedefGano = 2,
            Olcek = "AA;4;85;1\r\nBB;3;70;0\r\nCC;2;60;-0,5\r\nDD;1;50;-1\r\nFF;0;0;-2"
        };
        // Geçersiz eşikler burada durdurulur; aşağıdaki hesaplar sıralı bir ölçeğe güvenebilir.
        public static void Dogrula(KuralProfili p)
        {
            if (string.IsNullOrWhiteSpace(p.Ad) || p.VizeYuzdesi < 0 || p.VizeYuzdesi > 100 || p.FinalBaraji < 0 || p.FinalBaraji > 100 || p.EnAzKisi < 2 || p.HedefKredi <= 0 || p.HedefAkts <= 0 || p.HedefGano < 0 || p.HedefGano > 4 || p.GecmeKatsayisi <= 0 || p.GecmeKatsayisi > 4)
                throw new ArgumentException("Profil adını, ağırlıkları ve mezuniyet hedeflerini kontrol edin.");
            var basamaklar = new List<HarfBasamagi>();
            var adlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var satir in (p.Olcek ?? "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var alan = satir.Trim().Split(';');
                if (alan.Length != 4 || string.IsNullOrWhiteSpace(alan[0]) || !adlar.Add(alan[0].Trim()))
                    throw new ArgumentException("Her satırda benzersiz bir harf, katsayı, mutlak alt sınır ve z alt sınırı girin.");
                var b = new HarfBasamagi
                {
                    Harf = alan[0].Trim(),
                    Katsayi = Sayi(alan[1]),
                    Mutlak = Sayi(alan[2]),
                    Bagil = Sayi(alan[3])
                };
                var onceki = basamaklar.LastOrDefault();
                if (b.Katsayi < 0 || b.Katsayi > 4 || b.Mutlak < 0 || b.Mutlak > 100 || (onceki != null && (onceki.Katsayi <= b.Katsayi || onceki.Mutlak <= b.Mutlak || onceki.Bagil <= b.Bagil)))
                    throw new ArgumentException("Harfleri yüksekten düşüğe sıralayın. Katsayı, mutlak sınır ve z sınırı her satırda azalmalı.");
                basamaklar.Add(b);
            }

            if (basamaklar.Count < 2 || basamaklar.Last().Katsayi != 0 || basamaklar.Last().Mutlak != 0 || basamaklar.First().Katsayi < Math.Max(p.GecmeKatsayisi, p.HedefGano))
                throw new ArgumentException("Ölçek hedef katsayılara ulaşmalı ve sıfır katsayılı, sıfır mutlak eşikli bir harfle bitmeli.");
            p.Basamaklar = basamaklar;
        }

        public static decimal Sayi(string metin)
        {
            if (!decimal.TryParse(metin.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out decimal sayi))
                throw new ArgumentException("Geçerli bir sayı girin. Örnek: 72,50");
            return sayi;
        }
    }
}
