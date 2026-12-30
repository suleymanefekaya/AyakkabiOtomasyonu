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
            lblRapor = new Label();
            lstRapor = new ListBox();
            btnKaydet = new Button();
            lblMesaj = new Label();
            dlgKaydet = new SaveFileDialog();
            SuspendLayout();
            lblRapor.AutoSize = true;
            lblRapor.Location = new Point(23, 20);
            lblRapor.Name = "lblRapor";
            lblRapor.Size = new Size(103, 20);
            lblRapor.TabIndex = 2;
            lblRapor.Text = "Üretim raporu";
            lstRapor.HorizontalScrollbar = true;
            lstRapor.Location = new Point(23, 47);
            lstRapor.Name = "lstRapor";
            lstRapor.Size = new Size(597, 344);
            lstRapor.TabIndex = 0;
            btnKaydet.Location = new Point(445, 405);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(175, 40);
            btnKaydet.TabIndex = 1;
            btnKaydet.Text = "Raporu kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            lblMesaj.Location = new Point(23, 415);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(405, 24);
            lblMesaj.TabIndex = 3;
            lblMesaj.Text = "Raporu metin dosyası olarak kaydedebilirsiniz.";
            dlgKaydet.DefaultExt = "txt";
            dlgKaydet.FileName = "uretim-raporu.txt";
            dlgKaydet.Filter = "Metin dosyası (*.txt)|*.txt";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 463);
            Controls.Add(lblRapor);
            Controls.Add(lstRapor);
            Controls.Add(btnKaydet);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MudurFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Üretim Müdürü: Rapor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRapor;
        private ListBox lstRapor;
        private Button btnKaydet;
        private Label lblMesaj;
        private SaveFileDialog dlgKaydet;
    }
}
