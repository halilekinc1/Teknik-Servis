using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmFaturaListesi : Form
    {
        public FrmFaturaListesi()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmFaturaListesi_Load(object sender, EventArgs e)
        {
            gridControl1.DataSource = db.TblFaturaBilgi.ToList();


            var degerler = from u in db.TblFaturaBilgi
                           select new
                           {
                               u.ID,
                               u.Seri,
                               u.SIRANO,
                               u.TARIH,
                               u.SAAT,
                               u.VERGIDAIRE,
                               CARİ = u.TblCari.AD + u.TblCari.SOYAD,
                               PERSONEL = u.TblPersonel.AD + u.TblPersonel.SOYAD
                           };

            gridControl1.DataSource = db.TblFaturaBilgi.ToList();

            lookUpEdit1.Properties.DataSource = (from x in db.TblCari
                                                 select new
                                                 {
                                                     x.ID,
                                                     AD = x.AD + x.SOYAD
                                                 }).ToList();

            lookUpEdit2.Properties.DataSource = (from x in db.TblPersonel
                                                 select new
                                                 {
                                                     x.ID,
                                                     AD = x.AD + x.SOYAD
                                                 }).ToList();
        }

        private void Btnlistele_Click(object sender, EventArgs e)
        {
            var degerler = from u in db.TblFaturaBilgi
                           select new
                           {
                               u.ID,
                               u.Seri,
                               u.SIRANO,
                               u.TARIH,
                               u.SAAT,
                               u.VERGIDAIRE,
                               CARİ = u.TblCari.AD + u.TblCari.SOYAD,
                               PERSONEL = u.TblPersonel.AD + u.TblPersonel.SOYAD
                           };

            gridControl1.DataSource = db.TblFaturaBilgi.ToList();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblFaturaBilgi t = new TblFaturaBilgi();
            t.SIRANO = TxtSeri.Text;
            t.SIRANO = TxtSıraNo.Text;
            t.TARIH = Convert.ToDateTime(TxtTarih.Text);
            t.SAAT = TxtSaat.Text;
            t.VERGIDAIRE = txtvergidairesi.Text;
            t.CARI = int.Parse(lookUpEdit1.EditValue.ToString());
            t.PERSONEL = short.Parse(lookUpEdit2.EditValue.ToString());
            db.TblFaturaBilgi.Add(t);
            db.SaveChanges();
            MessageBox.Show("Fatura Sisteme Kayıt Edilmiştir Kalem Girişi Yapılabilirsiniz");
        }
    }
}
