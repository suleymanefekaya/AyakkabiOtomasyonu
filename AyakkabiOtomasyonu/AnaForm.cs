using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class AnaForm : Form
    {
        private readonly ModelUretimiServisi _servis;
        private Form? _acikEkran;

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
                EkraniGoster(new PlanlamaciFormu(_servis));
            }
            catch (Exception hata)
            {
                EkraniKapat();
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnSaya_Click(object? sender, EventArgs e)
        {
            try
            {
                EkraniGoster(new SayaFormu(_servis));
            }
            catch (Exception hata)
            {
                EkraniKapat();
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnBantBasi_Click(object? sender, EventArgs e)
        {
            try
            {
                EkraniGoster(new BantBasiFormu(_servis));
            }
            catch (Exception hata)
            {
                EkraniKapat();
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnPaketleme_Click(object? sender, EventArgs e)
        {
            try
            {
                EkraniGoster(new PaketlemeFormu(_servis));
            }
            catch (Exception hata)
            {
                EkraniKapat();
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnDepo_Click(object? sender, EventArgs e)
        {
            try
            {
                EkraniGoster(new DepoFormu(_servis));
            }
            catch (Exception hata)
            {
                EkraniKapat();
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnMudur_Click(object? sender, EventArgs e)
        {
            try
            {
                EkraniGoster(new MudurFormu(_servis));
            }
            catch (Exception hata)
            {
                EkraniKapat();
                lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata);
            }
        }

        private void btnAnaEkran_Click(object? sender, EventArgs e)
        {
            EkraniKapat();
            TablolariGoster();
        }

        private void EkraniGoster(Form ekran)
        {
            EkraniKapat();

            ekran.TopLevel = false;
            ekran.FormBorderStyle = FormBorderStyle.None;
            ekran.Location = new Point(0, lblEkran.Bottom);
            pnlIcerik.Controls.Add(ekran);

            lblEkran.Text = ekran.Text;
            pnlAna.Visible = false;
            pnlIcerik.Visible = true;
            ekran.Show();
            _acikEkran = ekran;
        }

        private void EkraniKapat()
        {
            pnlIcerik.Visible = false;
            pnlAna.Visible = true;

            if (_acikEkran != null)
            {
                _acikEkran.Close();
                _acikEkran = null;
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
