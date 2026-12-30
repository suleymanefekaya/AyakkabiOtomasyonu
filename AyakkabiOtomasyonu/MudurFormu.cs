using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class MudurFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public MudurFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;
            RaporuGoster();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (_servis.Listele().Length == 0)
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
            UretimRaporu rapor = _servis.RaporAl();

            try
            {
                File.WriteAllLines(dosyaAdi, rapor.RaporSatirlari());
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
            UretimRaporu rapor = _servis.RaporAl();

            lstRapor.Items.Clear();
            foreach (string satir in rapor.RaporSatirlari())
            {
                lstRapor.Items.Add(satir);
            }
        }
    }
}
