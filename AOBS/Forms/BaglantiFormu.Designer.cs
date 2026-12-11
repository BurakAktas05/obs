// Şemayı doğrulamadan ana pencereye kullanılabilir bir bağlantı teslim edilmez.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class BaglantiFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblYardim;
        private Button btnKur;
        private Button btnBaglan;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblSunucu = new Label();
            this.txtSunucu = new TextBox();
            this.lblYardim = new Label();
            this.btnKur = new Button();
            this.btnBaglan = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(670, 360);
            this.MinimumSize = new Size(670, 360);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "BaglantiFormu";
            this.Text = "Veritabanı bağlantısı | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(670, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(622, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "Veritabanı bağlantısı";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(618, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Windows hesabınızla bir Microsoft SQL Server örneğine bağlanın.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblSunucu
            this.lblSunucu.Name = "lblSunucu";
            this.lblSunucu.Location = new Point(26, 115);
            this.lblSunucu.Size = new Size(610, 20);
            this.lblSunucu.TabIndex = 3;
            this.lblSunucu.Text = "SQL Server örneği";
            this.lblSunucu.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblSunucu);

            // txtSunucu
            this.txtSunucu.Name = "txtSunucu";
            this.txtSunucu.Location = new Point(26, 138);
            this.txtSunucu.Size = new Size(610, 27);
            this.txtSunucu.TabIndex = 4;
            this.txtSunucu.MaxLength = 180;
            this.Controls.Add(this.txtSunucu);

            // lblYardim
            this.lblYardim.Name = "lblYardim";
            this.lblYardim.Location = new Point(26, 180);
            this.lblYardim.Size = new Size(610, 55);
            this.lblYardim.TabIndex = 5;
            this.lblYardim.Text = "Mevcut AOBS veritabanı için Bağlan’ı seçin. İlk kurulum, seçilen sunucuda AOBS veritabanını ve tablolarını oluşturur.";
            this.lblYardim.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblYardim);

            // btnKur
            this.btnKur.Name = "btnKur";
            this.btnKur.Location = new Point(26, 260);
            this.btnKur.Size = new Size(200, 35);
            this.btnKur.TabIndex = 6;
            this.btnKur.Text = "İlk kurulumu yap";
            this.btnKur.FlatStyle = FlatStyle.Flat;
            this.btnKur.BackColor = Color.White;
            this.btnKur.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnKur.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnKur.Click += this.Kur;
            this.Controls.Add(this.btnKur);

            // btnBaglan
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Location = new Point(432, 260);
            this.btnBaglan.Size = new Size(205, 35);
            this.btnBaglan.TabIndex = 7;
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.FlatStyle = FlatStyle.Flat;
            this.btnBaglan.BackColor = Color.FromArgb(41, 81, 126);
            this.btnBaglan.ForeColor = Color.White;
            this.btnBaglan.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnBaglan.Click += this.Baglan;
            this.Controls.Add(this.btnBaglan);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
