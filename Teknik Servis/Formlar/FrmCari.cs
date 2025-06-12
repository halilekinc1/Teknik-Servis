using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmCari : Form
    {
        public FrmCari()
        {
            InitializeComponent();
        }
        int secilen;
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }
        void liste()
        {
            gridControl1.DataSource = (from x in db.TblCari
                                       select new
                                       {
                                           x.ID,
                                           x.AD,
                                           x.SOYAD,
                                           x.MAIL,
                                           x.TELEFON,
                                           x.IL,
                                           x.ILCE
                                       }).ToList();
            labelControl11.Text = db.TblCari.Count().ToString();
        }
        private void FrmCari_Load(object sender, EventArgs e)
        {


            txtİl.Properties.DataSource = (from x in db.iller
                                           select new
                                           {
                                               x.id,
                                               x.sehir
                                           }).ToList();
            labelControl15.Text = db.TblCari.Select(x => x.IL).Distinct().Count().ToString();
            labelControl17.Text = db.TblCari.Select(x => x.ILCE).Distinct().Count().ToString();
            labelControl11.Text = db.TblCari.Count().ToString();

            var degerler = from u in db.TblCari
                           select new
                           {
                               u.ID,
                               u.AD,
                               u.TELEFON,

                           };
            gridControl1.DataSource = degerler.ToList();
        }

        private void Txtİlce_EnabledChanged(object sender, EventArgs e)
        {
        }
        private void Txtİlce_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            secilen = int.Parse(txtİl.EditValue.ToString());
            Txtİlce.Properties.DataSource = (from y in db.ilceler
                                             select new
                                             {
                                                 y.id,
                                                 y.ilce,
                                                 y.sehir
                                             }).Where(z => z.sehir == secilen).ToList();
        }
        private void txtİl_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {

        }

        private void txtİl_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void txtİlEditValueChanged(object sender, EventArgs e)
        {
            secilen = int.Parse(txtİl.EditValue.ToString());
            Txtİlce.Properties.DataSource = (from y in db.ilceler
                                             select new
                                             {
                                                 y.id,
                                                 y.ilce,
                                                 y.sehir
                                             }).Where(z => z.sehir == secilen).ToList();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (txtcariAd.Text != "" & txtcarisoyad.Text != "" & txtcariAd.Text.Length <= 20)
            {


                TblCari t = new TblCari();
                t.AD = txtcariAd.Text;
                t.SOYAD = txtcarisoyad.Text;
                t.TELEFON = txttelefon.Text;
                t.BANKA = txtbanka.Text;
                t.VERGIDAIRESI = txtvergidairesi.Text;
                t.SATATU = txtstatu.Text;
                db.TblCari.Add(t);
                db.SaveChanges();
                MessageBox.Show("Yeni Cari Sisteme Eklendi");
                liste();
            }
            else
                MessageBox.Show("Hatalı Giriş Yeniden Deneyiniz");
        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelControl13_Click(object sender, EventArgs e)
        {

        }
    }
}
