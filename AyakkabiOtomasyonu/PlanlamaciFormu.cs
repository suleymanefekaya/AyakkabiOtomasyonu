using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class PlanlamaciFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public PlanlamaciFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;

            cmbModelAdi.Items.Add("Nize Airfry");
            cmbModelAdi.Items.Add("Pura Terfi");
            cmbModelAdi.Items.Add("Abidas Tren");

            Asorti[] asortiler = { new MerdaneAsorti(), new GarsonAsorti() };

            cmbAsorti.DisplayMember = nameof(Asorti.Ad);
            foreach (Asorti asorti in asortiler)
            {
                cmbAsorti.Items.Add(asorti);
            }

            lstModeller.DisplayMember = nameof(ModelUretimi.TamAd);
            ModelleriGoster(null);
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            string modelAdi = cmbModelAdi.Text.Trim();
            if (modelAdi.Length == 0)
            {
                lblMesaj.Text = "Model adını girin.";
                return;
            }

            if (cmbAsorti.SelectedItem is not Asorti asorti)
            {
                lblMesaj.Text = "Asortiyi seçin.";
                return;
            }

            int sayaCift;
            if (!int.TryParse(txtSayaCift.Text, out sayaCift) || sayaCift <= 0)
            {
                lblMesaj.Text = "Saya çiftine sıfırdan büyük bir sayı girin.";
                return;
            }

            ModelUretimi uretim = new ModelUretimi(modelAdi, asorti, sayaCift);
            if (!_servis.ModelEkle(uretim))
            {
                lblMesaj.Text = "Bu model zaten kayıtlı: " + uretim.TamAd;
                return;
            }

            ModelleriGoster(uretim);
            lblMesaj.Text = "Saya malzemesi kaydedildi.";
        }

        private void btnDuzelt_Click(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Düzeltilecek modeli listeden seçin.";
                return;
            }

            string modelAdi = cmbModelAdi.Text.Trim();
            if (modelAdi.Length == 0)
            {
                lblMesaj.Text = "Model adını girin.";
                return;
            }

            if (cmbAsorti.SelectedItem is not Asorti asorti)
            {
                lblMesaj.Text = "Asortiyi seçin.";
                return;
            }

            int sayaCift;
            if (!int.TryParse(txtSayaCift.Text, out sayaCift) || sayaCift <= 0)
            {
                lblMesaj.Text = "Saya çiftine sıfırdan büyük bir sayı girin.";
                return;
            }

            if (!_servis.ModelDuzelt(secili, modelAdi, asorti, sayaCift))
            {
                lblMesaj.Text = secili.UretimBasladi
                    ? "Üretim başladı. Model ve asorti değişmez, saya çifti en az " + secili.BantBasinaVerilenCift + " olmalı."
                    : "Bu model zaten kayıtlı.";
                return;
            }

            ModelleriGoster(secili);
            lblMesaj.Text = "Kayıt düzeltildi.";
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Silinecek modeli listeden seçin.";
                return;
            }

            if (!_servis.ModelSil(secili))
            {
                lblMesaj.Text = "Üretimi başlayan model silinemez.";
                return;
            }

            ModelleriGoster(null);
            lblMesaj.Text = "Kayıt silindi.";
        }

        private void lstModeller_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
                return;

            cmbModelAdi.Text = secili.ModelAdi;
            txtSayaCift.Text = secili.SayaMalzemesiCift.ToString();

            foreach (Asorti asorti in cmbAsorti.Items)
            {
                if (asorti.Ad == secili.Asorti.Ad)
                {
                    cmbAsorti.SelectedItem = asorti;
                    break;
                }
            }
        }

        private void cmbAsorti_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbAsorti.SelectedItem is not Asorti asorti)
                return;

            lblDagilim.Text = "Koli dağılımı: " + asorti.NumaraDagilimi();
        }

        private void ModelleriGoster(ModelUretimi? secilecek)
        {
            lstModeller.Items.Clear();

            foreach (ModelUretimi uretim in _servis.Listele())
            {
                lstModeller.Items.Add(uretim);
            }

            lstModeller.SelectedItem = secilecek;
        }
    }
}
