using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmSatıslar : Form
    {
        public FrmSatıslar()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmSatıslar_Load(object sender, EventArgs e)
        {
            var degerler = from x in db.TblUrunHareket
                           select new
                           {
                               x.HAREKETID,
                               x.TblUrun.AD,
                               MUSTERİ = x.TblCari.AD + " " + x.TblCari.SOYAD,
                               PERSONEL = x.TblPersonel.AD + x.TblPersonel.SOYAD,
                               x.TARIH,
                               x.ADET,
                               x.FIYAT,
                               x.URUNSERINO
                           };
            gridControl1.DataSource = degerler.ToList();
        }
    }
}
