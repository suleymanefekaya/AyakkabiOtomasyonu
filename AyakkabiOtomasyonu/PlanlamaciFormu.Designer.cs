namespace AyakkabiOtomasyonu
{
    partial class PlanlamaciFormu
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
            lblModelAdi = new Label();
            txtModelAdi = new TextBox();
            lblAsorti = new Label();
            cmbAsorti = new ComboBox();
            lblDagilim = new Label();
            lblSayaCift = new Label();
            txtSayaCift = new TextBox();
            btnEkle = new Button();
            btnDuzelt = new Button();
            btnGeriAl = new Button();
            btnSil = new Button();
            lblModeller = new Label();
            lstModeller = new ListBox();
            lblMesaj = new Label();
            SuspendLayout();
            lblModelAdi.AutoSize = true;
            lblModelAdi.Location = new Point(23, 27);
            lblModelAdi.Name = "lblModelAdi";
            lblModelAdi.Size = new Size(52, 20);
            lblModelAdi.TabIndex = 8;
            lblModelAdi.Text = "Model";
            txtModelAdi.Location = new Point(120, 23);
            txtModelAdi.MaxLength = 100;
            txtModelAdi.Name = "txtModelAdi";
            txtModelAdi.Size = new Size(280, 27);
            txtModelAdi.TabIndex = 0;
            lblAsorti.AutoSize = true;
            lblAsorti.Location = new Point(23, 72);
            lblAsorti.Name = "lblAsorti";
            lblAsorti.Size = new Size(48, 20);
            lblAsorti.TabIndex = 9;
            lblAsorti.Text = "Asorti";
            cmbAsorti.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsorti.Location = new Point(120, 68);
            cmbAsorti.Name = "cmbAsorti";
            cmbAsorti.Size = new Size(280, 28);
            cmbAsorti.TabIndex = 1;
            cmbAsorti.SelectedIndexChanged += cmbAsorti_SelectedIndexChanged;
            lblDagilim.Location = new Point(23, 108);
            lblDagilim.Name = "lblDagilim";
            lblDagilim.Size = new Size(377, 24);
            lblDagilim.TabIndex = 10;
            lblDagilim.Text = "Koli dağılımı: asortiyi seçin.";
            lblSayaCift.AutoSize = true;
            lblSayaCift.Location = new Point(23, 147);
            lblSayaCift.Name = "lblSayaCift";
            lblSayaCift.Size = new Size(69, 20);
            lblSayaCift.TabIndex = 11;
            lblSayaCift.Text = "Saya çifti";
            txtSayaCift.Location = new Point(120, 143);
            txtSayaCift.Name = "txtSayaCift";
            txtSayaCift.Size = new Size(280, 27);
            txtSayaCift.TabIndex = 2;
            btnEkle.Location = new Point(23, 192);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(89, 40);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            btnDuzelt.Location = new Point(119, 192);
            btnDuzelt.Name = "btnDuzelt";
            btnDuzelt.Size = new Size(89, 40);
            btnDuzelt.TabIndex = 4;
            btnDuzelt.Text = "Düzelt";
            btnDuzelt.UseVisualStyleBackColor = true;
            btnDuzelt.Click += btnDuzelt_Click;
            btnGeriAl.Location = new Point(215, 192);
            btnGeriAl.Name = "btnGeriAl";
            btnGeriAl.Size = new Size(89, 40);
            btnGeriAl.TabIndex = 5;
            btnGeriAl.Text = "Geri al";
            btnGeriAl.UseVisualStyleBackColor = true;
            btnGeriAl.Click += btnGeriAl_Click;
            btnSil.Location = new Point(311, 192);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(89, 40);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            lblModeller.AutoSize = true;
            lblModeller.Location = new Point(430, 27);
            lblModeller.Name = "lblModeller";
            lblModeller.Size = new Size(120, 20);
            lblModeller.TabIndex = 12;
            lblModeller.Text = "Kayıtlı modeller";
            lstModeller.Location = new Point(430, 55);
            lstModeller.Name = "lstModeller";
            lstModeller.Size = new Size(260, 184);
            lstModeller.TabIndex = 7;
            lstModeller.SelectedIndexChanged += lstModeller_SelectedIndexChanged;
            lblMesaj.Location = new Point(23, 255);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(667, 45);
            lblMesaj.TabIndex = 13;
            lblMesaj.Text = "Model adını yazın, asortiyi seçin ve saya çiftini girin. Düzeltmek için sağdaki listeden seçin.";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 315);
            Controls.Add(lblModelAdi);
            Controls.Add(txtModelAdi);
            Controls.Add(lblAsorti);
            Controls.Add(cmbAsorti);
            Controls.Add(lblDagilim);
            Controls.Add(lblSayaCift);
            Controls.Add(txtSayaCift);
            Controls.Add(btnEkle);
            Controls.Add(btnDuzelt);
            Controls.Add(btnGeriAl);
            Controls.Add(btnSil);
            Controls.Add(lblModeller);
            Controls.Add(lstModeller);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "PlanlamaciFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Planlamacı: Saya Malzemesi Girişi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblModelAdi;
        private TextBox txtModelAdi;
        private Label lblAsorti;
        private ComboBox cmbAsorti;
        private Label lblDagilim;
        private Label lblSayaCift;
        private TextBox txtSayaCift;
        private Button btnEkle;
        private Button btnDuzelt;
        private Button btnGeriAl;
        private Button btnSil;
        private Label lblModeller;
        private ListBox lstModeller;
        private Label lblMesaj;
    }
}
