namespace AyakkabiOtomasyonu
{
    partial class DepoFormu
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
            lblMusteri = new Label();
            txtMusteri = new TextBox();
            lblKoliSayisi = new Label();
            txtKoliSayisi = new TextBox();
            btnKoliSat = new Button();
            btnSatisIptal = new Button();
            lblMesaj = new Label();
            lblSatislar = new Label();
            dgvSatislar = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colModel = new DataGridViewTextBoxColumn();
            colKoli = new DataGridViewTextBoxColumn();
            colCift = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).BeginInit();
            SuspendLayout();
            lblUretim.AutoSize = true;
            lblUretim.Location = new Point(23, 27);
            lblUretim.Name = "lblUretim";
            lblUretim.Size = new Size(52, 20);
            lblUretim.TabIndex = 5;
            lblUretim.Text = "Model";
            cmbUretim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUretim.Location = new Point(120, 23);
            cmbUretim.Name = "cmbUretim";
            cmbUretim.Size = new Size(300, 28);
            cmbUretim.TabIndex = 0;
            cmbUretim.SelectedIndexChanged += cmbUretim_SelectedIndexChanged;
            lblDurum.Location = new Point(23, 66);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(597, 24);
            lblDurum.TabIndex = 6;
            lblDurum.Text = "Seçili model yok.";
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(23, 107);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(58, 20);
            lblMusteri.TabIndex = 7;
            lblMusteri.Text = "Müşteri";
            txtMusteri.Location = new Point(120, 103);
            txtMusteri.MaxLength = 100;
            txtMusteri.Name = "txtMusteri";
            txtMusteri.Size = new Size(300, 27);
            txtMusteri.TabIndex = 1;
            lblKoliSayisi.AutoSize = true;
            lblKoliSayisi.Location = new Point(23, 152);
            lblKoliSayisi.Name = "lblKoliSayisi";
            lblKoliSayisi.Size = new Size(32, 20);
            lblKoliSayisi.TabIndex = 8;
            lblKoliSayisi.Text = "Koli";
            txtKoliSayisi.Location = new Point(120, 148);
            txtKoliSayisi.Name = "txtKoliSayisi";
            txtKoliSayisi.Size = new Size(110, 27);
            txtKoliSayisi.TabIndex = 2;
            btnKoliSat.Location = new Point(245, 142);
            btnKoliSat.Name = "btnKoliSat";
            btnKoliSat.Size = new Size(175, 40);
            btnKoliSat.TabIndex = 3;
            btnKoliSat.Text = "Koli sat";
            btnKoliSat.UseVisualStyleBackColor = true;
            btnKoliSat.Click += btnKoliSat_Click;
            btnSatisIptal.Location = new Point(420, 240);
            btnSatisIptal.Name = "btnSatisIptal";
            btnSatisIptal.Size = new Size(200, 32);
            btnSatisIptal.TabIndex = 11;
            btnSatisIptal.Text = "Seçili satışı iptal et";
            btnSatisIptal.UseVisualStyleBackColor = true;
            btnSatisIptal.Click += btnSatisIptal_Click;
            lblMesaj.Location = new Point(23, 197);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(597, 42);
            lblMesaj.TabIndex = 9;
            lblMesaj.Text = "Modeli seçin, müşteriyi ve koli sayısını girin.";
            lblSatislar.AutoSize = true;
            lblSatislar.Location = new Point(23, 250);
            lblSatislar.Name = "lblSatislar";
            lblSatislar.Size = new Size(57, 20);
            lblSatislar.TabIndex = 10;
            lblSatislar.Text = "Satışlar";
            dgvSatislar.AllowUserToAddRows = false;
            dgvSatislar.AllowUserToDeleteRows = false;
            dgvSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatislar.Columns.AddRange(new DataGridViewColumn[] { colTarih, colMusteri, colModel, colKoli, colCift });
            dgvSatislar.Location = new Point(23, 277);
            dgvSatislar.MultiSelect = false;
            dgvSatislar.Name = "dgvSatislar";
            dgvSatislar.ReadOnly = true;
            dgvSatislar.RowHeadersVisible = false;
            dgvSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSatislar.Size = new Size(597, 180);
            dgvSatislar.TabIndex = 4;
            colTarih.FillWeight = 130F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            colMusteri.FillWeight = 130F;
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.ReadOnly = true;
            colModel.FillWeight = 130F;
            colModel.HeaderText = "Model";
            colModel.Name = "colModel";
            colModel.ReadOnly = true;
            colKoli.FillWeight = 55F;
            colKoli.HeaderText = "Koli";
            colKoli.Name = "colKoli";
            colKoli.ReadOnly = true;
            colCift.FillWeight = 55F;
            colCift.HeaderText = "Çift";
            colCift.Name = "colCift";
            colCift.ReadOnly = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 478);
            Controls.Add(lblUretim);
            Controls.Add(cmbUretim);
            Controls.Add(lblDurum);
            Controls.Add(lblMusteri);
            Controls.Add(txtMusteri);
            Controls.Add(lblKoliSayisi);
            Controls.Add(txtKoliSayisi);
            Controls.Add(btnKoliSat);
            Controls.Add(btnSatisIptal);
            Controls.Add(lblMesaj);
            Controls.Add(lblSatislar);
            Controls.Add(dgvSatislar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DepoFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Depo: Koli Satışı";
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUretim;
        private ComboBox cmbUretim;
        private Label lblDurum;
        private Label lblMusteri;
        private TextBox txtMusteri;
        private Label lblKoliSayisi;
        private TextBox txtKoliSayisi;
        private Button btnKoliSat;
        private Button btnSatisIptal;
        private Label lblMesaj;
        private Label lblSatislar;
        private DataGridView dgvSatislar;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colModel;
        private DataGridViewTextBoxColumn colKoli;
        private DataGridViewTextBoxColumn colCift;
    }
}
