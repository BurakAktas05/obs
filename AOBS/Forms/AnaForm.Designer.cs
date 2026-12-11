// Ana pencere bağlantıyı tutar ve aynı depoyu işlem ekranlarına geçirir.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class AnaForm
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblBaglanti;
        private Button btnBaglanti;
        private Panel pnlKayit;
        private Label lblpnlKayit;
        private Button btnOgrenci;
        private Button btnDers;
        private Button btnKayit;
        private Panel pnlBasari;
        private Label lblpnlBasari;
        private Button btnKural;
        private Button btnNot;
        private Button btnTranskript;
        private Label lblOrnek;
        private Label lblOrnekAciklama;
        private Button btnOrnek;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblBaglanti = new Label();
            this.btnBaglanti = new Button();
            this.pnlKayit = new Panel();
            this.lblpnlKayit = new Label();
            this.btnOgrenci = new Button();
            this.btnDers = new Button();
            this.btnKayit = new Button();
            this.pnlBasari = new Panel();
            this.lblpnlBasari = new Label();
            this.btnKural = new Button();
            this.btnNot = new Button();
            this.btnTranskript = new Button();
            this.lblOrnek = new Label();
            this.lblOrnekAciklama = new Label();
            this.btnOrnek = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(900, 540);
            this.MinimumSize = new Size(900, 540);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "AnaForm";
            this.Text = "AÖBS  /  Akademik kayıt masası | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(900, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(852, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "AÖBS  /  Akademik kayıt masası";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(848, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Akademik Öğrenci Bilgi Sistemi";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblBaglanti
            this.lblBaglanti.Name = "lblBaglanti";
            this.lblBaglanti.Location = new Point(26, 105);
            this.lblBaglanti.Size = new Size(600, 36);
            this.lblBaglanti.TabIndex = 3;
            this.lblBaglanti.Text = "Oturum açıldığında SQL Server bağlantısını seçin.";
            this.lblBaglanti.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblBaglanti);

            // btnBaglanti
            this.btnBaglanti.Name = "btnBaglanti";
            this.btnBaglanti.Location = new Point(666, 104);
            this.btnBaglanti.Size = new Size(208, 35);
            this.btnBaglanti.TabIndex = 4;
            this.btnBaglanti.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBaglanti.Text = "Veritabanı bağlantısı";
            this.btnBaglanti.FlatStyle = FlatStyle.Flat;
            this.btnBaglanti.BackColor = Color.FromArgb(41, 81, 126);
            this.btnBaglanti.ForeColor = Color.White;
            this.btnBaglanti.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnBaglanti.Click += this.BaglantiAc;
            this.Controls.Add(this.btnBaglanti);

            // pnlKayit
            this.pnlKayit.Name = "pnlKayit";
            this.pnlKayit.Location = new Point(26, 162);
            this.pnlKayit.Size = new Size(408, 214);
            this.pnlKayit.TabIndex = 5;
            this.pnlKayit.BackColor = Color.White;
            this.Controls.Add(this.pnlKayit);

            // lblpnlKayit
            this.lblpnlKayit.Name = "lblpnlKayit";
            this.lblpnlKayit.Location = new Point(16, 10);
            this.lblpnlKayit.Size = new Size(378, 34);
            this.lblpnlKayit.TabIndex = 6;
            this.lblpnlKayit.Text = "Öğrenci işleri";
            this.lblpnlKayit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblpnlKayit.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlKayit.Controls.Add(this.lblpnlKayit);

            // btnOgrenci
            this.btnOgrenci.Name = "btnOgrenci";
            this.btnOgrenci.Location = new Point(17, 54);
            this.btnOgrenci.Size = new Size(374, 35);
            this.btnOgrenci.TabIndex = 7;
            this.btnOgrenci.Text = "Öğrenci kartları";
            this.btnOgrenci.FlatStyle = FlatStyle.Flat;
            this.btnOgrenci.BackColor = Color.White;
            this.btnOgrenci.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnOgrenci.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnOgrenci.Click += this.OgrenciAc;
            this.pnlKayit.Controls.Add(this.btnOgrenci);

            // btnDers
            this.btnDers.Name = "btnDers";
            this.btnDers.Location = new Point(17, 102);
            this.btnDers.Size = new Size(374, 35);
            this.btnDers.TabIndex = 8;
            this.btnDers.Text = "Ders kataloğu";
            this.btnDers.FlatStyle = FlatStyle.Flat;
            this.btnDers.BackColor = Color.White;
            this.btnDers.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnDers.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnDers.Click += this.DersAc;
            this.pnlKayit.Controls.Add(this.btnDers);

            // btnKayit
            this.btnKayit.Name = "btnKayit";
            this.btnKayit.Location = new Point(17, 150);
            this.btnKayit.Size = new Size(374, 35);
            this.btnKayit.TabIndex = 9;
            this.btnKayit.Text = "Dönem, şube ve ders kaydı";
            this.btnKayit.FlatStyle = FlatStyle.Flat;
            this.btnKayit.BackColor = Color.White;
            this.btnKayit.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnKayit.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnKayit.Click += this.KayitAc;
            this.pnlKayit.Controls.Add(this.btnKayit);

            // pnlBasari
            this.pnlBasari.Name = "pnlBasari";
            this.pnlBasari.Location = new Point(466, 162);
            this.pnlBasari.Size = new Size(408, 214);
            this.pnlBasari.TabIndex = 10;
            this.pnlBasari.BackColor = Color.White;
            this.Controls.Add(this.pnlBasari);

            // lblpnlBasari
            this.lblpnlBasari.Name = "lblpnlBasari";
            this.lblpnlBasari.Location = new Point(16, 10);
            this.lblpnlBasari.Size = new Size(378, 34);
            this.lblpnlBasari.TabIndex = 11;
            this.lblpnlBasari.Text = "Ölçme ve değerlendirme";
            this.lblpnlBasari.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblpnlBasari.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlBasari.Controls.Add(this.lblpnlBasari);

            // btnKural
            this.btnKural.Name = "btnKural";
            this.btnKural.Location = new Point(17, 54);
            this.btnKural.Size = new Size(374, 35);
            this.btnKural.TabIndex = 12;
            this.btnKural.Text = "Kural profili";
            this.btnKural.FlatStyle = FlatStyle.Flat;
            this.btnKural.BackColor = Color.White;
            this.btnKural.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnKural.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnKural.Click += this.KuralAc;
            this.pnlBasari.Controls.Add(this.btnKural);

            // btnNot
            this.btnNot.Name = "btnNot";
            this.btnNot.Location = new Point(17, 102);
            this.btnNot.Size = new Size(374, 35);
            this.btnNot.TabIndex = 13;
            this.btnNot.Text = "Şube not defteri";
            this.btnNot.FlatStyle = FlatStyle.Flat;
            this.btnNot.BackColor = Color.White;
            this.btnNot.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnNot.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnNot.Click += this.NotAc;
            this.pnlBasari.Controls.Add(this.btnNot);

            // btnTranskript
            this.btnTranskript.Name = "btnTranskript";
            this.btnTranskript.Location = new Point(17, 150);
            this.btnTranskript.Size = new Size(374, 35);
            this.btnTranskript.TabIndex = 14;
            this.btnTranskript.Text = "Transkript ve mezuniyet";
            this.btnTranskript.FlatStyle = FlatStyle.Flat;
            this.btnTranskript.BackColor = Color.White;
            this.btnTranskript.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnTranskript.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnTranskript.Click += this.TranskriptAc;
            this.pnlBasari.Controls.Add(this.btnTranskript);

            // lblOrnek
            this.lblOrnek.Name = "lblOrnek";
            this.lblOrnek.Location = new Point(26, 397);
            this.lblOrnek.Size = new Size(450, 32);
            this.lblOrnek.TabIndex = 15;
            this.lblOrnek.Text = "Örnek öğrenci dosyası";
            this.lblOrnek.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblOrnek.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOrnek);

            // lblOrnekAciklama
            this.lblOrnekAciklama.Name = "lblOrnekAciklama";
            this.lblOrnekAciklama.Location = new Point(26, 436);
            this.lblOrnekAciklama.Size = new Size(590, 50);
            this.lblOrnekAciklama.TabIndex = 16;
            this.lblOrnekAciklama.Text = "İki dönem, bir ders tekrarı ve bir final barajının transkripte etkisi.";
            this.lblOrnekAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOrnekAciklama);

            // btnOrnek
            this.btnOrnek.Name = "btnOrnek";
            this.btnOrnek.Location = new Point(648, 430);
            this.btnOrnek.Size = new Size(226, 35);
            this.btnOrnek.TabIndex = 17;
            this.btnOrnek.Text = "Örnek transkripti incele";
            this.btnOrnek.FlatStyle = FlatStyle.Flat;
            this.btnOrnek.BackColor = Color.White;
            this.btnOrnek.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnOrnek.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnOrnek.Click += this.OrnekAc;
            this.Controls.Add(this.btnOrnek);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
