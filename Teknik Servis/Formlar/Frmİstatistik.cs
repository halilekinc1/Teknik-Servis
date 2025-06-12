using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class Frmİstatistik : Form
    {
        public Frmİstatistik()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void Frmİstatistik_Load(object sender, EventArgs e)
        {
            labelControl2.Text = db.TblUrun.Count().ToString();
            labelControl3.Text = db.TblKategori.Count().ToString();
            labelControl7.Text = db.TblUrun.Sum(x => x.Stok).ToString();
            labelControl13.Text = (from x in db.TblUrun
                                   orderby x.Stok descending
                                   select x.AD).FirstOrDefault();
            labelControl15.Text = (from x in db.TblUrun
                                   orderby x.Stok ascending
                                   select x.AD).FirstOrDefault();
            labelControl7.Text = "10";
            labelControl21.Text = (from x in db.TblUrun
                                   orderby x.Satısfiyat descending
                                   select x.AD).FirstOrDefault();
            labelControl23.Text = (from x in db.TblUrun
                                   orderby x.Satısfiyat ascending
                                   select x.AD).FirstOrDefault();
            labelControl35.Text = db.TblUrun.Count(x => x.Kategori == 4).ToString();
            labelControl39.Text = db.TblUrun.Count(x => x.Kategori == 1).ToString();
            labelControl43.Text = db.TblUrun.Count(x => x.Kategori == 3).ToString();
            labelControl17.Text = (from x in db.TblUrun
                                   select x.Marka).Distinct().Count().ToString();
            labelControl33.Text = db.TblUrunkabul.Count().ToString();
            labelControl19.Text = db.makskategoriürün().FirstOrDefault();
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
