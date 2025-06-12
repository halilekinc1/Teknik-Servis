using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmFaturaKalemleri : Form
    {
        public FrmFaturaKalemleri()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void BrnAra_Click(object sender, EventArgs e)
        {
            int ıd = Convert.ToInt32(TxtId.Text);
            var degerler = (from u in db.TblFaturaDetay
                            select new
                            {
                                u.FATURADETAYID,
                                u.URUN,
                                u.ADET,
                                u.FIYAT,
                                u.TUTAR,
                                u.FATURAID,
                            }).Where(x => x.FATURAID == ıd);

            gridControl1.DataSource = degerler.ToList();
        }
    }
}
