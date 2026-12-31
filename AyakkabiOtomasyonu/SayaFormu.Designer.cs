namespace AyakkabiOtomasyonu
{
    partial class SayaFormu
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
            lblCift = new Label();
            txtCift = new TextBox();
            btnBantBasinaVer = new Button();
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
            lblCift.AutoSize = true;
            lblCift.Location = new Point(23, 132);
            lblCift.Name = "lblCift";
            lblCift.Size = new Size(32, 20);
            lblCift.TabIndex = 5;
            lblCift.Text = "Çift";
            txtCift.Location = new Point(120, 128);
            txtCift.Name = "txtCift";
            txtCift.Size = new Size(110, 27);
            txtCift.TabIndex = 1;
            btnBantBasinaVer.Location = new Point(245, 122);
            btnBantBasinaVer.Name = "btnBantBasinaVer";
            btnBantBasinaVer.Size = new Size(175, 40);
            btnBantBasinaVer.TabIndex = 2;
            btnBantBasinaVer.Text = "Bant başına ver";
            btnBantBasinaVer.UseVisualStyleBackColor = true;
            btnBantBasinaVer.Click += btnBantBasinaVer_Click;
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
            Controls.Add(lblCift);
            Controls.Add(txtCift);
            Controls.Add(btnBantBasinaVer);
            Controls.Add(btnGeriAl);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SayaFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Saya Tarafı: Bant Başına Ver";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUretim;
        private ComboBox cmbUretim;
        private Label lblDurum;
        private Label lblCift;
        private TextBox txtCift;
        private Button btnBantBasinaVer;
        private Button btnGeriAl;
        private Label lblMesaj;
    }
}
