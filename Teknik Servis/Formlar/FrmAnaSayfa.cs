using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            gridControl1.DataSource = (from x in db.TblUrun
                                       select new
                                       {
                                           x.AD,
                                           x.Stok
                                       }).Where(x => x.Stok < 30).ToList();
            gridControl2.DataSource = (from y in db.TblCari
                                       select new
                                       {
                                           y.AD,
                                           y.SOYAD,
                                           y.IL,
                                           y.ILCE,
                                           y.TELEFON

                                       }).ToList();
            gridControl3.DataSource = db.ürünkategori().ToList();

            DateTime bugün = DateTime.Today;
            var deger = (from x in db.TblNotlarım.OrderBy(y => y.TARIH)
                         where (x.TARIH == bugün)
                         select new { x.BASLIK, x.ICERIK });
            gridControl4.DataSource = deger.ToList();


            string konu1, ad1, konu2, ad2, konu3, ad3, konu4, ad4,konu5,ad5;
            string konu6, ad6, konu7, ad7, konu8, ad8, konu9, ad9,konu10,ad10;
            
            konu1 = db.Tblİletisim.First(x => x.ID == 1).KONU;
            ad1 = db.Tblİletisim.First(x => x.ID == 1).ADSOYAD;
            labelControl1.Text = konu1 + " " + ad1;

            konu2 = db.Tblİletisim.First(x => x.ID == 2).KONU;
            ad2 = db.Tblİletisim.First(x => x.ID == 2).ADSOYAD;
            labelControl2.Text = konu2 + " " + ad2;

            konu3 = db.Tblİletisim.First(x => x.ID == 3).KONU;
            ad3 = db.Tblİletisim.First(x => x.ID == 3).ADSOYAD;
            labelControl3.Text = konu2 + " " + ad3;

            konu4 = db.Tblİletisim.First(x => x.ID == 4).KONU;
            ad4 = db.Tblİletisim.First(x => x.ID == 4).ADSOYAD;
            labelControl4.Text = konu4 + " " + ad4;

            konu5 = db.Tblİletisim.First(x => x.ID == 5).KONU;
            ad5 = db.Tblİletisim.First(x => x.ID == 5).ADSOYAD;
            labelControl5.Text = konu5 + " " + ad5;

            konu6 = db.Tblİletisim.First(x => x.ID == 6).KONU;
            ad6 = db.Tblİletisim.First(x => x.ID == 6).ADSOYAD;
            labelControl6.Text = konu6 + " " + ad6;

            konu7 = db.Tblİletisim.First(x => x.ID == 7).KONU;
            ad7 = db.Tblİletisim.First(x => x.ID == 7).ADSOYAD;
            labelControl7.Text = konu7 + " " + ad7;

            konu8 = db.Tblİletisim.First(x => x.ID == 8).KONU;
            ad8 = db.Tblİletisim.First(x => x.ID == 8).ADSOYAD;
            labelControl8.Text = konu8 + " " + ad8;

            konu9 = db.Tblİletisim.First(x => x.ID == 9).KONU;
            ad9 = db.Tblİletisim.First(x => x.ID == 9).ADSOYAD;
            labelControl9.Text = konu9 + " " + ad9;

            konu10 = db.Tblİletisim.First(x => x.ID == 10).KONU;
            ad10 = db.Tblİletisim.First(x => x.ID == 10).ADSOYAD;
            labelControl10.Text = konu10 + " " + ad10;
        }

        private void groupControl2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
