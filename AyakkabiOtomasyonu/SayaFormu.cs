using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class SayaFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public SayaFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;

            cmbUretim.DisplayMember = nameof(ModelUretimi.TamAd);
            foreach (ModelUretimi uretim in _servis.Listele())
            {
                cmbUretim.Items.Add(uretim);
            }
        }

        private void btnBantBasinaVer_Click(object? sender, EventArgs e)
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Önce modeli seçin.";
                return;
            }

            int cift;
            if (!int.TryParse(txtCift.Text, out cift) || cift <= 0)
            {
                lblMesaj.Text = "Çift sayısına sıfırdan büyük bir sayı girin.";
                return;
            }

            if (!_servis.BantBasinaVer(secili, cift))
            {
                lblMesaj.Text = "Bekleyen sayadan fazlası verilemez.";
                return;
            }

            txtCift.Clear();
            lblMesaj.Text = cift + " çift bant başına verildi.";
            DurumuGoster();
        }

        private void cmbUretim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DurumuGoster();
        }

        private void DurumuGoster()
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
                return;

            lblDurum.Text = "Bekleyen saya: " + secili.BekleyenSaya + " çift";
        }
    }
}
