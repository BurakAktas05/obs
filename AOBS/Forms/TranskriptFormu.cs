// Aynı ekran SQL verisiyle veya bellekteki kurmaca dosyayla çalışır. Hesaplama servisi ikisinde de aynıdır.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class TranskriptFormu : Form
    {
        private readonly AkademikDepo depo;
        private bool ornek;
        private string rapor;
        private List<DersKaydi> sinifKayitlari = new List<DersKaydi>();
        private KuralProfili etkinProfil;
        private Transkript asilTranskript;
        private Dictionary<int, string> hesapIzleri = new Dictionary<int, string>();
        public TranskriptFormu()
        {
            InitializeComponent();
        }

        public TranskriptFormu(AkademikDepo depo) : this()
        {
            this.depo = depo;
            OlaylariBagla();
        }

        public static TranskriptFormu OrnekDosya()
        {
            var form = new TranskriptFormu
            {
                ornek = true
            };
            form.Text = "Örnek öğrenci dosyası | AÖBS";
            form.lblSayfaBasligi.Text = "Örnek öğrenci dosyası";
            form.lblAciklama.Text = "Kurmaca sınıf · Ekin’in iki dönemde aldığı dersleri ve mezuniyet hesabını inceleyin.";
            form.OlaylariBagla();
            return form;
        }

        private void OlaylariBagla()
        {
            Shown += Yenile;
            numProvaFinal.ValueChanged += (s, e) => lblProvaSonucu.Text = "";
            grdListe.SelectionChanged += (s, e) => HesapIziniGoster();
            cmbOgrenci.SelectedIndexChanged += async (s, e) => await Ekran.Calistir(this, Listele);
        }

        private async void Yenile(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int? secim = (cmbOgrenci.SelectedItem as Ogrenci)?.Id;
            var ogrenciler = ornek ? new List<Ogrenci>
            {
                OrnekDosyaServisi.Ogrenci()
            }

            : await Task.Run(depo.Ogrenciler);
            cmbOgrenci.DataSource = ogrenciler;
            if (ogrenciler.Any(o => o.Id == secim))
                cmbOgrenci.SelectedItem = ogrenciler.First(o => o.Id == secim);
            await Listele();
        });
        // Görüntülenecek satırları hazırlar ve tabloyu güncel seçime göre doldurur.
        private async Task Listele()
        {
            btnAktar.Enabled = false;
            btnProva.Enabled = false;
            asilTranskript = null;
            rapor = null;
            grdListe.DataSource = null;
            lblKosul.Text = "";
            lblAciklamaAlt.Text = "";
            lblOzet.Text = "Görüntülenecek öğrenci kaydı yok.";
            if (!(cmbOgrenci.SelectedItem is Ogrenci ogrenci))
                return;
            var p = ornek ? OrnekProfil() : await Task.Run(depo.ProfilOku);
            var kayitlar = ornek ? OrnekDosyaServisi.Kayitlar() : await Task.Run(() => depo.Kayitlar(ogrenci: ogrenci.Id));
            var sonuc = TranskriptServisi.Olustur(kayitlar, ogrenci.Id, p);
            etkinProfil = p;
            sinifKayitlari = kayitlar;
            asilTranskript = sonuc;
            lblOzet.Text = $"GANO  {Goster(sonuc.Gano)}     /     Kazanılan kredi  {sonuc.KazanilanKredi:0.##}     /     Kazanılan AKTS  {sonuc.KazanilanAkts:0.##}     /     Sonuç bekleyen  {sonuc.BekleyenDers}";
            var satirlar = sonuc.Dersler.Select(s => new 
            {
                s.Kayit.Id,
                Dönem = $"{s.Kayit.Yil}–{s.Kayit.Yil + 1} {AcilanDers.DonemAdi(s.Kayit.Donem)}",
                Kod = s.Kayit.Kod,
                Ders = s.Kayit.Ad,
                Kredi = s.Kayit.Kredi,
                AKTS = s.Kayit.Akts,
                s.Kayit.Notlar.Vize,
                s.Kayit.Notlar.Final,
                Başarı = s.Basari?.ToString("0.##"),
                Harf = s.Basamak?.Harf ?? "—",
                Katsayı = s.Basamak?.Katsayi,
                DANO = Goster(sonuc.DonemOrtalamalari[TranskriptServisi.DonemSirasi(s.Kayit)]),
                GANO = sonuc.GenelHesaptakiKayitlar.Contains(s.Kayit.Id) ? "Dahil" : s.Tamam ? "Önceki deneme" : "Bekliyor",
                Hesap = s.Gerekce 
            }).ToList();
            hesapIzleri = sonuc.Dersler.ToDictionary(s => s.Kayit.Id, s =>
            {
                string hesap = s.Basari.HasValue ? $"{s.Kayit.Notlar.Vize:0.##} × %{p.VizeYuzdesi:0.##} + {s.Kayit.Notlar.Final:0.##} × %{100 - p.VizeYuzdesi:0.##} = {s.Basari:0.####}" : "Ağırlıklı puan henüz hesaplanmadı";
                string tekrar = s.Tamam && !sonuc.GenelHesaptakiKayitlar.Contains(s.Kayit.Id) ? "Sonraki tamamlanmış deneme GANO’ya girer." : "";
                return $"{s.Kayit.Kod}  /  {hesap}\r\n{s.Gerekce}  ·  Harf {s.Basamak?.Harf ?? "—"}  {tekrar}";
            });
            Ekran.Tablo(grdListe, satirlar);
            if (p == null)
                lblKosul.Text = "Mezuniyet hesabı için kural profili bekleniyor.";
            else
            {
                string durum = sonuc.KosullarSaglandi(p) ? "Üç hesap koşulu sağlandı" : "Hesap koşulları eksik";
                lblKosul.Text = $"{durum}  ·  {p.Ad}\r\n" + Kosul("Yerel kredi", sonuc.KazanilanKredi, p.HedefKredi) + "     " + Kosul("AKTS", sonuc.KazanilanAkts, p.HedefAkts) + "     " + Kosul("GANO", sonuc.Gano, p.HedefGano);
            }

            const string yontem = "DANO ilgili dönemin tamamlanan derslerinden hesaplanır. GANO ve kazanılan kredilerde her dersin son tamamlanan denemesi kullanılır. Mezuniyet kontrolü profildeki üç sayısal koşulu kapsar.";
            if (grdListe.Rows.Count > 0)
                grdListe.Rows[0].Selected = true;
            HesapIziniGoster();
            var belge = new StringBuilder();
            belge.AppendLine(ornek ? "AÖBS · KURMACA ÖRNEK TRANSKRİPT" : "AÖBS · AKADEMİK TRANSKRİPT");
            belge.AppendLine(ogrenci + " / " + ogrenci.Program);
            belge.AppendLine("Kural profili: " + (p?.Ad ?? "Henüz tanımlanmadı"));
            belge.AppendLine(lblOzet.Text);
            foreach (var s in satirlar)
            {
                belge.AppendLine();
                belge.AppendLine(s.Dönem + " | " + s.Kod + " " + s.Ders);
                belge.AppendLine($"Kredi {s.Kredi:0.##}, AKTS {s.AKTS:0.##}, vize {Goster(s.Vize)}, final {Goster(s.Final)}, başarı {s.Başarı ?? "—"}, harf {s.Harf}, katsayı {Goster(s.Katsayı)}");
                belge.AppendLine($"DANO {s.DANO} | GANO: {s.GANO} | {s.Hesap}");
            }

            belge.AppendLine();
            belge.AppendLine(lblKosul.Text);
            belge.AppendLine(yontem);
            rapor = belge.ToString();
            btnAktar.Enabled = true;
        }

        // Seçim değişince eski prova temizlenir ve bu dersin gerçek hesap gerekçesi gösterilir.
        private void HesapIziniGoster()
        {
            btnProva.Enabled = false;
            lblProvaSonucu.Text = "";
            lblAciklamaAlt.Text = "Hesap izini görmek için bir ders seçin.";
            if (grdListe.SelectedRows.Count == 0 || !grdListe.Columns.Contains("Id"))
                return;
            if (hesapIzleri.TryGetValue(Ekran.SeciliId(grdListe), out string iz))
                lblAciklamaAlt.Text = iz;
            var secim = asilTranskript?.Dersler.Find(s => s.Kayit.Id == Ekran.SeciliId(grdListe));
            if (secim == null || etkinProfil == null || !secim.Kayit.Notlar.Vize.HasValue) return;
            numProvaFinal.Value = secim.Kayit.Notlar.Final ?? 0;
            btnProva.Enabled = true;
        }

        // Yalnızca seçili sınavı kopyada değiştirip bütün sınıfla yeniden hesapla; bağıl not sınıfa bağlıdır.
        private void Prova(object sender, EventArgs e)
        {
            int id = Ekran.SeciliId(grdListe);
            var asil = asilTranskript.Dersler.First(s => s.Kayit.Id == id);
            var deneme = sinifKayitlari.Select(k => k.Id == id ? k.FinalProvaKopyasi(numProvaFinal.Value) : k);
            var tahmin = TranskriptServisi.Olustur(deneme, asil.Kayit.OgrenciId, etkinProfil);
            var yeni = tahmin.Dersler.First(s => s.Kayit.Id == id);
            lblProvaSonucu.Text = $"Prova   ·   Harf {asil.Basamak?.Harf ?? "—"} → {yeni.Basamak?.Harf}   |   GANO {Goster(asilTranskript.Gano)} → {Goster(tahmin.Gano)}";
        }

        private static KuralProfili OrnekProfil()
        {
            var profil = KuralServisi.SunumOrnegi();
            KuralServisi.Dogrula(profil);
            return profil;
        }

        private static string Goster(decimal? deger) => deger?.ToString("0.00") ?? "—";
        private static string Kosul(string ad, decimal? kazanilan, decimal hedef)
        {
            if (!kazanilan.HasValue)
                return $"{ad}: bekliyor (hedef {hedef:0.##})";
            decimal eksik = Math.Max(0, hedef - kazanilan.Value);
            string durum = eksik == 0 ? "tamam" : $"{eksik:0.####} eksik";
            return $"{ad}: {kazanilan:0.##}/{hedef:0.##} ({durum})";
        }

        // Kullanıcı konum seçince gerçek transkript metni Türkçe karakterleri koruyarak kaydedilir.
        private async void Aktar(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            using var sec = new SaveFileDialog
            {
                Filter = "Metin belgesi (*.txt)|*.txt",
                FileName = ornek ? "AOBS-Ornek-Transkript.txt" : "AOBS-Transkript.txt"
            };
            if (sec.ShowDialog(this) != DialogResult.OK)
                return;
            string dosya = sec.FileName, icerik = rapor;
            await Task.Run(() => File.WriteAllText(dosya, icerik, new UTF8Encoding(true)));
        });
    }
}
