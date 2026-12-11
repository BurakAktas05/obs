// Form üzerindeki değerler geçici bir profil oluşturur; doğrulama ve onaydan sonra saklanır.
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class KuralFormu : Form
    {
        private readonly AkademikDepo depo;
        public KuralFormu()
        {
            InitializeComponent();
        }

        public KuralFormu(AkademikDepo depo) : this()
        {
            this.depo = depo;
            Shown += async (s, e) => await Ekran.Calistir(this, async () =>
            {
                var p = await Task.Run(depo.ProfilOku);
                if (p != null)
                    Doldur(p);
            });
        }

        private void Doldur(KuralProfili p)
        {
            txtProfil.Text = p.Ad;
            txtOlcek.Text = p.Olcek;
            numVize.Value = p.VizeYuzdesi;
            numBaraj.Value = p.FinalBaraji;
            numKisi.Value = p.EnAzKisi;
            numGecme.Value = p.GecmeKatsayisi;
            numKredi.Value = p.HedefKredi;
            numAkts.Value = p.HedefAkts;
            numGano.Value = p.HedefGano;
        }

        private void Ornek(object sender, EventArgs e) => Doldur(KuralServisi.SunumOrnegi());
        private async void Kaydet(object sender, EventArgs e) => await Ekran.Calistir(this, async () =>
        {
            var p = new KuralProfili
            {
                Ad = txtProfil.Text,
                Olcek = txtOlcek.Text,
                VizeYuzdesi = numVize.Value,
                FinalBaraji = numBaraj.Value,
                EnAzKisi = (int)numKisi.Value,
                GecmeKatsayisi = numGecme.Value,
                HedefKredi = numKredi.Value,
                HedefAkts = numAkts.Value,
                HedefGano = numGano.Value
            };
            KuralServisi.Dogrula(p);
            if (!Ekran.Onay(this, "Bu profil bütün şubelerin hesaplamalarında kullanılsın mı?"))
                return;
            await Task.Run(() => depo.ProfilKaydet(p));
            DialogResult = DialogResult.OK;
        });
    }
}
