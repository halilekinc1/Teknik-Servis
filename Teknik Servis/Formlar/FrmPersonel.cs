using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            var degerler = from u in db.TblPersonel
                           select new
                           {
                               u.ID,
                               u.AD,
                               u.SOYAD,
                               u.DEPARTMAN,
                               u.MAIL,
                               u.TELEFON,
                           };

            gridControl1.DataSource = db.TblPersonel.ToList();

            lookUpEdit1.Properties.DataSource = (from x in db.TblDepartman
                                                 select new
                                                 {
                                                     x.ID,
                                                     x.AD
                                                 }).ToList();



            string ad1, soyad1, ad2, soyad2, ad3, soyad3, ad4, soyad4;
            ad1 = db.TblPersonel.First(x => x.ID == 1).AD;
            soyad1 = db.TblPersonel.First(x => x.ID == 1).SOYAD;

            ad2 = db.TblPersonel.First(x => x.ID == 2).AD;
            soyad2 = db.TblPersonel.First(x => x.ID == 2).SOYAD;

            ad3 = db.TblPersonel.First(x => x.ID == 3).AD;
            soyad3 = db.TblPersonel.First(x => x.ID == 3).SOYAD;

            ad4 = db.TblPersonel.First(x => x.ID == 4).AD;
            soyad4 = db.TblPersonel.First(x => x.ID == 4).SOYAD;

            //ilk personelin verilerini çekilmesi
            labelControl6.Text = db.TblPersonel.First(x => x.ID == 1).MAIL;
            labelControl5.Text = db.TblPersonel.First(x => x.DEPARTMAN == 1).TblDepartman.AD;
            labelControl4.Text = ad1 + " " + soyad1;
            //ikinci personelin verilerin çekilmesi
            labelControl9.Text = db.TblPersonel.First(x => x.ID == 2).MAIL;
            labelControl8.Text = db.TblPersonel.First(x => x.DEPARTMAN == 2).TblDepartman.AD;
            labelControl7.Text = ad2 + " " + soyad2;
            //üçüncü personelin verilerini çekilmesi
            labelControl15.Text = db.TblPersonel.First(x => x.ID == 3).MAIL;
            labelControl14.Text = db.TblPersonel.First(x => x.DEPARTMAN == 3).TblDepartman.AD;
            labelControl13.Text = ad3 + " " + soyad3;
            //dördüncü personelin çekilmesi
            labelControl21.Text = db.TblPersonel.First(x => x.ID == 4).MAIL;
            labelControl20.Text = db.TblPersonel.First(x => x.DEPARTMAN == 4).TblDepartman.AD;
            labelControl19.Text = ad4 + " " + soyad4;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblPersonel t = new TblPersonel();
            t.AD = TxtAd.Text;
            t.SOYAD = TxtSoyad.Text;
            t.DEPARTMAN = byte.Parse(lookUpEdit1.EditValue.ToString());
            t.MAIL = TxtMail.Text;
            db.TblPersonel.Add(t);
            db.SaveChanges();
            MessageBox.Show("Yeni Personel Kaydı Başarılı");
        }
    }
}
