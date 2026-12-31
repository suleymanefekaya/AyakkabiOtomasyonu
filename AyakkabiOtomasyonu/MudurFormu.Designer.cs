namespace AyakkabiOtomasyonu
{
    partial class MudurFormu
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
            lblToplam = new Label();
            lblSaya = new Label();
            lblBekleyen = new Label();
            lblBantBasinda = new Label();
            lblBantta = new Label();
            lblKapatilan = new Label();
            lblDepoda = new Label();
            lblSatilan = new Label();
            lblModeller = new Label();
            dgvModeller = new DataGridView();
            colModel = new DataGridViewTextBoxColumn();
            colAsorti = new DataGridViewTextBoxColumn();
            colSaya = new DataGridViewTextBoxColumn();
            colDepoda = new DataGridViewTextBoxColumn();
            colSatilan = new DataGridViewTextBoxColumn();
            lblSatislar = new Label();
            dgvSatislar = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colSatisModeli = new DataGridViewTextBoxColumn();
            colKoli = new DataGridViewTextBoxColumn();
            btnKaydet = new Button();
            lblMesaj = new Label();
            dlgKaydet = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dgvModeller).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).BeginInit();
            SuspendLayout();
            lblToplam.Location = new Point(23, 20);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(597, 24);
            lblToplam.TabIndex = 3;
            lblToplam.Text = "GENEL TOPLAM";
            lblSaya.Location = new Point(23, 48);
            lblSaya.Name = "lblSaya";
            lblSaya.Size = new Size(190, 24);
            lblSaya.TabIndex = 4;
            lblSaya.Text = "Saya: 0 çift";
            lblBekleyen.Location = new Point(225, 48);
            lblBekleyen.Name = "lblBekleyen";
            lblBekleyen.Size = new Size(190, 24);
            lblBekleyen.TabIndex = 5;
            lblBekleyen.Text = "Bekleyen: 0 çift";
            lblBantBasinda.Location = new Point(23, 74);
            lblBantBasinda.Name = "lblBantBasinda";
            lblBantBasinda.Size = new Size(190, 24);
            lblBantBasinda.TabIndex = 6;
            lblBantBasinda.Text = "Bant başında: 0 çift";
            lblBantta.Location = new Point(225, 74);
            lblBantta.Name = "lblBantta";
            lblBantta.Size = new Size(190, 24);
            lblBantta.TabIndex = 7;
            lblBantta.Text = "Bantta: 0 çift";
            lblKapatilan.Location = new Point(23, 100);
            lblKapatilan.Name = "lblKapatilan";
            lblKapatilan.Size = new Size(190, 24);
            lblKapatilan.TabIndex = 8;
            lblKapatilan.Text = "Kapatılan: 0 koli";
            lblDepoda.Location = new Point(225, 100);
            lblDepoda.Name = "lblDepoda";
            lblDepoda.Size = new Size(190, 24);
            lblDepoda.TabIndex = 9;
            lblDepoda.Text = "Depoda: 0 koli";
            lblSatilan.Location = new Point(427, 100);
            lblSatilan.Name = "lblSatilan";
            lblSatilan.Size = new Size(190, 24);
            lblSatilan.TabIndex = 10;
            lblSatilan.Text = "Satılan: 0 koli";
            lblModeller.Location = new Point(23, 138);
            lblModeller.Name = "lblModeller";
            lblModeller.Size = new Size(597, 24);
            lblModeller.TabIndex = 11;
            lblModeller.Text = "MODELLER";
            dgvModeller.AllowUserToAddRows = false;
            dgvModeller.AllowUserToDeleteRows = false;
            dgvModeller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvModeller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModeller.Columns.AddRange(new DataGridViewColumn[] { colModel, colAsorti, colSaya, colDepoda, colSatilan });
            dgvModeller.Location = new Point(23, 165);
            dgvModeller.Name = "dgvModeller";
            dgvModeller.ReadOnly = true;
            dgvModeller.RowHeadersVisible = false;
            dgvModeller.Size = new Size(597, 150);
            dgvModeller.TabIndex = 0;
            colModel.FillWeight = 140F;
            colModel.HeaderText = "Model";
            colModel.Name = "colModel";
            colModel.ReadOnly = true;
            colAsorti.FillWeight = 80F;
            colAsorti.HeaderText = "Asorti";
            colAsorti.Name = "colAsorti";
            colAsorti.ReadOnly = true;
            colSaya.FillWeight = 80F;
            colSaya.HeaderText = "Saya çifti";
            colSaya.Name = "colSaya";
            colSaya.ReadOnly = true;
            colDepoda.FillWeight = 80F;
            colDepoda.HeaderText = "Depoda";
            colDepoda.Name = "colDepoda";
            colDepoda.ReadOnly = true;
            colSatilan.FillWeight = 80F;
            colSatilan.HeaderText = "Satılan";
            colSatilan.Name = "colSatilan";
            colSatilan.ReadOnly = true;
            lblSatislar.Location = new Point(23, 330);
            lblSatislar.Name = "lblSatislar";
            lblSatislar.Size = new Size(597, 24);
            lblSatislar.TabIndex = 12;
            lblSatislar.Text = "SATIŞLAR";
            dgvSatislar.AllowUserToAddRows = false;
            dgvSatislar.AllowUserToDeleteRows = false;
            dgvSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatislar.Columns.AddRange(new DataGridViewColumn[] { colTarih, colMusteri, colSatisModeli, colKoli });
            dgvSatislar.Location = new Point(23, 357);
            dgvSatislar.Name = "dgvSatislar";
            dgvSatislar.ReadOnly = true;
            dgvSatislar.RowHeadersVisible = false;
            dgvSatislar.Size = new Size(597, 150);
            dgvSatislar.TabIndex = 1;
            colTarih.FillWeight = 130F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            colMusteri.FillWeight = 130F;
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.ReadOnly = true;
            colSatisModeli.FillWeight = 130F;
            colSatisModeli.HeaderText = "Model";
            colSatisModeli.Name = "colSatisModeli";
            colSatisModeli.ReadOnly = true;
            colKoli.FillWeight = 55F;
            colKoli.HeaderText = "Koli";
            colKoli.Name = "colKoli";
            colKoli.ReadOnly = true;
            btnKaydet.Location = new Point(445, 522);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(175, 40);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Raporu kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            lblMesaj.Location = new Point(23, 532);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(405, 24);
            lblMesaj.TabIndex = 13;
            lblMesaj.Text = "Raporu metin dosyası olarak kaydedebilirsiniz.";
            dlgKaydet.DefaultExt = "txt";
            dlgKaydet.FileName = "uretim-raporu.txt";
            dlgKaydet.Filter = "Metin dosyası (*.txt)|*.txt";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 580);
            Controls.Add(lblToplam);
            Controls.Add(lblSaya);
            Controls.Add(lblBekleyen);
            Controls.Add(lblBantBasinda);
            Controls.Add(lblBantta);
            Controls.Add(lblKapatilan);
            Controls.Add(lblDepoda);
            Controls.Add(lblSatilan);
            Controls.Add(lblModeller);
            Controls.Add(dgvModeller);
            Controls.Add(lblSatislar);
            Controls.Add(dgvSatislar);
            Controls.Add(btnKaydet);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MudurFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Üretim Müdürü: Rapor";
            ((System.ComponentModel.ISupportInitialize)dgvModeller).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblToplam;
        private Label lblSaya;
        private Label lblBekleyen;
        private Label lblBantBasinda;
        private Label lblBantta;
        private Label lblKapatilan;
        private Label lblDepoda;
        private Label lblSatilan;
        private Label lblModeller;
        private DataGridView dgvModeller;
        private Label lblSatislar;
        private DataGridView dgvSatislar;
        private Button btnKaydet;
        private Label lblMesaj;
        private SaveFileDialog dlgKaydet;
        private DataGridViewTextBoxColumn colModel;
        private DataGridViewTextBoxColumn colAsorti;
        private DataGridViewTextBoxColumn colSaya;
        private DataGridViewTextBoxColumn colDepoda;
        private DataGridViewTextBoxColumn colSatilan;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colSatisModeli;
        private DataGridViewTextBoxColumn colKoli;
    }
}
