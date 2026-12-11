// Öğrenci seçildiğinde kart dolarken yeni kart modunda kimlik sıfırlanır.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class OgrenciFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblKart;
        private Label lblNumara;
        private TextBox txtNumara;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblProgram;
        private TextBox txtProgram;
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
            this.lblNumara = new Label();
            this.txtNumara = new TextBox();
            this.lblAd = new Label();
            this.txtAd = new TextBox();
            this.lblProgram = new Label();
            this.txtProgram = new TextBox();
            this.btnKaydet = new Button();
            this.btnYeni = new Button();
            this.btnSil = new Button();
            this.lblAra = new Label();
            this.txtAra = new TextBox();
            this.btnYenile = new Button();
            this.grdListe = new DataGridView();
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
            this.Name = "OgrenciFormu";
            this.Text = "Öğrenci kartları | AÖBS";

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
            this.lblSayfaBasligi.Text = "Öğrenci kartları";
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
            this.lblAciklama.Text = "Bir öğrenciyi seçerek kartını düzenleyin veya yeni kayıt açın.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblKart
            this.lblKart.Name = "lblKart";
            this.lblKart.Location = new Point(24, 100);
            this.lblKart.Size = new Size(300, 32);
            this.lblKart.TabIndex = 3;
            this.lblKart.Text = "Öğrenci kartı";
            this.lblKart.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblKart.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKart);

            // lblNumara
            this.lblNumara.Name = "lblNumara";
            this.lblNumara.Location = new Point(24, 147);
            this.lblNumara.Size = new Size(278, 20);
            this.lblNumara.TabIndex = 4;
            this.lblNumara.Text = "Öğrenci numarası";
            this.lblNumara.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblNumara);

            // txtNumara
            this.txtNumara.Name = "txtNumara";
            this.txtNumara.Location = new Point(24, 170);
            this.txtNumara.Size = new Size(278, 27);
            this.txtNumara.TabIndex = 5;
            this.txtNumara.MaxLength = 24;
            this.Controls.Add(this.txtNumara);

            // lblAd
            this.lblAd.Name = "lblAd";
            this.lblAd.Location = new Point(24, 210);
            this.lblAd.Size = new Size(278, 20);
            this.lblAd.TabIndex = 6;
            this.lblAd.Text = "Ad soyad";
            this.lblAd.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAd);

            // txtAd
            this.txtAd.Name = "txtAd";
            this.txtAd.Location = new Point(24, 233);
            this.txtAd.Size = new Size(278, 27);
            this.txtAd.TabIndex = 7;
            this.txtAd.MaxLength = 100;
            this.Controls.Add(this.txtAd);

            // lblProgram
            this.lblProgram.Name = "lblProgram";
            this.lblProgram.Location = new Point(24, 273);
            this.lblProgram.Size = new Size(278, 20);
            this.lblProgram.TabIndex = 8;
            this.lblProgram.Text = "Program";
            this.lblProgram.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblProgram);

            // txtProgram
            this.txtProgram.Name = "txtProgram";
            this.txtProgram.Location = new Point(24, 296);
            this.txtProgram.Size = new Size(278, 27);
            this.txtProgram.TabIndex = 9;
            this.txtProgram.MaxLength = 100;
            this.Controls.Add(this.txtProgram);

            // btnKaydet
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Location = new Point(24, 350);
            this.btnKaydet.Size = new Size(278, 35);
            this.btnKaydet.TabIndex = 10;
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
            this.btnYeni.TabIndex = 11;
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
            this.btnSil.TabIndex = 12;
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
            this.lblAra.TabIndex = 13;
            this.lblAra.Text = "Numara, ad veya programa göre ara";
            this.lblAra.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAra);

            // txtAra
            this.txtAra.Name = "txtAra";
            this.txtAra.Location = new Point(330, 128);
            this.txtAra.Size = new Size(465, 27);
            this.txtAra.TabIndex = 14;
            this.txtAra.MaxLength = 100;
            this.Controls.Add(this.txtAra);

            // btnYenile
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Location = new Point(816, 124);
            this.btnYenile.Size = new Size(140, 35);
            this.btnYenile.TabIndex = 15;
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
            this.grdListe.TabIndex = 16;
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
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
