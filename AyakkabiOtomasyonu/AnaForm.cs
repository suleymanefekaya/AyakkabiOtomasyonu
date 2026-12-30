using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class AnaForm : Form
    {
        private readonly ModelUretimiServisi _servis = new ModelUretimiServisi();

        public AnaForm()
        {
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
            using PlanlamaciFormu form = new PlanlamaciFormu(_servis);
            form.ShowDialog(this);
            TablolariGoster();
        }

        private void btnSaya_Click(object? sender, EventArgs e)
        {
            using SayaFormu form = new SayaFormu(_servis);
            form.ShowDialog(this);
            TablolariGoster();
        }

        private void btnBantBasi_Click(object? sender, EventArgs e)
        {
            using BantBasiFormu form = new BantBasiFormu(_servis);
            form.ShowDialog(this);
            TablolariGoster();
        }

        private void btnPaketleme_Click(object? sender, EventArgs e)
        {
            using PaketlemeFormu form = new PaketlemeFormu(_servis);
            form.ShowDialog(this);
            TablolariGoster();
        }

        private void btnDepo_Click(object? sender, EventArgs e)
        {
            using DepoFormu form = new DepoFormu(_servis);
            form.ShowDialog(this);
            TablolariGoster();
        }

        private void btnMudur_Click(object? sender, EventArgs e)
        {
            using MudurFormu form = new MudurFormu(_servis);
            form.ShowDialog(this);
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
            foreach (ModelUretimi uretim in _servis.Ara(txtArama.Text, asortiAdi))
            {
                dgvUretim.Rows.Add(uretim.TamAd, uretim.Asorti.Ad, uretim.SayaMalzemesiCift,
                    uretim.BekleyenSaya, uretim.BantBasindaBekleyenCift, uretim.BanttakiCift,
                    uretim.KapatilanKoli + " koli (" + uretim.KoliyeGirenCift + " çift)",
                    uretim.DepodakiKoli + " koli", uretim.SatilanKoli + " koli");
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
