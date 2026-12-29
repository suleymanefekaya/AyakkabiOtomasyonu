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
            foreach (ModelUretimi uretim in _servis.Listele())
            {
                cmbUretim.Items.Add(uretim);
            }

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
                dgvSatislar.Rows.Add(satis.Tarih.ToString("dd.MM.yyyy HH:mm"), satis.MusteriAdi,
                    satis.Uretim.TamAd, satis.KoliSayisi, satis.CiftSayisi);
            }
        }
    }
}
