// Form üzerindeki değerler geçici bir profil oluşturur; doğrulama ve onaydan sonra saklanır.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class KuralFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblProfil;
        private TextBox txtProfil;
        private Label lblVize;
        private NumericUpDown numVize;
        private Label lblBaraj;
        private NumericUpDown numBaraj;
        private Label lblKisi;
        private NumericUpDown numKisi;
        private Label lblGecme;
        private NumericUpDown numGecme;
        private Label lblHedef;
        private Label lblKredi;
        private NumericUpDown numKredi;
        private Label lblAkts;
        private NumericUpDown numAkts;
        private Label lblGano;
        private NumericUpDown numGano;
        private Label lblOlcek;
        private Label lblOlcekBilgi;
        private TextBox txtOlcek;
        private Label lblYontem;
        private Label lblTekrar;
        private Button btnOrnek;
        private Button btnKaydet;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblProfil = new Label();
            this.txtProfil = new TextBox();
            this.lblVize = new Label();
            this.numVize = new NumericUpDown();
            this.lblBaraj = new Label();
            this.numBaraj = new NumericUpDown();
            this.lblKisi = new Label();
            this.numKisi = new NumericUpDown();
            this.lblGecme = new Label();
            this.numGecme = new NumericUpDown();
            this.lblHedef = new Label();
            this.lblKredi = new Label();
            this.numKredi = new NumericUpDown();
            this.lblAkts = new Label();
            this.numAkts = new NumericUpDown();
            this.lblGano = new Label();
            this.numGano = new NumericUpDown();
            this.lblOlcek = new Label();
            this.lblOlcekBilgi = new Label();
            this.txtOlcek = new TextBox();
            this.lblYontem = new Label();
            this.lblTekrar = new Label();
            this.btnOrnek = new Button();
            this.btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.numVize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBaraj)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGecme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKredi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAkts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGano)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(1000, 670);
            this.MinimumSize = new Size(1000, 670);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "KuralFormu";
            this.Text = "Kural profili | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(1000, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(952, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "Kural profili";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(948, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Bu akademik simülasyonda kayıtlı bütün sonuçlar etkin profile göre yeniden hesaplanır.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblProfil
            this.lblProfil.Name = "lblProfil";
            this.lblProfil.Location = new Point(24, 102);
            this.lblProfil.Size = new Size(465, 20);
            this.lblProfil.TabIndex = 3;
            this.lblProfil.Text = "Profil adı / kaynak";
            this.lblProfil.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblProfil);

            // txtProfil
            this.txtProfil.Name = "txtProfil";
            this.txtProfil.Location = new Point(24, 125);
            this.txtProfil.Size = new Size(465, 27);
            this.txtProfil.TabIndex = 4;
            this.txtProfil.MaxLength = 120;
            this.Controls.Add(this.txtProfil);

            // lblVize
            this.lblVize.Name = "lblVize";
            this.lblVize.Location = new Point(24, 164);
            this.lblVize.Size = new Size(218, 20);
            this.lblVize.TabIndex = 5;
            this.lblVize.Text = "Vize ağırlığı (%)";
            this.lblVize.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblVize);

            // numVize
            this.numVize.Name = "numVize";
            this.numVize.Location = new Point(24, 187);
            this.numVize.Size = new Size(218, 27);
            this.numVize.TabIndex = 6;
            this.numVize.Maximum = 100M;
            this.numVize.Minimum = 0M;
            this.numVize.DecimalPlaces = 2;
            this.Controls.Add(this.numVize);

            // lblBaraj
            this.lblBaraj.Name = "lblBaraj";
            this.lblBaraj.Location = new Point(258, 164);
            this.lblBaraj.Size = new Size(231, 20);
            this.lblBaraj.TabIndex = 7;
            this.lblBaraj.Text = "Final barajı (100 üzerinden)";
            this.lblBaraj.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblBaraj);

            // numBaraj
            this.numBaraj.Name = "numBaraj";
            this.numBaraj.Location = new Point(258, 187);
            this.numBaraj.Size = new Size(231, 27);
            this.numBaraj.TabIndex = 8;
            this.numBaraj.Maximum = 100M;
            this.numBaraj.Minimum = 0M;
            this.numBaraj.DecimalPlaces = 2;
            this.Controls.Add(this.numBaraj);

            // lblKisi
            this.lblKisi.Name = "lblKisi";
            this.lblKisi.Location = new Point(24, 226);
            this.lblKisi.Size = new Size(218, 20);
            this.lblKisi.TabIndex = 9;
            this.lblKisi.Text = "Bağıl için en az kişi";
            this.lblKisi.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKisi);

            // numKisi
            this.numKisi.Name = "numKisi";
            this.numKisi.Location = new Point(24, 249);
            this.numKisi.Size = new Size(218, 27);
            this.numKisi.TabIndex = 10;
            this.numKisi.Maximum = 10000M;
            this.numKisi.Minimum = 2M;
            this.numKisi.DecimalPlaces = 0;
            this.Controls.Add(this.numKisi);

            // lblGecme
            this.lblGecme.Name = "lblGecme";
            this.lblGecme.Location = new Point(258, 226);
            this.lblGecme.Size = new Size(231, 20);
            this.lblGecme.TabIndex = 11;
            this.lblGecme.Text = "Geçme katsayısı";
            this.lblGecme.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblGecme);

            // numGecme
            this.numGecme.Name = "numGecme";
            this.numGecme.Location = new Point(258, 249);
            this.numGecme.Size = new Size(231, 27);
            this.numGecme.TabIndex = 12;
            this.numGecme.Maximum = 4M;
            this.numGecme.Minimum = 0M;
            this.numGecme.DecimalPlaces = 2;
            this.Controls.Add(this.numGecme);

            // lblHedef
            this.lblHedef.Name = "lblHedef";
            this.lblHedef.Location = new Point(24, 299);
            this.lblHedef.Size = new Size(465, 32);
            this.lblHedef.TabIndex = 13;
            this.lblHedef.Text = "Mezuniyet hedefleri";
            this.lblHedef.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblHedef.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblHedef);

            // lblKredi
            this.lblKredi.Name = "lblKredi";
            this.lblKredi.Location = new Point(24, 341);
            this.lblKredi.Size = new Size(218, 20);
            this.lblKredi.TabIndex = 14;
            this.lblKredi.Text = "Kazanılmış yerel kredi";
            this.lblKredi.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKredi);

            // numKredi
            this.numKredi.Name = "numKredi";
            this.numKredi.Location = new Point(24, 364);
            this.numKredi.Size = new Size(218, 27);
            this.numKredi.TabIndex = 15;
            this.numKredi.Maximum = 99999M;
            this.numKredi.Minimum = 0M;
            this.numKredi.DecimalPlaces = 2;
            this.Controls.Add(this.numKredi);

            // lblAkts
            this.lblAkts.Name = "lblAkts";
            this.lblAkts.Location = new Point(258, 341);
            this.lblAkts.Size = new Size(231, 20);
            this.lblAkts.TabIndex = 16;
            this.lblAkts.Text = "Kazanılmış AKTS";
            this.lblAkts.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAkts);

            // numAkts
            this.numAkts.Name = "numAkts";
            this.numAkts.Location = new Point(258, 364);
            this.numAkts.Size = new Size(231, 27);
            this.numAkts.TabIndex = 17;
            this.numAkts.Maximum = 99999M;
            this.numAkts.Minimum = 0M;
            this.numAkts.DecimalPlaces = 2;
            this.Controls.Add(this.numAkts);

            // lblGano
            this.lblGano.Name = "lblGano";
            this.lblGano.Location = new Point(24, 404);
            this.lblGano.Size = new Size(218, 20);
            this.lblGano.TabIndex = 18;
            this.lblGano.Text = "En düşük GANO";
            this.lblGano.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblGano);

            // numGano
            this.numGano.Name = "numGano";
            this.numGano.Location = new Point(24, 427);
            this.numGano.Size = new Size(218, 27);
            this.numGano.TabIndex = 19;
            this.numGano.Maximum = 4M;
            this.numGano.Minimum = 0M;
            this.numGano.DecimalPlaces = 2;
            this.Controls.Add(this.numGano);

            // lblOlcek
            this.lblOlcek.Name = "lblOlcek";
            this.lblOlcek.Location = new Point(520, 102);
            this.lblOlcek.Size = new Size(450, 32);
            this.lblOlcek.TabIndex = 20;
            this.lblOlcek.Text = "Harf ölçeği";
            this.lblOlcek.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblOlcek.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOlcek);

            // lblOlcekBilgi
            this.lblOlcekBilgi.Name = "lblOlcekBilgi";
            this.lblOlcekBilgi.Location = new Point(520, 140);
            this.lblOlcekBilgi.Size = new Size(450, 42);
            this.lblOlcekBilgi.TabIndex = 21;
            this.lblOlcekBilgi.Text = "Her satır: harf ; katsayı ; mutlak alt sınır ; z alt sınırı";
            this.lblOlcekBilgi.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOlcekBilgi);

            // txtOlcek
            this.txtOlcek.Name = "txtOlcek";
            this.txtOlcek.Location = new Point(520, 192);
            this.txtOlcek.Size = new Size(451, 208);
            this.txtOlcek.TabIndex = 22;
            this.txtOlcek.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtOlcek.MaxLength = 2000;
            this.txtOlcek.Multiline = true;
            this.txtOlcek.ScrollBars = ScrollBars.Vertical;
            this.txtOlcek.WordWrap = false;
            this.Controls.Add(this.txtOlcek);

            // lblYontem
            this.lblYontem.Name = "lblYontem";
            this.lblYontem.Location = new Point(520, 411);
            this.lblYontem.Size = new Size(451, 98);
            this.lblYontem.TabIndex = 23;
            this.lblYontem.Text = "Final ağırlığı = 100 − vize ağırlığı. Tam notlu sınıf küçükse veya sapma sıfırsa mutlak ölçek kullanılır. Baraj altı ve en düşük z değerleri son harfe atanır.";
            this.lblYontem.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblYontem);

            // lblTekrar
            this.lblTekrar.Name = "lblTekrar";
            this.lblTekrar.Location = new Point(24, 473);
            this.lblTekrar.Size = new Size(465, 82);
            this.lblTekrar.TabIndex = 24;
            this.lblTekrar.Text = "GANO yerel krediyle ağırlıklandırılır. Tekrarda son tamamlanmış deneme kullanılır. Kazanılan kredi ve AKTS her ders için bir kez sayılır.";
            this.lblTekrar.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblTekrar);

            // btnOrnek
            this.btnOrnek.Name = "btnOrnek";
            this.btnOrnek.Location = new Point(24, 589);
            this.btnOrnek.Size = new Size(309, 35);
            this.btnOrnek.TabIndex = 25;
            this.btnOrnek.Text = "Kurmaca sunum profilini doldur";
            this.btnOrnek.FlatStyle = FlatStyle.Flat;
            this.btnOrnek.BackColor = Color.White;
            this.btnOrnek.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnOrnek.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnOrnek.Click += this.Ornek;
            this.Controls.Add(this.btnOrnek);

            // btnKaydet
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Location = new Point(762, 589);
            this.btnKaydet.Size = new Size(210, 35);
            this.btnKaydet.TabIndex = 26;
            this.btnKaydet.Text = "Profili kaydet";
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.BackColor = Color.FromArgb(41, 81, 126);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnKaydet.Click += this.Kaydet;
            this.Controls.Add(this.btnKaydet);
            ((System.ComponentModel.ISupportInitialize)(this.numVize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBaraj)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGecme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKredi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAkts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGano)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
