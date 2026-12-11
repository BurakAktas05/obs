// Seçilen şubenin öğrencileri ve sınavları birlikte yüklenir; sınıf değiştikçe harfler yeniden hesaplanır.
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{
    partial class NotGirisFormu
    {
        private Panel pnlUstBaslik;
        private Label lblSayfaBasligi;
        private Label lblAciklama;
        private Label lblAcilan;
        private ComboBox cmbAcilan;
        private Button btnYenile;
        private DataGridView grdListe;
        private Label lblSecim;
        private Label lblVize;
        private TextBox txtVize;
        private Label lblFinal;
        private TextBox txtFinal;
        private Button btnKaydet;
        private Label lblProfil;

        // Designer bu kontrollerin konumlarını ve tıklama olaylarını yeniden oluşturur. Davranış diğer partial dosyadadır.
        private void InitializeComponent()
        {
            this.pnlUstBaslik = new Panel();
            this.lblSayfaBasligi = new Label();
            this.lblAciklama = new Label();
            this.lblAcilan = new Label();
            this.cmbAcilan = new ComboBox();
            this.btnYenile = new Button();
            this.grdListe = new DataGridView();
            this.lblSecim = new Label();
            this.lblVize = new Label();
            this.txtVize = new TextBox();
            this.lblFinal = new Label();
            this.txtFinal = new TextBox();
            this.btnKaydet = new Button();
            this.lblProfil = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).BeginInit();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(1080, 610);
            this.MinimumSize = new Size(1080, 610);
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.FromArgb(242, 245, 249);
            this.ForeColor = Color.FromArgb(29, 49, 76);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "NotGirisFormu";
            this.Text = "Şube not defteri | AÖBS";

            // pnlUstBaslik
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Location = new Point(0, 0);
            this.pnlUstBaslik.Size = new Size(1080, 88);
            this.pnlUstBaslik.TabIndex = 0;
            this.pnlUstBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlUstBaslik.BackColor = Color.FromArgb(24, 44, 74);
            this.Controls.Add(this.pnlUstBaslik);

            // lblSayfaBasligi
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Location = new Point(24, 8);
            this.lblSayfaBasligi.Size = new Size(1032, 39);
            this.lblSayfaBasligi.TabIndex = 1;
            this.lblSayfaBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSayfaBasligi.Text = "Şube not defteri";
            this.lblSayfaBasligi.ForeColor = Color.White;
            this.lblSayfaBasligi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblSayfaBasligi.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);

            // lblAciklama
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Location = new Point(26, 50);
            this.lblAciklama.Size = new Size(1028, 26);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblAciklama.Text = "Bir satır seçin. Boş bırakılan sınav beklemede kalır, 0 girilen sınav hesaba katılır.";
            this.lblAciklama.ForeColor = Color.FromArgb(224, 233, 244);
            this.lblAciklama.Font = new Font("Segoe UI", 10F);
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlUstBaslik.Controls.Add(this.lblAciklama);

            // lblAcilan
            this.lblAcilan.Name = "lblAcilan";
            this.lblAcilan.Location = new Point(24, 102);
            this.lblAcilan.Size = new Size(760, 20);
            this.lblAcilan.TabIndex = 3;
            this.lblAcilan.Text = "Şube ve dönem";
            this.lblAcilan.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblAcilan);

            // cmbAcilan
            this.cmbAcilan.Name = "cmbAcilan";
            this.cmbAcilan.Location = new Point(24, 125);
            this.cmbAcilan.Size = new Size(760, 27);
            this.cmbAcilan.TabIndex = 4;
            this.cmbAcilan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbAcilan);

            // btnYenile
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Location = new Point(838, 123);
            this.btnYenile.Size = new Size(216, 35);
            this.btnYenile.TabIndex = 5;
            this.btnYenile.Text = "Listeyi yenile";
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.BackColor = Color.White;
            this.btnYenile.ForeColor = Color.FromArgb(29, 49, 76);
            this.btnYenile.FlatAppearance.BorderColor = Color.FromArgb(198, 209, 222);
            this.btnYenile.Click += this.Yenile;
            this.Controls.Add(this.btnYenile);

            // grdListe
            this.grdListe.Name = "grdListe";
            this.grdListe.Location = new Point(24, 174);
            this.grdListe.Size = new Size(1030, 260);
            this.grdListe.TabIndex = 6;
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

            // lblSecim
            this.lblSecim.Name = "lblSecim";
            this.lblSecim.Location = new Point(24, 447);
            this.lblSecim.Size = new Size(1010, 29);
            this.lblSecim.TabIndex = 7;
            this.lblSecim.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblSecim.Text = "Öğrenci seçin.";
            this.lblSecim.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSecim.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblSecim);

            // lblVize
            this.lblVize.Name = "lblVize";
            this.lblVize.Location = new Point(24, 484);
            this.lblVize.Size = new Size(143, 22);
            this.lblVize.TabIndex = 8;
            this.lblVize.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblVize.Text = "Vize";
            this.lblVize.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblVize);

            // txtVize
            this.txtVize.Name = "txtVize";
            this.txtVize.Location = new Point(24, 510);
            this.txtVize.Size = new Size(140, 27);
            this.txtVize.TabIndex = 9;
            this.txtVize.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.txtVize.MaxLength = 6;
            this.Controls.Add(this.txtVize);

            // lblFinal
            this.lblFinal.Name = "lblFinal";
            this.lblFinal.Location = new Point(185, 484);
            this.lblFinal.Size = new Size(143, 22);
            this.lblFinal.TabIndex = 10;
            this.lblFinal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblFinal.Text = "Final";
            this.lblFinal.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblFinal);

            // txtFinal
            this.txtFinal.Name = "txtFinal";
            this.txtFinal.Location = new Point(185, 510);
            this.txtFinal.Size = new Size(140, 27);
            this.txtFinal.TabIndex = 11;
            this.txtFinal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.txtFinal.MaxLength = 6;
            this.Controls.Add(this.txtFinal);

            // btnKaydet
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Location = new Point(351, 505);
            this.btnKaydet.Size = new Size(190, 35);
            this.btnKaydet.TabIndex = 12;
            this.btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnKaydet.Text = "Notları kaydet";
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.BackColor = Color.FromArgb(41, 81, 126);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatAppearance.BorderColor = Color.FromArgb(41, 81, 126);
            this.btnKaydet.Click += this.Kaydet;
            this.Controls.Add(this.btnKaydet);

            // lblProfil
            this.lblProfil.Name = "lblProfil";
            this.lblProfil.Location = new Point(563, 479);
            this.lblProfil.Size = new Size(490, 65);
            this.lblProfil.TabIndex = 13;
            this.lblProfil.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.lblProfil.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.lblProfil);
            ((System.ComponentModel.ISupportInitialize)(this.grdListe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
