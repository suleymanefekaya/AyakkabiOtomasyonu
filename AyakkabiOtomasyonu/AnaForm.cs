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

        private void TablolariGoster()
        {
            dgvUretim.Rows.Clear();
            foreach (ModelUretimi uretim in _servis.Listele())
            {
                dgvUretim.Rows.Add(uretim.TamAd, uretim.Asorti.Ad, uretim.SayaMalzemesiCift,
                    uretim.BekleyenSaya, uretim.BantBasindaBekleyenCift, uretim.BanttakiCift,
                    uretim.KapatilanKoli + " koli (" + uretim.KoliyeGirenCift + " çift)");
            }

            dgvGecmis.Rows.Clear();
            foreach (IslemKaydi kayit in _servis.GecmisiAl())
            {
                dgvGecmis.Rows.Add(kayit.ModelAdi, kayit.Islem, kayit.Miktar);
            }
        }
    }
}
