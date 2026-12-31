using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class AnaForm : Form
    {
        private readonly ModelUretimiServisi _servis;

        public AnaForm(ModelUretimiServisi servis)
        {
            _servis = servis;
            InitializeComponent();
            cmbAsortiFiltre.SelectedIndex = 0;
        }

        private void txtArama_TextChanged(object? sender, EventArgs e)
        {
            UretimiGoster();
        }

        private void cmbAsortiFiltre_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UretimiGoster();
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtArama.Clear();
            cmbAsortiFiltre.SelectedIndex = 0;
        }

        private void btnPlanlamaci_Click(object? sender, EventArgs e)
        {
            try
            {
                using PlanlamaciFormu form = new PlanlamaciFormu(_servis);
                form.ShowDialog(this);
                TablolariGoster();
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnSaya_Click(object? sender, EventArgs e)
        {
            try
            {
                using SayaFormu form = new SayaFormu(_servis);
                form.ShowDialog(this);
                TablolariGoster();
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnBantBasi_Click(object? sender, EventArgs e)
        {
            try
            {
                using BantBasiFormu form = new BantBasiFormu(_servis);
                form.ShowDialog(this);
                TablolariGoster();
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnPaketleme_Click(object? sender, EventArgs e)
        {
            try
            {
                using PaketlemeFormu form = new PaketlemeFormu(_servis);
                form.ShowDialog(this);
                TablolariGoster();
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnDepo_Click(object? sender, EventArgs e)
        {
            try
            {
                using DepoFormu form = new DepoFormu(_servis);
                form.ShowDialog(this);
                TablolariGoster();
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnMudur_Click(object? sender, EventArgs e)
        {
            try
            {
                using MudurFormu form = new MudurFormu(_servis);
                form.ShowDialog(this);
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void TablolariGoster()
        {
            UretimiGoster();
            GecmisiGoster();
        }

        private void UretimiGoster()
        {
            string asortiAdi = cmbAsortiFiltre.SelectedIndex > 0 ? cmbAsortiFiltre.Text : "";

            dgvUretim.Rows.Clear();

            try
            {
                foreach (ModelUretimi uretim in _servis.Ara(txtArama.Text, asortiAdi))
                {
                    dgvUretim.Rows.Add(uretim.TamAd, uretim.Asorti.Ad, uretim.SayaMalzemesiCift,
                        uretim.BekleyenSaya, uretim.BantBasindaBekleyenCift, uretim.BanttakiCift,
                        uretim.KapatilanKoli + " koli (" + uretim.KoliyeGirenCift + " çift)",
                        uretim.DepodakiKoli + " koli", uretim.SatilanKoli + " koli");
                }

                lblMesaj.Text = "";
            }
            catch (Exception hata)
            {
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void GecmisiGoster()
        {
            dgvGecmis.Rows.Clear();
            foreach (IslemKaydi kayit in _servis.GecmisiAl())
            {
                dgvGecmis.Rows.Add(kayit.ModelAdi, kayit.Islem, kayit.Miktar);
            }
        }
    }
}
