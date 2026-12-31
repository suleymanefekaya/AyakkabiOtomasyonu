using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class DepoFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public DepoFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;

            cmbUretim.DisplayMember = nameof(ModelUretimi.TamAd);
            UretimleriGoster(0);
            SatislariGoster();
        }

        private void btnKoliSat_Click(object? sender, EventArgs e)
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Önce modeli seçin.";
                return;
            }

            string musteriAdi = txtMusteri.Text.Trim();
            if (musteriAdi.Length == 0)
            {
                lblMesaj.Text = "Müşteri adını girin.";
                return;
            }

            int koliSayisi;
            if (!int.TryParse(txtKoliSayisi.Text, out koliSayisi) || koliSayisi <= 0)
            {
                lblMesaj.Text = "Koli sayısına sıfırdan büyük bir sayı girin.";
                return;
            }

            try
            {
                if (!_servis.KoliSat(secili, musteriAdi, koliSayisi))
                {
                    lblMesaj.Text = "Depoda bu kadar koli yok.";
                    return;
                }

                txtKoliSayisi.Clear();
                lblMesaj.Text = musteriAdi + " müşterisine " + koliSayisi + " koli satıldı.";
                DurumuGoster();
                SatislariGoster();
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void btnSatisIptal_Click(object? sender, EventArgs e)
        {
            if (dgvSatislar.SelectedRows.Count == 0 || dgvSatislar.SelectedRows[0].Tag is not KoliSatisi satis)
            {
                lblMesaj.Text = "İptal edilecek satışı listeden seçin.";
                return;
            }

            DialogResult cevap = MessageBox.Show(this,
                satis.MusteriAdi + " müşterisine yapılan " + satis.KoliSayisi + " kolilik " + satis.Uretim.TamAd + " satışı iptal edilsin mi?",
                "Satış iptali", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
            {
                lblMesaj.Text = "Satış silinmedi.";
                return;
            }

            try
            {
                if (!_servis.SatisIptal(satis))
                {
                    lblMesaj.Text = "Satış iptal edilemedi.";
                    return;
                }

                UretimleriGoster(satis.Uretim.Id);
                SatislariGoster();
                lblMesaj.Text = "Satış iptal edildi, " + satis.KoliSayisi + " koli depoya döndü.";
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void UretimleriGoster(int secilecekId)
        {
            cmbUretim.Items.Clear();
            foreach (ModelUretimi uretim in _servis.Listele())
            {
                cmbUretim.Items.Add(uretim);

                if (uretim.Id == secilecekId)
                    cmbUretim.SelectedItem = uretim;
            }
        }

        private void HatayiGoster(Exception hata)
        {
            cmbUretim.Items.Clear();
            dgvSatislar.Rows.Clear();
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

            lblDurum.Text = "Depoda: " + secili.DepodakiKoli + " koli (" + secili.DepodakiKoli * secili.KoliBasinaCift + " çift), satılan: " + secili.SatilanKoli + " koli";
        }

        private void SatislariGoster()
        {
            dgvSatislar.Rows.Clear();
            foreach (KoliSatisi satis in _servis.SatislariAl())
            {
                int satir = dgvSatislar.Rows.Add(satis.Tarih, satis.MusteriAdi,
                    satis.Uretim.TamAd, satis.KoliSayisi, satis.CiftSayisi);
                dgvSatislar.Rows[satir].Tag = satis;
            }
        }
    }
}
