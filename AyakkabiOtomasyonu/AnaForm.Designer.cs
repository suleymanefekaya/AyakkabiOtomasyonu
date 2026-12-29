namespace AyakkabiOtomasyonu
{
    partial class AnaForm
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
            btnPlanlamaci = new Button();
            btnSaya = new Button();
            btnBantBasi = new Button();
            btnPaketleme = new Button();
            lblUretim = new Label();
            lblArama = new Label();
            txtArama = new TextBox();
            cmbAsortiFiltre = new ComboBox();
            btnTemizle = new Button();
            dgvUretim = new DataGridView();
            colModel = new DataGridViewTextBoxColumn();
            colAsorti = new DataGridViewTextBoxColumn();
            colSaya = new DataGridViewTextBoxColumn();
            colBekleyen = new DataGridViewTextBoxColumn();
            colBantBasi = new DataGridViewTextBoxColumn();
            colBantta = new DataGridViewTextBoxColumn();
            colKoli = new DataGridViewTextBoxColumn();
            lblGecmis = new Label();
            dgvGecmis = new DataGridView();
            colGecmisModel = new DataGridViewTextBoxColumn();
            colIslem = new DataGridViewTextBoxColumn();
            colMiktar = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvUretim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            SuspendLayout();
            btnPlanlamaci.Location = new Point(23, 20);
            btnPlanlamaci.Name = "btnPlanlamaci";
            btnPlanlamaci.Size = new Size(205, 55);
            btnPlanlamaci.TabIndex = 0;
            btnPlanlamaci.Text = "1. Planlamacı";
            btnPlanlamaci.UseVisualStyleBackColor = true;
            btnPlanlamaci.Click += btnPlanlamaci_Click;
            btnSaya.Location = new Point(244, 20);
            btnSaya.Name = "btnSaya";
            btnSaya.Size = new Size(205, 55);
            btnSaya.TabIndex = 1;
            btnSaya.Text = "2. Saya Tarafı";
            btnSaya.UseVisualStyleBackColor = true;
            btnSaya.Click += btnSaya_Click;
            btnBantBasi.Location = new Point(465, 20);
            btnBantBasi.Name = "btnBantBasi";
            btnBantBasi.Size = new Size(205, 55);
            btnBantBasi.TabIndex = 2;
            btnBantBasi.Text = "3. Bant Başı";
            btnBantBasi.UseVisualStyleBackColor = true;
            btnBantBasi.Click += btnBantBasi_Click;
            btnPaketleme.Location = new Point(686, 20);
            btnPaketleme.Name = "btnPaketleme";
            btnPaketleme.Size = new Size(205, 55);
            btnPaketleme.TabIndex = 3;
            btnPaketleme.Text = "4. Paketleme";
            btnPaketleme.UseVisualStyleBackColor = true;
            btnPaketleme.Click += btnPaketleme_Click;
            lblUretim.AutoSize = true;
            lblUretim.Location = new Point(23, 95);
            lblUretim.Name = "lblUretim";
            lblUretim.Size = new Size(110, 20);
            lblUretim.TabIndex = 6;
            lblUretim.Text = "Üretim durumu";
            lblArama.AutoSize = true;
            lblArama.Location = new Point(357, 95);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(76, 20);
            lblArama.TabIndex = 8;
            lblArama.Text = "Model ara";
            txtArama.Location = new Point(445, 91);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(200, 27);
            txtArama.TabIndex = 9;
            txtArama.TextChanged += txtArama_TextChanged;
            cmbAsortiFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsortiFiltre.Items.AddRange(new object[] { "Tüm asortiler", "Merdane", "Garson" });
            cmbAsortiFiltre.Location = new Point(657, 91);
            cmbAsortiFiltre.Name = "cmbAsortiFiltre";
            cmbAsortiFiltre.Size = new Size(134, 28);
            cmbAsortiFiltre.TabIndex = 10;
            cmbAsortiFiltre.SelectedIndexChanged += cmbAsortiFiltre_SelectedIndexChanged;
            btnTemizle.Location = new Point(803, 90);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(88, 30);
            btnTemizle.TabIndex = 11;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            dgvUretim.AllowUserToAddRows = false;
            dgvUretim.AllowUserToDeleteRows = false;
            dgvUretim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUretim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUretim.Columns.AddRange(new DataGridViewColumn[] { colModel, colAsorti, colSaya, colBekleyen, colBantBasi, colBantta, colKoli });
            dgvUretim.Location = new Point(23, 128);
            dgvUretim.Name = "dgvUretim";
            dgvUretim.ReadOnly = true;
            dgvUretim.RowHeadersVisible = false;
            dgvUretim.Size = new Size(868, 204);
            dgvUretim.TabIndex = 4;
            colModel.HeaderText = "Model";
            colModel.Name = "colModel";
            colModel.ReadOnly = true;
            colAsorti.HeaderText = "Asorti";
            colAsorti.Name = "colAsorti";
            colAsorti.ReadOnly = true;
            colSaya.HeaderText = "Saya çifti";
            colSaya.Name = "colSaya";
            colSaya.ReadOnly = true;
            colBekleyen.HeaderText = "Bekleyen";
            colBekleyen.Name = "colBekleyen";
            colBekleyen.ReadOnly = true;
            colBantBasi.HeaderText = "Bant başında";
            colBantBasi.Name = "colBantBasi";
            colBantBasi.ReadOnly = true;
            colBantta.HeaderText = "Bantta";
            colBantta.Name = "colBantta";
            colBantta.ReadOnly = true;
            colKoli.HeaderText = "Kapatılan";
            colKoli.Name = "colKoli";
            colKoli.ReadOnly = true;
            lblGecmis.AutoSize = true;
            lblGecmis.Location = new Point(23, 350);
            lblGecmis.Name = "lblGecmis";
            lblGecmis.Size = new Size(110, 20);
            lblGecmis.TabIndex = 7;
            lblGecmis.Text = "İşlem geçmişi";
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToDeleteRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Columns.AddRange(new DataGridViewColumn[] { colGecmisModel, colIslem, colMiktar });
            dgvGecmis.Location = new Point(23, 377);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersVisible = false;
            dgvGecmis.Size = new Size(868, 210);
            dgvGecmis.TabIndex = 5;
            colGecmisModel.HeaderText = "Model";
            colGecmisModel.Name = "colGecmisModel";
            colGecmisModel.ReadOnly = true;
            colIslem.HeaderText = "İşlem";
            colIslem.Name = "colIslem";
            colIslem.ReadOnly = true;
            colMiktar.HeaderText = "Miktar";
            colMiktar.Name = "colMiktar";
            colMiktar.ReadOnly = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 610);
            Controls.Add(btnPlanlamaci);
            Controls.Add(btnSaya);
            Controls.Add(btnBantBasi);
            Controls.Add(btnPaketleme);
            Controls.Add(lblUretim);
            Controls.Add(lblArama);
            Controls.Add(txtArama);
            Controls.Add(cmbAsortiFiltre);
            Controls.Add(btnTemizle);
            Controls.Add(dgvUretim);
            Controls.Add(lblGecmis);
            Controls.Add(dgvGecmis);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ayakkabı Üretim Takibi";
            ((System.ComponentModel.ISupportInitialize)dgvUretim).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPlanlamaci;
        private Button btnSaya;
        private Button btnBantBasi;
        private Button btnPaketleme;
        private Label lblUretim;
        private Label lblArama;
        private TextBox txtArama;
        private ComboBox cmbAsortiFiltre;
        private Button btnTemizle;
        private DataGridView dgvUretim;
        private DataGridViewTextBoxColumn colModel;
        private DataGridViewTextBoxColumn colAsorti;
        private DataGridViewTextBoxColumn colSaya;
        private DataGridViewTextBoxColumn colBekleyen;
        private DataGridViewTextBoxColumn colBantBasi;
        private DataGridViewTextBoxColumn colBantta;
        private DataGridViewTextBoxColumn colKoli;
        private Label lblGecmis;
        private DataGridView dgvGecmis;
        private DataGridViewTextBoxColumn colGecmisModel;
        private DataGridViewTextBoxColumn colIslem;
        private DataGridViewTextBoxColumn colMiktar;
    }
}
