// Şube, katalog dersini belirli yıl ve döneme bağlar. Öğrenci bu şubeye kaydolur.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class DersKayitFormu : Form
    {
        private readonly AkademikDepo depo;
        private List<DersKaydi> kayitlar = new List<DersKaydi>();
        public DersKayitFormu()
        {
            InitializeComponent();
        }

        public DersKayitFormu(AkademikDepo depo) : this()
        {
            this.depo = depo;
            cmbDonem.Items.AddRange(new object[] { "Güz", "Bahar", "Yaz" });
            cmbDonem.SelectedIndex = 0;
            numYil.Value = DateTime.Today.Year;
            Shown += Yenile;
            cmbAcilan.SelectedIndexChanged += async (s, e) => await Ekran.Calistir(this, Listele);
        }

        // Görüntülenecek satırları hazırlar ve tabloyu güncel seçime göre doldurur.
        private async Task Listele()
        {
            var sube = cmbAcilan.SelectedItem as AcilanDers;
            kayitlar = sube == null ? new List<DersKaydi>() : await Task.Run(() => depo.Kayitlar(acilan: sube.Id));
            Ekran.Tablo(grdListe, kayitlar.Select(k => new { k.Id, Öğrenci = k.Ogrenci, Ders = k.Kod, k.Notlar.Vize, k.Notlar.Final }).ToList());
        }

        // Liste yenilendiğinde mümkünse aynı şubeyi seçili tut.
        private async Task SubeleriYukle(int? secim = null)
        {
            var subeler = await Task.Run(depo.Subeler);
            cmbAcilan.DataSource = subeler;
            if (secim.HasValue && subeler.Any(s => s.Id == secim))
                cmbAcilan.SelectedItem = subeler.First(s => s.Id == secim);
            await Listele();
        }

        private async void Yenile(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int? secim = (cmbAcilan.SelectedItem as AcilanDers)?.Id;
            cmbDers.DataSource = await Task.Run(depo.Dersler);
            cmbOgrenci.DataSource = await Task.Run(depo.Ogrenciler);
            await SubeleriYukle(secim);
        });
        private async void SubeAc(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int ders = Ekran.Sec<Ders>(cmbDers).Id;
            int yil = (int)numYil.Value, donem = cmbDonem.SelectedIndex + 1;
            string sube = txtSube.Text;
            int id = await Task.Run(() => depo.SubeAc(ders, yil, donem, sube));
            await SubeleriYukle(id);
        });
        private async void Kaydet(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int o = Ekran.Sec<Ogrenci>(cmbOgrenci).Id, a = Ekran.Sec<AcilanDers>(cmbAcilan).Id;
            await Task.Run(() => depo.Kaydet(o, a));
            await Listele();
        });
        private async void Cikar(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            int id = Ekran.SeciliId(grdListe);
            var kayit = kayitlar.First(k => k.Id == id);
            if (kayit.Notlar.Vize.HasValue || kayit.Notlar.Final.HasValue)
                throw new InvalidOperationException("Sınav notu bulunan kayıt çıkarılamaz.");
            if (!Ekran.Onay(this, kayit.Ogrenci + " bu şubeden çıkarılsın mı?"))
                return;
            await Task.Run(() => depo.KaydiCikar(id, kayit.Surum));
            await Listele();
        });
    }
}
