using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teknik_Servis.İletişim
{
    public partial class FrmGelenKutusu : Form
    {
        public FrmGelenKutusu()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmGelenKutusu_Load(object sender, EventArgs e)
        {
            labelControl11.Text = db.Tblİletisim.Count().ToString();
            labelControl13.Text = db.Tblİletisim.Where(x => x.KONU == "Teşekkür").Count().ToString();
            labelControl15.Text = db.Tblİletisim.Where(x => x.KONU == "Rica").Count().ToString();
            labelControl17.Text = db.Tblİletisim.Where(x => x.KONU == "Şikayet").Count().ToString();

            gridControl1.DataSource = (from x in db.Tblİletisim
                                       select new
                                       {
                                           x.ID,
                                           x.ADSOYAD,
                                           x.KONU,
                                           x.MAIL,
                                           x.MESAJ
                                       }).ToList();

            labelControl1.Text = db.TblPersonel.Count().ToString();
            labelControl3.Text = db.TblCari.Count().ToString();
            labelControl5.Text = db.TblKategori.Count().ToString();
            labelControl7.Text = db.TblUrun.Count().ToString();
        }
    }
}
