// Aynı ekran SQL verisiyle veya bellekteki kurmaca dosyayla çalışır. Hesaplama servisi ikisinde de aynıdır.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class TranskriptFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblOgrenci;
        private ComboBox cmbOgrenci;
        private Button btnYenile;
        private Button btnAktar;
        private Label lblOzet;
        private DataGridView grdListe;
        private Label lblKosul;
        private Label lblAciklamaAlt;
        private Label lblProvaFinal;
        private NumericUpDown numProvaFinal;
        private Button btnProva;
        private Label lblProvaSonucu;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblOgrenci = new Label();
            this.cmbOgrenci = new ComboBox();
            this.btnYenile = new Button();
            this.btnAktar = new Button();
            this.lblOzet = new Label();
            this.grdListe = new DataGridView();
            this.lblKosul = new Label();
            this.lblAciklamaAlt = new Label();
            this.lblProvaFinal = new Label();
            this.numProvaFinal = new NumericUpDown();
            this.btnProva = new Button();
            this.lblProvaSonucu = new Label();
            ((System.ComponentModel.ISupportInitialize)this.numProvaFinal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(1100, 680);
            this.MinimumSize = new Size(1100, 680);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "TranskriptFormu";
            this.Text = "Transkript ve mezuniyet | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(1100, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(1052, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "Transkript ve mezuniyet";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(1048, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Dönem sonuçları, tekrar edilen dersler ve etkin profilin mezuniyet koşulları.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblOgrenci
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Location = new Point(24, 100);
            this.lblOgrenci.Size = new Size(637, 20);
            this.lblOgrenci.TabIndex = 3;
            this.lblOgrenci.Text = "Öğrenci dosyası";
            this.lblOgrenci.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOgrenci);

            // cmbOgrenci
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Location = new Point(24, 123);
            this.cmbOgrenci.Size = new Size(637, 27);
            this.cmbOgrenci.TabIndex = 4;
            this.cmbOgrenci.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbOgrenci);

            // btnYenile
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Location = new Point(690, 121);
            this.btnYenile.Size = new Size(132, 35);
            this.btnYenile.TabIndex = 5;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.BackColor = Color.White;
            this.btnYenile.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnYenile.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnYenile.Click += this.Yenile;
            this.Controls.Add(this.btnYenile);

            // btnAktar
            this.btnAktar.Name = "btnAktar";
            this.btnAktar.Location = new Point(833, 121);
            this.btnAktar.Size = new Size(238, 35);
            this.btnAktar.TabIndex = 6;
            this.btnAktar.Text = "Transkripti kaydet";
            this.btnAktar.FlatStyle = FlatStyle.Flat;
            this.btnAktar.BackColor = Color.FromArgb(41, 81, 126);
            this.btnAktar.ForeColor = Color.White;
            this.btnAktar.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnAktar.Click += this.Aktar;
            this.Controls.Add(this.btnAktar);

            // lblOzet
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Location = new Point(24, 166);
            this.lblOzet.Size = new Size(1047, 43);
            this.lblOzet.TabIndex = 7;
            this.lblOzet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblOzet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblOzet);

            // grdListe
            this.grdListe.Name = "grdListe";
            this.grdListe.Location = new Point(24, 216);
            this.grdListe.Size = new Size(1047, 224);
            this.grdListe.TabIndex = 8;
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

            // lblKosul
            this.lblKosul.Name = "lblKosul";
            this.lblKosul.Location = new Point(24, 445);
            this.lblKosul.Size = new Size(1047, 68);
            this.lblKosul.TabIndex = 9;
            this.lblKosul.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblKosul.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblKosul.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblKosul);

            // lblAciklamaAlt
            this.lblAciklamaAlt.Name = "lblAciklamaAlt";
            this.lblAciklamaAlt.Location = new Point(24, 512);
            this.lblAciklamaAlt.Size = new Size(1047, 65);
            this.lblAciklamaAlt.TabIndex = 10;
            this.lblAciklamaAlt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklamaAlt.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAciklamaAlt);
            this.lblProvaFinal.Name = "lblProvaFinal";
            this.lblProvaFinal.Location = new Point(24, 596);
            this.lblProvaFinal.Size = new Size(136, 33);
            this.lblProvaFinal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblProvaFinal.TextAlign = ContentAlignment.MiddleLeft;
            this.lblProvaFinal.Text = "Deneme final notu";
            this.Controls.Add(this.lblProvaFinal);
            this.numProvaFinal.Name = "numProvaFinal";
            this.numProvaFinal.Location = new Point(167, 600);
            this.numProvaFinal.Size = new Size(89, 26);
            this.numProvaFinal.DecimalPlaces = 2;
            this.numProvaFinal.TabIndex = 11;
            this.numProvaFinal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.Controls.Add(this.numProvaFinal);
            this.btnProva.Name = "btnProva";
            this.btnProva.Location = new Point(268, 594);
            this.btnProva.Size = new Size(184, 36);
            this.btnProva.TabIndex = 12;
            this.btnProva.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnProva.FlatStyle = FlatStyle.Flat;
            this.btnProva.BackColor = Color.White;
            this.btnProva.Text = "Final provası yap";
            this.btnProva.Click += this.Prova;
            this.Controls.Add(this.btnProva);
            this.lblProvaSonucu.Name = "lblProvaSonucu";
            this.lblProvaSonucu.Location = new Point(470, 588);
            this.lblProvaSonucu.Size = new Size(598, 48);
            this.lblProvaSonucu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblProvaSonucu.TextAlign = ContentAlignment.MiddleLeft;
            this.lblProvaSonucu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.Controls.Add(this.lblProvaSonucu);
            ((System.ComponentModel.ISupportInitialize)this.numProvaFinal).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
