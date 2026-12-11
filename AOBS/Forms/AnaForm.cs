// Ana pencere bağlantıyı tutar ve aynı depoyu işlem ekranlarına geçirir.
using System;
using System.Windows.Forms;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class AnaForm : Form
    {
        private AkademikDepo depo;
        public AnaForm()
        {
            InitializeComponent();
            BaglantiGoster();
        }

        // Veri gerektiren düğmeler ancak depo hazır olduğunda etkinleşir.
        private void BaglantiGoster()
        {
            bool hazir = depo != null;
            btnOgrenci.Enabled = btnDers.Enabled = btnKayit.Enabled = btnKural.Enabled = btnNot.Enabled = btnTranskript.Enabled = hazir;
            lblBaglanti.Text = hazir ? "Bağlı  ·  " + depo.Sunucu + "  /  AOBS" : "Kayıt işlemleri için veritabanına bağlanın.";
        }

        private void BaglantiAc(object sender, EventArgs e)
        {
            using var form = new BaglantiFormu();
            if (depo != null)
                form.Sunucu = depo.Sunucu;
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                depo = form.Depo;
                BaglantiGoster();
            }
        }

        private void Goster(Form form)
        {
            using (form)
                form.ShowDialog(this);
        }

        private void OgrenciAc(object sender, EventArgs e) => Goster(new OgrenciFormu(depo));
        private void DersAc(object sender, EventArgs e) => Goster(new DersFormu(depo));
        private void KayitAc(object sender, EventArgs e) => Goster(new DersKayitFormu(depo));
        private void KuralAc(object sender, EventArgs e) => Goster(new KuralFormu(depo));
        private void NotAc(object sender, EventArgs e) => Goster(new NotGirisFormu(depo));
        private void TranskriptAc(object sender, EventArgs e) => Goster(new TranskriptFormu(depo));
        private void OrnekAc(object sender, EventArgs e) => Goster(TranskriptFormu.OrnekDosya());
    }
}
