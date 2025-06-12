using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmYeniArızalıUrunKaydı : Form
    {
        public FrmYeniArızalıUrunKaydı()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void BtnKaydet_Click(object sender, EventArgs e)
        {


            TblUrunkabul t = new TblUrunkabul();
            //t.CARİ = int.Parse(TxtMusteri.Text);
            t.GELISTARIH = DateTime.Parse(TxtTarih.Text);
            t.PERSONEL = short.Parse(lookUpEdit2.EditValue.ToString());
            t.CARİ = int.Parse(lookUpEdit1.EditValue.ToString());
            t.URUNSERİNO = TxtSeriNo.Text;
            t.URUNDURUMDETAY = "Ürün Kaydoldu";
            db.TblUrunkabul.Add(t);
            db.SaveChanges();
            MessageBox.Show("Arızalı Ürün Kaydı Başarıyla Eklendi");
        }

        private void FrmYeniArızalıUrunKaydı_Load(object sender, EventArgs e)
        {
            //Müşteri
            lookUpEdit1.Properties.DataSource = (from x in db.TblCari
                                                 select new
                                                 {
                                                     x.ID,
                                                     AD = x.AD + " " + x.SOYAD
                                                 }).ToList();
            //Personel
            lookUpEdit2.Properties.DataSource = (from x in db.TblPersonel
                                                 select new
                                                 {
                                                     x.ID,
                                                     AD = x.AD + " " + x.SOYAD
                                                 }).ToList();
        }

        private void Btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TxtTarih_Click(object sender, EventArgs e)
        {
            TxtTarih.Text = DateTime.Now.ToShortDateString();
        }
    }
}
