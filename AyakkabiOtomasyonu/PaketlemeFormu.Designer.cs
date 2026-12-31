namespace AyakkabiOtomasyonu
{
    partial class PaketlemeFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblUretim = new Label();
            cmbUretim = new ComboBox();
            lblDurum = new Label();
            lblKoliSayisi = new Label();
            txtKoliSayisi = new TextBox();
            btnKoliKapat = new Button();
            btnGeriAl = new Button();
            lblMesaj = new Label();
            SuspendLayout();
            lblUretim.AutoSize = true;
            lblUretim.Location = new Point(23, 27);
            lblUretim.Name = "lblUretim";
            lblUretim.Size = new Size(52, 20);
            lblUretim.TabIndex = 3;
            lblUretim.Text = "Model";
            cmbUretim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUretim.Location = new Point(120, 23);
            cmbUretim.Name = "cmbUretim";
            cmbUretim.Size = new Size(300, 28);
            cmbUretim.TabIndex = 0;
            cmbUretim.SelectedIndexChanged += cmbUretim_SelectedIndexChanged;
            lblDurum.Location = new Point(23, 68);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(397, 48);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Seçili model yok.";
            lblKoliSayisi.AutoSize = true;
            lblKoliSayisi.Location = new Point(23, 132);
            lblKoliSayisi.Name = "lblKoliSayisi";
            lblKoliSayisi.Size = new Size(32, 20);
            lblKoliSayisi.TabIndex = 5;
            lblKoliSayisi.Text = "Koli";
            txtKoliSayisi.Location = new Point(120, 128);
            txtKoliSayisi.Name = "txtKoliSayisi";
            txtKoliSayisi.Size = new Size(110, 27);
            txtKoliSayisi.TabIndex = 1;
            btnKoliKapat.Location = new Point(245, 122);
            btnKoliKapat.Name = "btnKoliKapat";
            btnKoliKapat.Size = new Size(175, 40);
            btnKoliKapat.TabIndex = 2;
            btnKoliKapat.Text = "Koli kapat";
            btnKoliKapat.UseVisualStyleBackColor = true;
            btnKoliKapat.Click += btnKoliKapat_Click;
            btnGeriAl.Location = new Point(245, 168);
            btnGeriAl.Name = "btnGeriAl";
            btnGeriAl.Size = new Size(175, 40);
            btnGeriAl.TabIndex = 7;
            btnGeriAl.Text = "Geri al";
            btnGeriAl.UseVisualStyleBackColor = true;
            btnGeriAl.Click += btnGeriAl_Click;
            lblMesaj.Location = new Point(23, 223);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(397, 70);
            lblMesaj.TabIndex = 6;
            lblMesaj.Text = "Modeli seçip sayıyı girin.";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 308);
            Controls.Add(lblUretim);
            Controls.Add(cmbUretim);
            Controls.Add(lblDurum);
            Controls.Add(lblKoliSayisi);
            Controls.Add(txtKoliSayisi);
            Controls.Add(btnKoliKapat);
            Controls.Add(btnGeriAl);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "PaketlemeFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Paketleme: Koli Kapat";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUretim;
        private ComboBox cmbUretim;
        private Label lblDurum;
        private Label lblKoliSayisi;
        private TextBox txtKoliSayisi;
        private Button btnKoliKapat;
        private Button btnGeriAl;
        private Label lblMesaj;
    }
}
