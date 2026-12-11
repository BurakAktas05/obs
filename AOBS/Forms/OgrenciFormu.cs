// Öğrenci seçildiğinde kart dolarken yeni kart modunda kimlik sıfırlanır.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class OgrenciFormu : Form
    {
        private readonly AkademikDepo depo;
        private List<Ogrenci> kartlar = new List<Ogrenci>();
        private int seciliId;
        public OgrenciFormu()
        {
            InitializeComponent();
        }

        public OgrenciFormu(AkademikDepo depo) : this()
        {
            this.depo = depo;
            Shown += Yenile;
            txtAra.TextChanged += (s, e) => Listele();
            grdListe.SelectionChanged += (s, e) => SecimiGoster();
        }

        private async Task Yukle()
        {
            kartlar = await Task.Run(depo.Ogrenciler);
            Listele();
        }

        // Görüntülenecek satırları hazırlar ve tabloyu güncel seçime göre doldurur.
        private void Listele()
        {
            Ekran.Tablo(grdListe, kartlar.Where(k => Ekran.Eslesir(txtAra.Text, k.Numara, k.AdSoyad, k.Program)).Select(k => new { k.Id, k.Numara, Öğrenci = k.AdSoyad, k.Program }).ToList());
            Bosalt();
        }

        // Kimliği sıfırlamak sonraki kaydın yeni satır olarak eklenmesini sağlar.
        private void Bosalt()
        {
            seciliId = 0;
            txtNumara.Clear();
            txtAd.Clear();
            txtProgram.Clear();
            lblKart.Text = "Yeni öğrenci kartı";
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
            txtNumara.Text = kart.Numara;
            txtAd.Text = kart.AdSoyad;
            txtProgram.Text = kart.Program;
            lblKart.Text = "Öğrenci kartını düzenle";
            btnSil.Enabled = true;
        }

        private void Yeni(object sender, EventArgs e)
        {
            grdListe.ClearSelection();
            Bosalt();
            txtNumara.Focus();
        }

        private async void Yenile(object sender, EventArgs e) => await Ekran.Calistir(this, Yukle);
        private async void Kaydet(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            var kart = new Ogrenci
            {
                Id = seciliId,
                Numara = txtNumara.Text,
                AdSoyad = txtAd.Text,
                Program = txtProgram.Text
            };
            await Task.Run(() => depo.OgrenciKaydet(kart));
            await Yukle();
        });
        private async void Sil(object sender, EventArgs e)
        {
            int id = seciliId;
            if (id == 0 || !Ekran.Onay(this, txtAd.Text + " kartı silinsin mi?"))
                return;
            await Ekran.Calistir(this, async () =>
            {
                await Task.Run(() => depo.OgrenciSil(id));
                await Yukle();
            });
        }
    }
}
