// Seçilen şubenin öğrencileri ve sınavları birlikte yüklenir; sınıf değiştikçe harfler yeniden hesaplanır.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class NotGirisFormu : Form
    {
        private readonly AkademikDepo depo;
        private List<DersKaydi> kayitlar = new List<DersKaydi>();
        public NotGirisFormu()
        {
            InitializeComponent();
        }

        public NotGirisFormu(AkademikDepo depo) : this()
        {
            this.depo = depo;
            Shown += Yenile;
            cmbAcilan.SelectedIndexChanged += async (s, e) => await Ekran.Calistir(this, Listele);
            grdListe.SelectionChanged += (s, e) => SecimiGoster();
        }

        // Tabloda seçilen satırın kimliği, düzenleme alanlarının hangi kayda ait olduğunu belirler.
        private void SecimiGoster()
        {
            btnKaydet.Enabled = false;
            txtVize.Clear();
            txtFinal.Clear();
            lblSecim.Text = "Not girmek için öğrenci seçin.";
            if (grdListe.SelectedRows.Count == 0 || !grdListe.Columns.Contains("Id"))
                return;
            int id = Ekran.SeciliId(grdListe);
            var k = kayitlar.FirstOrDefault(r => r.Id == id);
            if (k == null)
                return;
            lblSecim.Text = k.Ogrenci;
            txtVize.Text = k.Notlar.Vize?.ToString("0.##");
            txtFinal.Text = k.Notlar.Final?.ToString("0.##");
            btnKaydet.Enabled = true;
        }

        // Görüntülenecek satırları hazırlar ve tabloyu güncel seçime göre doldurur.
        private async Task Listele()
        {
            var profil = await Task.Run(depo.ProfilOku);
            var sube = cmbAcilan.SelectedItem as AcilanDers;
            kayitlar = sube == null ? new List<DersKaydi>() : await Task.Run(() => depo.Kayitlar(acilan: sube.Id));
            lblProfil.Text = profil == null ? "Harf hesabı için bir kural profili kaydedin." : $"{profil.Ad} · Vize %{profil.VizeYuzdesi:0.##} / Final %{100 - profil.VizeYuzdesi:0.##} · Baraj {profil.FinalBaraji:0.##}";
            Ekran.Tablo(grdListe, DegerlendirmeServisi.Hesapla(kayitlar, profil).Select(s => new 
            {
                s.Kayit.Id,
                Öğrenci = s.Kayit.Ogrenci,
                s.Kayit.Notlar.Vize,
                s.Kayit.Notlar.Final,
                Başarı = s.Basari?.ToString("0.##"),
                Harf = s.Basamak?.Harf,
                Gerekçe = s.Gerekce 
            }).ToList());
            SecimiGoster();
        }

        private async void Yenile(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int? secim = (cmbAcilan.SelectedItem as AcilanDers)?.Id;
            var subeler = await Task.Run(depo.Subeler);
            cmbAcilan.DataSource = subeler;
            if (subeler.Any(a => a.Id == secim))
                cmbAcilan.SelectedItem = subeler.First(a => a.Id == secim);
            await Listele();
        });
        // Boş kutu bekleyen sınavdır. Sıfır ise hesaplamaya katılan bir nottur.
        private static decimal? SinavOku(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return null;
            decimal not = KuralServisi.Sayi(metin);
            if (decimal.Round(not, 2) != not)
                throw new ArgumentException("Sınav notunda en çok iki ondalık basamak kullanın.");
            return not;
        }

        private async void Kaydet(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int id = Ekran.SeciliId(grdListe);
            var kayit = kayitlar.First(k => k.Id == id);
            var notlar = new SinavNotlari(SinavOku(txtVize.Text), SinavOku(txtFinal.Text));
            await Task.Run(() => depo.NotKaydet(kayit, notlar));
            await Listele();
        });
    }
}
