namespace AyakkabiOtomasyonu
{
    partial class BaglantiFormu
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
            lblSunucu = new Label();
            txtSunucu = new TextBox();
            lblPort = new Label();
            numPort = new NumericUpDown();
            lblVeritabani = new Label();
            txtVeritabani = new TextBox();
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            lblParola = new Label();
            txtParola = new TextBox();
            btnBaglan = new Button();
            btnBaglanmadan = new Button();
            lblMesaj = new Label();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            SuspendLayout();
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(23, 27);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Size = new Size(57, 20);
            lblSunucu.TabIndex = 7;
            lblSunucu.Text = "Sunucu";
            txtSunucu.Location = new Point(130, 23);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(290, 27);
            txtSunucu.TabIndex = 0;
            lblPort.AutoSize = true;
            lblPort.Location = new Point(23, 69);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(35, 20);
            lblPort.TabIndex = 8;
            lblPort.Text = "Port";
            numPort.Location = new Point(130, 65);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(120, 27);
            numPort.TabIndex = 1;
            numPort.Value = new decimal(new int[] { 3306, 0, 0, 0 });
            lblVeritabani.AutoSize = true;
            lblVeritabani.Location = new Point(23, 111);
            lblVeritabani.Name = "lblVeritabani";
            lblVeritabani.Size = new Size(80, 20);
            lblVeritabani.TabIndex = 9;
            lblVeritabani.Text = "Veri tabanı";
            txtVeritabani.Location = new Point(130, 107);
            txtVeritabani.Name = "txtVeritabani";
            txtVeritabani.Size = new Size(290, 27);
            txtVeritabani.TabIndex = 2;
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(23, 153);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(92, 20);
            lblKullanici.TabIndex = 10;
            lblKullanici.Text = "Kullanıcı adı";
            txtKullanici.Location = new Point(130, 149);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(290, 27);
            txtKullanici.TabIndex = 3;
            lblParola.AutoSize = true;
            lblParola.Location = new Point(23, 195);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(50, 20);
            lblParola.TabIndex = 11;
            lblParola.Text = "Parola";
            txtParola.Location = new Point(130, 191);
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(290, 27);
            txtParola.TabIndex = 4;
            txtParola.UseSystemPasswordChar = true;
            btnBaglan.Location = new Point(23, 238);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(190, 40);
            btnBaglan.TabIndex = 5;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            btnBaglan.Click += btnBaglan_Click;
            btnBaglanmadan.Location = new Point(230, 238);
            btnBaglanmadan.Name = "btnBaglanmadan";
            btnBaglanmadan.Size = new Size(190, 40);
            btnBaglanmadan.TabIndex = 6;
            btnBaglanmadan.Text = "Bağlanmadan dene";
            btnBaglanmadan.UseVisualStyleBackColor = true;
            btnBaglanmadan.Click += btnBaglanmadan_Click;
            lblMesaj.Location = new Point(23, 293);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(397, 65);
            lblMesaj.TabIndex = 12;
            lblMesaj.Text = "Bağlantı bilgilerini girin. Bağlanmadan denerseniz kayıtlar program kapanınca silinir.";
            AcceptButton = btnBaglan;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 370);
            Controls.Add(lblSunucu);
            Controls.Add(txtSunucu);
            Controls.Add(lblPort);
            Controls.Add(numPort);
            Controls.Add(lblVeritabani);
            Controls.Add(txtVeritabani);
            Controls.Add(lblKullanici);
            Controls.Add(txtKullanici);
            Controls.Add(lblParola);
            Controls.Add(txtParola);
            Controls.Add(btnBaglan);
            Controls.Add(btnBaglanmadan);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BaglantiFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Veri Tabanı Bağlantısı";
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblPort;
        private NumericUpDown numPort;
        private Label lblVeritabani;
        private TextBox txtVeritabani;
        private Label lblKullanici;
        private TextBox txtKullanici;
        private Label lblParola;
        private TextBox txtParola;
        private Button btnBaglan;
        private Button btnBaglanmadan;
        private Label lblMesaj;
    }
}
