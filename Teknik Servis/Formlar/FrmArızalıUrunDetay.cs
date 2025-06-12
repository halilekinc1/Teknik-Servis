using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmArızalıUrunDetay : Form
    {
        public FrmArızalıUrunDetay()
        {
            InitializeComponent();
        }

        private void FrmArızalıUrunDetay_Load(object sender, EventArgs e)
        {
            TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
            gridControl1.DataSource = (from x in db.Tbluruntakıp
                                       select new
                                       {
                                           x.TAKIPID,
                                           x.SERİNO,
                                           x.TARIH,
                                           x.ACIKLAMA
                                       }).ToList();


        }
    }
}
