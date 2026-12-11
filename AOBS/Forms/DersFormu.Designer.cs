// Katalog kartı her dönem yeniden kullanılacak dersin kredi ve AKTS bilgisini tutar.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class DersFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblKart;
        private Label lblKod;
        private TextBox txtKod;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblKredi;
        private NumericUpDown numKredi;
        private Label lblAkts;
        private NumericUpDown numAkts;
        private Button btnKaydet;
        private Button btnYeni;
        private Button btnSil;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnYenile;
        private DataGridView grdListe;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblKart = new Label();
            this.lblKod = new Label();
            this.txtKod = new TextBox();
            this.lblAd = new Label();
            this.txtAd = new TextBox();
            this.lblKredi = new Label();
            this.numKredi = new NumericUpDown();
            this.lblAkts = new Label();
            this.numAkts = new NumericUpDown();
            this.btnKaydet = new Button();
            this.btnYeni = new Button();
            this.btnSil = new Button();
            this.lblAra = new Label();
            this.txtAra = new TextBox();
            this.btnYenile = new Button();
            this.grdListe = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numKredi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAkts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(980, 560);
            this.MinimumSize = new Size(980, 560);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "DersFormu";
            this.Text = "Ders kataloğu | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(980, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(932, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "Ders kataloğu";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(928, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Katalogdaki derslerin yerel kredi ve AKTS değerlerini yönetin.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblKart
            this.lblKart.Name = "lblKart";
            this.lblKart.Location = new Point(24, 100);
            this.lblKart.Size = new Size(300, 32);
            this.lblKart.TabIndex = 3;
            this.lblKart.Text = "Ders kartı";
            this.lblKart.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblKart.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKart);

            // lblKod
            this.lblKod.Name = "lblKod";
            this.lblKod.Location = new Point(24, 147);
            this.lblKod.Size = new Size(278, 20);
            this.lblKod.TabIndex = 4;
            this.lblKod.Text = "Ders kodu";
            this.lblKod.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKod);

            // txtKod
            this.txtKod.Name = "txtKod";
            this.txtKod.Location = new Point(24, 170);
            this.txtKod.Size = new Size(278, 27);
            this.txtKod.TabIndex = 5;
            this.txtKod.MaxLength = 24;
            this.Controls.Add(this.txtKod);

            // lblAd
            this.lblAd.Name = "lblAd";
            this.lblAd.Location = new Point(24, 210);
            this.lblAd.Size = new Size(278, 20);
            this.lblAd.TabIndex = 6;
            this.lblAd.Text = "Ders adı";
            this.lblAd.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAd);

            // txtAd
            this.txtAd.Name = "txtAd";
            this.txtAd.Location = new Point(24, 233);
            this.txtAd.Size = new Size(278, 27);
            this.txtAd.TabIndex = 7;
            this.txtAd.MaxLength = 100;
            this.Controls.Add(this.txtAd);

            // lblKredi
            this.lblKredi.Name = "lblKredi";
            this.lblKredi.Location = new Point(24, 273);
            this.lblKredi.Size = new Size(130, 20);
            this.lblKredi.TabIndex = 8;
            this.lblKredi.Text = "Yerel kredi";
            this.lblKredi.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKredi);

            // numKredi
            this.numKredi.Name = "numKredi";
            this.numKredi.Location = new Point(24, 296);
            this.numKredi.Size = new Size(130, 27);
            this.numKredi.TabIndex = 9;
            this.numKredi.Maximum = 999.99M;
            this.numKredi.Minimum = 0M;
            this.numKredi.DecimalPlaces = 2;
            this.Controls.Add(this.numKredi);

            // lblAkts
            this.lblAkts.Name = "lblAkts";
            this.lblAkts.Location = new Point(175, 273);
            this.lblAkts.Size = new Size(127, 20);
            this.lblAkts.TabIndex = 10;
            this.lblAkts.Text = "AKTS";
            this.lblAkts.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAkts);

            // numAkts
            this.numAkts.Name = "numAkts";
            this.numAkts.Location = new Point(175, 296);
            this.numAkts.Size = new Size(127, 27);
            this.numAkts.TabIndex = 11;
            this.numAkts.Maximum = 999.99M;
            this.numAkts.Minimum = 0M;
            this.numAkts.DecimalPlaces = 2;
            this.Controls.Add(this.numAkts);

            // btnKaydet
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Location = new Point(24, 350);
            this.btnKaydet.Size = new Size(278, 35);
            this.btnKaydet.TabIndex = 12;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.BackColor = Color.FromArgb(41, 81, 126);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnKaydet.Click += this.Kaydet;
            this.Controls.Add(this.btnKaydet);

            // btnYeni
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Location = new Point(24, 398);
            this.btnYeni.Size = new Size(132, 35);
            this.btnYeni.TabIndex = 13;
            this.btnYeni.Text = "Yeni kart";
            this.btnYeni.FlatStyle = FlatStyle.Flat;
            this.btnYeni.BackColor = Color.White;
            this.btnYeni.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnYeni.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnYeni.Click += this.Yeni;
            this.Controls.Add(this.btnYeni);

            // btnSil
            this.btnSil.Name = "btnSil";
            this.btnSil.Location = new Point(170, 398);
            this.btnSil.Size = new Size(132, 35);
            this.btnSil.TabIndex = 14;
            this.btnSil.Text = "Seçileni sil";
            this.btnSil.FlatStyle = FlatStyle.Flat;
            this.btnSil.BackColor = Color.White;
            this.btnSil.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnSil.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnSil.Click += this.Sil;
            this.Controls.Add(this.btnSil);

            // lblAra
            this.lblAra.Name = "lblAra";
            this.lblAra.Location = new Point(330, 105);
            this.lblAra.Size = new Size(465, 20);
            this.lblAra.TabIndex = 15;
            this.lblAra.Text = "Ders kodu veya adına göre ara";
            this.lblAra.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAra);

            // txtAra
            this.txtAra.Name = "txtAra";
            this.txtAra.Location = new Point(330, 128);
            this.txtAra.Size = new Size(465, 27);
            this.txtAra.TabIndex = 16;
            this.txtAra.MaxLength = 100;
            this.Controls.Add(this.txtAra);

            // btnYenile
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Location = new Point(816, 124);
            this.btnYenile.Size = new Size(140, 35);
            this.btnYenile.TabIndex = 17;
            this.btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.BackColor = Color.White;
            this.btnYenile.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnYenile.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnYenile.Click += this.Yenile;
            this.Controls.Add(this.btnYenile);

            // grdListe
            this.grdListe.Name = "grdListe";
            this.grdListe.Location = new Point(330, 176);
            this.grdListe.Size = new Size(626, 351);
            this.grdListe.TabIndex = 18;
            this.grdListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grdListe.ReadOnly = true;
            this.grdListe.AllowUserToAddRows = false;
            this.grdListe.AllowUserToDeleteRows = false;
            this.grdListe.MultiSelect = false;
            this.grdListe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grdListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.grdListe.RowHeadersVisible = false;
            this.grdListe.BackgroundColor = Color.White;
            this.grdListe.BorderStyle = BorderStyle.None;
            this.grdListe.EnableHeadersVisualStyles = false;
            this.grdListe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 242);
            this.grdListe.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(29, 49, 76);
            this.grdListe.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 251);
            this.grdListe.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 81, 126);
            this.grdListe.DefaultCellStyle.SelectionForeColor = Color.White;
            this.Controls.Add(this.grdListe);
            ((System.ComponentModel.ISupportInitialize)(this.numKredi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAkts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
