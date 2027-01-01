using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class BaglantiFormu : Form
    {
        public ModelUretimiServisi Servis { get; private set; } = new ModelUretimiServisi();

        public BaglantiFormu()
        {
            InitializeComponent();
            AyariGoster();
        }

        private void AyariGoster()
        {
            try
            {
                BaglantiAyari ayar = ModelUretimiServisi.BaglantiAyariniOku();
                txtSunucu.Text = ayar.Sunucu;
                txtVeritabani.Text = ayar.Veritabani;
                txtKullanici.Text = ayar.Kullanici;

                if (ayar.Port >= numPort.Minimum && ayar.Port <= numPort.Maximum)
                    numPort.Value = ayar.Port;

                if (txtKullanici.Text.Length > 0)
                    ActiveControl = txtParola;
            }
            catch (Exception)
            {
                lblMesaj.Text = "Ayar dosyası okunamadı. Bağlantı bilgilerini elle girin.";
            }
        }

        private void btnBaglan_Click(object? sender, EventArgs e)
        {
            string sunucu = txtSunucu.Text.Trim();
            string veritabani = txtVeritabani.Text.Trim();
            string kullanici = txtKullanici.Text.Trim();

            if (sunucu.Length == 0 || veritabani.Length == 0 || kullanici.Length == 0)
            {
                lblMesaj.Text = "Sunucu, veri tabanı ve kullanıcı alanlarını doldurun.";
                return;
            }

            try
            {
                ModelUretimiServisi servis = new ModelUretimiServisi(sunucu, (uint)numPort.Value,
                    veritabani, kullanici, txtParola.Text);
                servis.SatislariAl();

                Servis = servis;
                DialogResult = DialogResult.OK;
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnBaglanmadan_Click(object? sender, EventArgs e)
        {
            Servis = new ModelUretimiServisi();
            DialogResult = DialogResult.OK;
        }
    }
}
