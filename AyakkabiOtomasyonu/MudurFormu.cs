using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class MudurFormu : Form
    {
        private readonly UretimRaporu _rapor;

        public MudurFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _rapor = servis.RaporAl();
            RaporuGoster();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (_rapor.ToplamSayaCift == 0)
            {
                lblMesaj.Text = "Kaydedilecek üretim yok.";
                return;
            }

            if (dlgKaydet.ShowDialog(this) != DialogResult.OK)
            {
                lblMesaj.Text = "Kayıt iptal edildi.";
                return;
            }

            DosyayaYaz(dlgKaydet.FileName);
        }

        private void DosyayaYaz(string dosyaAdi)
        {
            try
            {
                File.WriteAllLines(dosyaAdi, _rapor.RaporSatirlari());
                lblMesaj.Text = "Rapor kaydedildi.";
            }
            catch (UnauthorizedAccessException)
            {
                lblMesaj.Text = "Bu konuma yazma izniniz yok.";
            }
            catch (IOException)
            {
                lblMesaj.Text = "Dosya yazılamadı.";
            }
        }

        private void RaporuGoster()
        {
            lblSaya.Text = "Saya: " + _rapor.ToplamSayaCift + " çift";
            lblBekleyen.Text = "Bekleyen: " + _rapor.ToplamBekleyenSaya + " çift";
            lblBantBasinda.Text = "Bant başında: " + _rapor.ToplamBantBasinda + " çift";
            lblBantta.Text = "Bantta: " + _rapor.ToplamBantta + " çift";
            lblKapatilan.Text = "Kapatılan: " + _rapor.ToplamKapatilanKoli + " koli";
            lblDepoda.Text = "Depoda: " + _rapor.ToplamDepodakiKoli + " koli";
            lblSatilan.Text = "Satılan: " + _rapor.ToplamSatilanKoli + " koli";

            dgvModeller.Rows.Clear();
            foreach (ModelUretimi uretim in _rapor.UretimleriAl())
            {
                dgvModeller.Rows.Add(uretim.TamAd, uretim.Asorti.Ad, uretim.SayaMalzemesiCift,
                    uretim.BanttakiCift + " çift", uretim.DepodakiKoli + " koli", uretim.SatilanKoli + " koli");
            }

            dgvSatislar.Rows.Clear();
            foreach (KoliSatisi satis in _rapor.SatislariAl())
            {
                dgvSatislar.Rows.Add(satis.Tarih, satis.MusteriAdi,
                    satis.Uretim.TamAd, satis.KoliSayisi);
            }
        }
    }
}
