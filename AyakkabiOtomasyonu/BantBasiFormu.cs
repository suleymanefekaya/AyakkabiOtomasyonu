using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class BantBasiFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public BantBasiFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;

            cmbUretim.DisplayMember = nameof(ModelUretimi.TamAd);
            foreach (ModelUretimi uretim in _servis.Listele())
            {
                cmbUretim.Items.Add(uretim);
            }
        }

        private void btnBandaGonder_Click(object? sender, EventArgs e)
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

            try
            {
                if (!_servis.BandaGonder(secili, cift))
                {
                    lblMesaj.Text = "Bant başında bekleyenden fazlası gönderilemez.";
                    return;
                }

                txtCift.Clear();
                lblMesaj.Text = cift + " çift banda gönderildi.";
                DurumuGoster();
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void btnGeriAl_Click(object? sender, EventArgs e)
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

            try
            {
                if (!_servis.BanttanGeriAl(secili, cift))
                {
                    lblMesaj.Text = "Yalnızca banttaki çift geri alınabilir: " + secili.BanttakiCift + " çift.";
                    return;
                }

                txtCift.Clear();
                lblMesaj.Text = cift + " çift banttan geri alındı.";
                DurumuGoster();
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void HatayiGoster(Exception hata)
        {
            cmbUretim.Items.Clear();
            lblDurum.Text = "Seçili model yok.";
            lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata) + " Formu kapatıp yeniden açın, son durumu kontrol edin.";
        }

        private void cmbUretim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DurumuGoster();
        }

        private void DurumuGoster()
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
                return;

            lblDurum.Text = "Bant başında bekleyen: " + secili.BantBasindaBekleyenCift + " çift";
        }
    }
}
