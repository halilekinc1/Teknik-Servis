using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmUrunListesi : Form
    {
        public FrmUrunListesi()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        void metot1()
        {
            var degerler = from u in db.TblUrun
                           select new
                           {
                               u.ID,
                               u.AD,
                               u.Marka,
                               TblKategori = u.TblKategori.AD,
                               u.Stok,
                               u.Alısfiyat,
                               u.Satısfiyat,
                           };
            gridControl1.DataSource = degerler.ToList();
        }
        private void FrmUrunListesi_Load(object sender, EventArgs e)
        {
             //listeleme Tolist Remove add
            // var degerler = db.TblUrun.ToList();
            metot1();

            lookUpEdit1.Properties.DataSource = (from x in db.TblKategori
                                                 select new
                                                 {
                                                     x.ID,
                                                     x.AD

                                                 }).ToList();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {


                TblUrun t = new TblUrun();
                t.AD = txturunAd.Text;
                t.Marka = txtMarka.Text;
                t.Alısfiyat = decimal.Parse(txtalisfiy.Text);
                t.Satısfiyat = decimal.Parse(txtsatisfiy.Text);
                t.Stok = short.Parse(txtstok.Text);
                t.Durum = false;
                t.Kategori = byte.Parse(lookUpEdit1.EditValue.ToString());
                db.TblUrun.Add(t);
                db.SaveChanges();
                MessageBox.Show("Ürün Başarıyla Eklendi ", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {

                MessageBox.Show("Bir Sorun Oluştu Tekrar Deneyiniz ", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void Btnlistele_Click(object sender, EventArgs e)
        {
            metot1();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                txtID.Text = gridView1.GetFocusedRowCellValue("ID").ToString();
                txturunAd.Text = gridView1.GetFocusedRowCellValue("AD").ToString();
                txtMarka.Text = gridView1.GetFocusedRowCellValue("Marka").ToString();
                txtalisfiy.Text = gridView1.GetFocusedRowCellValue("Alısfiyat").ToString();
                txtsatisfiy.Text = gridView1.GetFocusedRowCellValue("Satısfiyat").ToString();
                txtstok.Text = gridView1.GetFocusedRowCellValue("Stok").ToString();
                lookUpEdit1.Text = gridView1.GetFocusedRowCellValue("AD").ToString();
            }
            catch (Exception)
            {

                MessageBox.Show("Hata");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deger = db.TblUrun.Find(id);
            db.TblUrun.Remove(deger);
            db.SaveChanges();
            MessageBox.Show("Ürün Başarıyla Silindi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void Btnguncelle_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deger = db.TblUrun.Find(id);
            deger.AD = txturunAd.Text;
            deger.Stok = short.Parse(txtstok.Text);
            deger.Marka = txtMarka.Text;
            deger.Alısfiyat = decimal.Parse(txtalisfiy.Text);
            deger.Satısfiyat = decimal.Parse(txtsatisfiy.Text);
            deger.Kategori = byte.Parse(lookUpEdit1.EditValue.ToString());
            db.SaveChanges();
            MessageBox.Show("Ürün Başarıyla Güncellendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            txtalisfiy.Text = "";
            txtID.Text = "";
            txtMarka.Text = "";
            txtsatisfiy.Text = "";
            txtstok.Text = "";
            txturunAd.Text = "";

        }
    }
}
