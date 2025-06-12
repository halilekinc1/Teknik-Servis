using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmUrunSatıs : Form
    {
        public FrmUrunSatıs()
        {
            InitializeComponent();
        }

        private void FrmUrunSatıs_Load(object sender, EventArgs e)
        {
            TxtUrun.Properties.DataSource = (from x in db.TblUrun
                                           select new
                                           {
                                               x.ID,
                                               x.AD
                                           }).ToList();
            Txtcari.Properties.DataSource = (from x in db.TblCari
                                             select new
                                             {
                                                 x.ID,
                                                AD= x.AD + x.SOYAD
                                             }).ToList();
            TxtPersonel.Properties.DataSource = (from x in db.TblPersonel
                                             select new
                                             {
                                                 x.ID,
                                                 AD = x.AD + x.SOYAD
                                             }).ToList();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblUrunHareket t = new TblUrunHareket();
            t.URUN = int.Parse(TxtUrun.EditValue.ToString());
            t.MUSTERİ = int.Parse(Txtcari.EditValue.ToString());
            t.PERSONEL = short.Parse(TxtPersonel.EditValue.ToString());
            t.TARIH = DateTime.Parse(TxtTarih.Text);
            t.FIYAT = decimal.Parse(TxtSatısfiyat.Text);
            t.URUNSERINO = TxtSeriNo.Text;
            db.TblUrunHareket.Add(t);
            db.SaveChanges();
            MessageBox.Show("Ürün Satışı Tamamlandı");
        }

        private void Btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
