// Şemayı doğrulamadan ana pencereye kullanılabilir bir bağlantı teslim edilmez.
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class BaglantiFormu : Form
    {
        public AkademikDepo Depo { get; private set; }
        public string Sunucu { get => txtSunucu.Text; set => txtSunucu.Text = value; }

        public BaglantiFormu()
        {
            InitializeComponent();
            Sunucu = Environment.GetEnvironmentVariable("AOBS_DOCKER_SERVER") ?? @"(localdb)\MSSQLLocalDB";
            if (Environment.GetEnvironmentVariable("AOBS_DOCKER_SERVER") != null)
                lblAciklama.Text = "Örnek SQL Server hazır olduğunda Bağlan düğmesini seçin.";
        }

        private async void Baglan(object sender, EventArgs e) => await BaglantiyiAc(false);
        private async void Kur(object sender, EventArgs e)
        {
            if (Ekran.Onay(this, Sunucu + " üzerinde AOBS şeması kurulsun mu?"))
                await BaglantiyiAc(true);
        }

        // Onaylanmış bağlantı, SQL işlemi başarıyla tamamlandıktan sonra ana forma iletilir.
        private Task BaglantiyiAc(bool kur) => Ekran.Calistir(this, async () =>
        {
            var aday = new AkademikDepo(Sunucu);
            await Task.Run(() =>
            {
                if (kur)
                    aday.Kur();
                else
                    aday.SemaDogrula();
            });
            Depo = aday;
            DialogResult = DialogResult.OK;
        });
    }
}
