// Şube, katalog dersini belirli yıl ve döneme bağlar. Öğrenci bu şubeye kaydolur.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class DersKayitFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblYeniSube;
        private Label lblDers;
        private ComboBox cmbDers;
        private Label lblYil;
        private NumericUpDown numYil;
        private Label lblDonem;
        private ComboBox cmbDonem;
        private Label lblSube;
        private TextBox txtSube;
        private Button btnAc;
        private Label lblAcilan;
        private ComboBox cmbAcilan;
        private Label lblOgrenci;
        private ComboBox cmbOgrenci;
        private Button btnKayit;
        private DataGridView grdListe;
        private Button btnCikar;
        private Button btnYenile;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblYeniSube = new Label();
            this.lblDers = new Label();
            this.cmbDers = new ComboBox();
            this.lblYil = new Label();
            this.numYil = new NumericUpDown();
            this.lblDonem = new Label();
            this.cmbDonem = new ComboBox();
            this.lblSube = new Label();
            this.txtSube = new TextBox();
            this.btnAc = new Button();
            this.lblAcilan = new Label();
            this.cmbAcilan = new ComboBox();
            this.lblOgrenci = new Label();
            this.cmbOgrenci = new ComboBox();
            this.btnKayit = new Button();
            this.grdListe = new DataGridView();
            this.btnCikar = new Button();
            this.btnYenile = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.numYil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(1040, 610);
            this.MinimumSize = new Size(1040, 610);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "DersKayitFormu";
            this.Text = "Dönem, şube ve ders kaydı | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(1040, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(992, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "Dönem, şube ve ders kaydı";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(988, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Önce katalogdaki dersi bir dönemde açın, ardından şubeye öğrenci kaydedin.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblYeniSube
            this.lblYeniSube.Name = "lblYeniSube";
            this.lblYeniSube.Location = new Point(24, 100);
            this.lblYeniSube.Size = new Size(280, 32);
            this.lblYeniSube.TabIndex = 3;
            this.lblYeniSube.Text = "Şube aç";
            this.lblYeniSube.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblYeniSube.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblYeniSube);

            // lblDers
            this.lblDers.Name = "lblDers";
            this.lblDers.Location = new Point(24, 145);
            this.lblDers.Size = new Size(275, 20);
            this.lblDers.TabIndex = 4;
            this.lblDers.Text = "Katalog dersi";
            this.lblDers.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblDers);

            // cmbDers
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Location = new Point(24, 168);
            this.cmbDers.Size = new Size(275, 27);
            this.cmbDers.TabIndex = 5;
            this.cmbDers.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbDers);

            // lblYil
            this.lblYil.Name = "lblYil";
            this.lblYil.Location = new Point(24, 207);
            this.lblYil.Size = new Size(132, 20);
            this.lblYil.TabIndex = 6;
            this.lblYil.Text = "Başlangıç yılı";
            this.lblYil.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblYil);

            // numYil
            this.numYil.Name = "numYil";
            this.numYil.Location = new Point(24, 230);
            this.numYil.Size = new Size(132, 27);
            this.numYil.TabIndex = 7;
            this.numYil.Maximum = 2199M;
            this.numYil.Minimum = 1900M;
            this.numYil.DecimalPlaces = 0;
            this.Controls.Add(this.numYil);

            // lblDonem
            this.lblDonem.Name = "lblDonem";
            this.lblDonem.Location = new Point(171, 207);
            this.lblDonem.Size = new Size(128, 20);
            this.lblDonem.TabIndex = 8;
            this.lblDonem.Text = "Dönem";
            this.lblDonem.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblDonem);

            // cmbDonem
            this.cmbDonem.Name = "cmbDonem";
            this.cmbDonem.Location = new Point(171, 230);
            this.cmbDonem.Size = new Size(128, 27);
            this.cmbDonem.TabIndex = 9;
            this.cmbDonem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbDonem);

            // lblSube
            this.lblSube.Name = "lblSube";
            this.lblSube.Location = new Point(24, 269);
            this.lblSube.Size = new Size(275, 20);
            this.lblSube.TabIndex = 10;
            this.lblSube.Text = "Şube adı";
            this.lblSube.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblSube);

            // txtSube
            this.txtSube.Name = "txtSube";
            this.txtSube.Location = new Point(24, 292);
            this.txtSube.Size = new Size(275, 27);
            this.txtSube.TabIndex = 11;
            this.txtSube.MaxLength = 20;
            this.Controls.Add(this.txtSube);

            // btnAc
            this.btnAc.Name = "btnAc";
            this.btnAc.Location = new Point(24, 339);
            this.btnAc.Size = new Size(275, 35);
            this.btnAc.TabIndex = 12;
            this.btnAc.Text = "Şubeyi aç";
            this.btnAc.FlatStyle = FlatStyle.Flat;
            this.btnAc.BackColor = Color.FromArgb(41, 81, 126);
            this.btnAc.ForeColor = Color.White;
            this.btnAc.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnAc.Click += this.SubeAc;
            this.Controls.Add(this.btnAc);

            // lblAcilan
            this.lblAcilan.Name = "lblAcilan";
            this.lblAcilan.Location = new Point(325, 105);
            this.lblAcilan.Size = new Size(685, 20);
            this.lblAcilan.TabIndex = 13;
            this.lblAcilan.Text = "Açılmış şube";
            this.lblAcilan.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAcilan);

            // cmbAcilan
            this.cmbAcilan.Name = "cmbAcilan";
            this.cmbAcilan.Location = new Point(325, 128);
            this.cmbAcilan.Size = new Size(685, 27);
            this.cmbAcilan.TabIndex = 14;
            this.cmbAcilan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbAcilan);

            // lblOgrenci
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Location = new Point(325, 169);
            this.lblOgrenci.Size = new Size(456, 20);
            this.lblOgrenci.TabIndex = 15;
            this.lblOgrenci.Text = "Öğrenci";
            this.lblOgrenci.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOgrenci);

            // cmbOgrenci
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Location = new Point(325, 192);
            this.cmbOgrenci.Size = new Size(456, 27);
            this.cmbOgrenci.TabIndex = 16;
            this.cmbOgrenci.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbOgrenci);

            // btnKayit
            this.btnKayit.Name = "btnKayit";
            this.btnKayit.Location = new Point(800, 189);
            this.btnKayit.Size = new Size(210, 35);
            this.btnKayit.TabIndex = 17;
            this.btnKayit.Text = "Şubeye kaydet";
            this.btnKayit.FlatStyle = FlatStyle.Flat;
            this.btnKayit.BackColor = Color.FromArgb(41, 81, 126);
            this.btnKayit.ForeColor = Color.White;
            this.btnKayit.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnKayit.Click += this.Kaydet;
            this.Controls.Add(this.btnKayit);

            // grdListe
            this.grdListe.Name = "grdListe";
            this.grdListe.Location = new Point(325, 244);
            this.grdListe.Size = new Size(685, 268);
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

            // btnCikar
            this.btnCikar.Name = "btnCikar";
            this.btnCikar.Location = new Point(325, 533);
            this.btnCikar.Size = new Size(210, 35);
            this.btnCikar.TabIndex = 19;
            this.btnCikar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnCikar.Text = "Seçili kaydı çıkar";
            this.btnCikar.FlatStyle = FlatStyle.Flat;
            this.btnCikar.BackColor = Color.White;
            this.btnCikar.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnCikar.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnCikar.Click += this.Cikar;
            this.Controls.Add(this.btnCikar);

            // btnYenile
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Location = new Point(800, 533);
            this.btnYenile.Size = new Size(210, 35);
            this.btnYenile.TabIndex = 20;
            this.btnYenile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnYenile.Text = "Listeyi yenile";
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.BackColor = Color.White;
            this.btnYenile.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnYenile.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnYenile.Click += this.Yenile;
            this.Controls.Add(this.btnYenile);
            ((System.ComponentModel.ISupportInitialize)(this.numYil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
