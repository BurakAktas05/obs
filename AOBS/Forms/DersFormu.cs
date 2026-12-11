// Katalog kartı her dönem yeniden kullanılacak dersin kredi ve AKTS bilgisini tutar.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class DersFormu : Form
    {
        private readonly AkademikDepo depo;
        private List<Ders> kartlar = new List<Ders>();
        private int seciliId;
        public DersFormu()
        {
            InitializeComponent();
        }

        public DersFormu(AkademikDepo depo) : this()
        {
            this.depo = depo;
            Shown += Yenile;
            txtAra.TextChanged += (s, e) => Listele();
            grdListe.SelectionChanged += (s, e) => SecimiGoster();
        }

        private async Task Yukle()
        {
            kartlar = await Task.Run(depo.Dersler);
            Listele();
        }

        // Görüntülenecek satırları hazırlar ve tabloyu güncel seçime göre doldurur.
        private void Listele()
        {
            Ekran.Tablo(grdListe, kartlar.Where(k => Ekran.Eslesir(txtAra.Text, k.Kod, k.Ad)).Select(k => new { k.Id, k.Kod, Ders = k.Ad, YerelKredi = k.Kredi, AKTS = k.Akts }).ToList());
            Bosalt();
        }

        // Kimliği sıfırlamak sonraki kaydın yeni satır olarak eklenmesini sağlar.
        private void Bosalt()
        {
            seciliId = 0;
            txtKod.Clear();
            txtAd.Clear();
            numKredi.Value = 0;
            numAkts.Value = 0;
            lblKart.Text = "Yeni ders kartı";
            btnSil.Enabled = false;
        }

        // Tabloda seçilen satırın kimliği, düzenleme alanlarının hangi kayda ait olduğunu belirler.
        private void SecimiGoster()
        {
            if (grdListe.SelectedRows.Count == 0 || !grdListe.Columns.Contains("Id"))
                return;
            var kart = kartlar.FirstOrDefault(k => k.Id == Ekran.SeciliId(grdListe));
            if (kart == null)
                return;
            seciliId = kart.Id;
            txtKod.Text = kart.Kod;
            txtAd.Text = kart.Ad;
            numKredi.Value = kart.Kredi;
            numAkts.Value = kart.Akts;
            lblKart.Text = "Ders kartını düzenle";
            btnSil.Enabled = true;
        }

        private void Yeni(object sender, EventArgs e)
        {
            grdListe.ClearSelection();
            Bosalt();
            txtKod.Focus();
        }

        private async void Yenile(object sender, EventArgs e) => await Ekran.Calistir(this, Yukle);
        private async void Kaydet(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            var kart = new Ders
            {
                Id = seciliId,
                Kod = txtKod.Text,
                Ad = txtAd.Text,
                Kredi = numKredi.Value,
                Akts = numAkts.Value
            };
            await Task.Run(() => depo.DersKaydet(kart));
            await Yukle();
        });
        private async void Sil(object sender, EventArgs e)
        {
            int id = seciliId;
            if (id == 0 || !Ekran.Onay(this, txtAd.Text + " kartı silinsin mi?"))
                return;
            await Ekran.Calistir(this, async () =>
            {
                await Task.Run(() => depo.DersSil(id));
                await Yukle();
            });
        }
    }
}
