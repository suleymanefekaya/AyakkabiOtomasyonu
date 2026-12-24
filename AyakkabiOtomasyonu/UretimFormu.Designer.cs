namespace AyakkabiOtomasyonu
{
    partial class UretimFormu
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
            lblPlanlamaBaslik = new Label();
            lblModelAdi = new Label();
            cmbModelAdi = new ComboBox();
            lblAsorti = new Label();
            cmbAsorti = new ComboBox();
            lblSayaCift = new Label();
            txtSayaCift = new TextBox();
            btnModelEkle = new Button();
            lblUretimBaslik = new Label();
            lblUretim = new Label();
            cmbUretim = new ComboBox();
            lblSayaBaslik = new Label();
            lblBantBasinaCift = new Label();
            txtBantBasinaCift = new TextBox();
            btnBantBasinaVer = new Button();
            lblBantBasiBaslik = new Label();
            lblBandaCift = new Label();
            txtBandaCift = new TextBox();
            btnBandaGonder = new Button();
            lblPaketBaslik = new Label();
            lblKoliSayisi = new Label();
            txtKoliSayisi = new TextBox();
            btnKoliKapat = new Button();
            lblDurum = new Label();
            lblMesaj = new Label();
            lstGecmis = new ListBox();
            SuspendLayout();
            // 
            // lblPlanlamaBaslik
            // 
            lblPlanlamaBaslik.AutoSize = true;
            lblPlanlamaBaslik.Location = new Point(23, 20);
            lblPlanlamaBaslik.Name = "lblPlanlamaBaslik";
            lblPlanlamaBaslik.Size = new Size(243, 20);
            lblPlanlamaBaslik.TabIndex = 0;
            lblPlanlamaBaslik.Text = "1. Planlamacı: saya malzemesi girişi";
            // 
            // lblModelAdi
            // 
            lblModelAdi.AutoSize = true;
            lblModelAdi.Location = new Point(23, 64);
            lblModelAdi.Name = "lblModelAdi";
            lblModelAdi.Size = new Size(52, 20);
            lblModelAdi.TabIndex = 1;
            lblModelAdi.Text = "Model";
            // 
            // cmbModelAdi
            // 
            cmbModelAdi.Location = new Point(160, 56);
            cmbModelAdi.Margin = new Padding(3, 4, 3, 4);
            cmbModelAdi.Name = "cmbModelAdi";
            cmbModelAdi.Size = new Size(251, 28);
            cmbModelAdi.TabIndex = 0;
            cmbModelAdi.SelectedIndexChanged += cmbModelAdi_SelectedIndexChanged;
            // 
            // lblAsorti
            // 
            lblAsorti.AutoSize = true;
            lblAsorti.Location = new Point(23, 111);
            lblAsorti.Name = "lblAsorti";
            lblAsorti.Size = new Size(48, 20);
            lblAsorti.TabIndex = 2;
            lblAsorti.Text = "Asorti";
            // 
            // cmbAsorti
            // 
            cmbAsorti.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsorti.Location = new Point(160, 107);
            cmbAsorti.Margin = new Padding(3, 4, 3, 4);
            cmbAsorti.Name = "cmbAsorti";
            cmbAsorti.Size = new Size(251, 28);
            cmbAsorti.TabIndex = 1;
            // 
            // lblSayaCift
            // 
            lblSayaCift.AutoSize = true;
            lblSayaCift.Location = new Point(23, 157);
            lblSayaCift.Name = "lblSayaCift";
            lblSayaCift.Size = new Size(69, 20);
            lblSayaCift.TabIndex = 3;
            lblSayaCift.Text = "Saya çifti";
            // 
            // txtSayaCift
            // 
            txtSayaCift.Location = new Point(160, 153);
            txtSayaCift.Margin = new Padding(3, 4, 3, 4);
            txtSayaCift.Name = "txtSayaCift";
            txtSayaCift.Size = new Size(251, 27);
            txtSayaCift.TabIndex = 2;
            // 
            // btnModelEkle
            // 
            btnModelEkle.Location = new Point(160, 200);
            btnModelEkle.Margin = new Padding(3, 4, 3, 4);
            btnModelEkle.Name = "btnModelEkle";
            btnModelEkle.Size = new Size(251, 40);
            btnModelEkle.TabIndex = 3;
            btnModelEkle.Text = "Saya malzemesini kaydet";
            btnModelEkle.UseVisualStyleBackColor = true;
            btnModelEkle.Click += btnModelEkle_Click;
            // 
            // lblUretimBaslik
            // 
            lblUretimBaslik.AutoSize = true;
            lblUretimBaslik.Location = new Point(480, 20);
            lblUretimBaslik.Name = "lblUretimBaslik";
            lblUretimBaslik.Size = new Size(129, 20);
            lblUretimBaslik.TabIndex = 4;
            lblUretimBaslik.Text = "Üretimdeki model";
            // 
            // lblUretim
            // 
            lblUretim.AutoSize = true;
            lblUretim.Location = new Point(480, 64);
            lblUretim.Name = "lblUretim";
            lblUretim.Size = new Size(52, 20);
            lblUretim.TabIndex = 5;
            lblUretim.Text = "Model";
            // 
            // cmbUretim
            // 
            cmbUretim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUretim.Location = new Point(617, 60);
            cmbUretim.Margin = new Padding(3, 4, 3, 4);
            cmbUretim.Name = "cmbUretim";
            cmbUretim.Size = new Size(274, 28);
            cmbUretim.TabIndex = 4;
            cmbUretim.SelectedIndexChanged += cmbUretim_SelectedIndexChanged;
            // 
            // lblSayaBaslik
            // 
            lblSayaBaslik.AutoSize = true;
            lblSayaBaslik.Location = new Point(480, 113);
            lblSayaBaslik.Name = "lblSayaBaslik";
            lblSayaBaslik.Size = new Size(202, 20);
            lblSayaBaslik.TabIndex = 6;
            lblSayaBaslik.Text = "2. Saya tarafı: bant başına ver";
            // 
            // lblBantBasinaCift
            // 
            lblBantBasinaCift.AutoSize = true;
            lblBantBasinaCift.Location = new Point(480, 151);
            lblBantBasinaCift.Name = "lblBantBasinaCift";
            lblBantBasinaCift.Size = new Size(32, 20);
            lblBantBasinaCift.TabIndex = 7;
            lblBantBasinaCift.Text = "Çift";
            // 
            // txtBantBasinaCift
            // 
            txtBantBasinaCift.Location = new Point(617, 147);
            txtBantBasinaCift.Margin = new Padding(3, 4, 3, 4);
            txtBantBasinaCift.Name = "txtBantBasinaCift";
            txtBantBasinaCift.Size = new Size(91, 27);
            txtBantBasinaCift.TabIndex = 5;
            // 
            // btnBantBasinaVer
            // 
            btnBantBasinaVer.Location = new Point(720, 144);
            btnBantBasinaVer.Margin = new Padding(3, 4, 3, 4);
            btnBantBasinaVer.Name = "btnBantBasinaVer";
            btnBantBasinaVer.Size = new Size(171, 36);
            btnBantBasinaVer.TabIndex = 6;
            btnBantBasinaVer.Text = "Bant başına ver";
            btnBantBasinaVer.UseVisualStyleBackColor = true;
            btnBantBasinaVer.Click += btnBantBasinaVer_Click;
            // 
            // lblBantBasiBaslik
            // 
            lblBantBasiBaslik.AutoSize = true;
            lblBantBasiBaslik.Location = new Point(480, 200);
            lblBantBasiBaslik.Name = "lblBantBasiBaslik";
            lblBantBasiBaslik.Size = new Size(186, 20);
            lblBantBasiBaslik.TabIndex = 8;
            lblBantBasiBaslik.Text = "3. Bant başı: banda gönder";
            // 
            // lblBandaCift
            // 
            lblBandaCift.AutoSize = true;
            lblBandaCift.Location = new Point(480, 237);
            lblBandaCift.Name = "lblBandaCift";
            lblBandaCift.Size = new Size(32, 20);
            lblBandaCift.TabIndex = 9;
            lblBandaCift.Text = "Çift";
            // 
            // txtBandaCift
            // 
            txtBandaCift.Location = new Point(617, 233);
            txtBandaCift.Margin = new Padding(3, 4, 3, 4);
            txtBandaCift.Name = "txtBandaCift";
            txtBandaCift.Size = new Size(91, 27);
            txtBandaCift.TabIndex = 7;
            // 
            // btnBandaGonder
            // 
            btnBandaGonder.Location = new Point(720, 231);
            btnBandaGonder.Margin = new Padding(3, 4, 3, 4);
            btnBandaGonder.Name = "btnBandaGonder";
            btnBandaGonder.Size = new Size(171, 36);
            btnBandaGonder.TabIndex = 8;
            btnBandaGonder.Text = "Banda gönder";
            btnBandaGonder.UseVisualStyleBackColor = true;
            btnBandaGonder.Click += btnBandaGonder_Click;
            // 
            // lblPaketBaslik
            // 
            lblPaketBaslik.AutoSize = true;
            lblPaketBaslik.Location = new Point(480, 287);
            lblPaketBaslik.Name = "lblPaketBaslik";
            lblPaketBaslik.Size = new Size(175, 20);
            lblPaketBaslik.TabIndex = 10;
            lblPaketBaslik.Text = "4. Paketlemeci: koli kapat";
            // 
            // lblKoliSayisi
            // 
            lblKoliSayisi.AutoSize = true;
            lblKoliSayisi.Location = new Point(480, 324);
            lblKoliSayisi.Name = "lblKoliSayisi";
            lblKoliSayisi.Size = new Size(35, 20);
            lblKoliSayisi.TabIndex = 11;
            lblKoliSayisi.Text = "Koli";
            // 
            // txtKoliSayisi
            // 
            txtKoliSayisi.Location = new Point(617, 320);
            txtKoliSayisi.Margin = new Padding(3, 4, 3, 4);
            txtKoliSayisi.Name = "txtKoliSayisi";
            txtKoliSayisi.Size = new Size(91, 27);
            txtKoliSayisi.TabIndex = 9;
            // 
            // btnKoliKapat
            // 
            btnKoliKapat.Location = new Point(720, 317);
            btnKoliKapat.Margin = new Padding(3, 4, 3, 4);
            btnKoliKapat.Name = "btnKoliKapat";
            btnKoliKapat.Size = new Size(171, 36);
            btnKoliKapat.TabIndex = 10;
            btnKoliKapat.Text = "Koli kapat";
            btnKoliKapat.UseVisualStyleBackColor = true;
            btnKoliKapat.Click += btnKoliKapat_Click;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(23, 380);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(869, 60);
            lblDurum.TabIndex = 12;
            lblDurum.Text = "Seçili model yok.";
            // 
            // lblMesaj
            // 
            lblMesaj.Location = new Point(23, 447);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(869, 31);
            lblMesaj.TabIndex = 13;
            lblMesaj.Text = "Önce planlamacı saya malzemesini girsin.";
            // 
            // lstGecmis
            // 
            lstGecmis.Location = new Point(23, 487);
            lstGecmis.Margin = new Padding(3, 4, 3, 4);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(868, 264);
            lstGecmis.TabIndex = 11;
            // 
            // UretimFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 780);
            Controls.Add(lblPlanlamaBaslik);
            Controls.Add(lblModelAdi);
            Controls.Add(cmbModelAdi);
            Controls.Add(lblAsorti);
            Controls.Add(cmbAsorti);
            Controls.Add(lblSayaCift);
            Controls.Add(txtSayaCift);
            Controls.Add(btnModelEkle);
            Controls.Add(lblUretimBaslik);
            Controls.Add(lblUretim);
            Controls.Add(cmbUretim);
            Controls.Add(lblSayaBaslik);
            Controls.Add(lblBantBasinaCift);
            Controls.Add(txtBantBasinaCift);
            Controls.Add(btnBantBasinaVer);
            Controls.Add(lblBantBasiBaslik);
            Controls.Add(lblBandaCift);
            Controls.Add(txtBandaCift);
            Controls.Add(btnBandaGonder);
            Controls.Add(lblPaketBaslik);
            Controls.Add(lblKoliSayisi);
            Controls.Add(txtKoliSayisi);
            Controls.Add(btnKoliKapat);
            Controls.Add(lblDurum);
            Controls.Add(lblMesaj);
            Controls.Add(lstGecmis);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "UretimFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ayakkabı Üretim Takibi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPlanlamaBaslik;
        private Label lblModelAdi;
        private ComboBox cmbModelAdi;
        private Label lblAsorti;
        private ComboBox cmbAsorti;
        private Label lblSayaCift;
        private TextBox txtSayaCift;
        private Button btnModelEkle;
        private Label lblUretimBaslik;
        private Label lblUretim;
        private ComboBox cmbUretim;
        private Label lblSayaBaslik;
        private Label lblBantBasinaCift;
        private TextBox txtBantBasinaCift;
        private Button btnBantBasinaVer;
        private Label lblBantBasiBaslik;
        private Label lblBandaCift;
        private TextBox txtBandaCift;
        private Button btnBandaGonder;
        private Label lblPaketBaslik;
        private Label lblKoliSayisi;
        private TextBox txtKoliSayisi;
        private Button btnKoliKapat;
        private Label lblDurum;
        private Label lblMesaj;
        private ListBox lstGecmis;
    }
}
