using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmKategori : Form
    {
        public FrmKategori()
        {
            InitializeComponent();
        }

        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmKategori_Load(object sender, EventArgs e)
        {
            var deger = from k in db.TblKategori
                        select new
                        {
                            k.ID,
                            k.AD,
                        };
            gridControl1.DataSource = deger.ToList();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {

            if (txtAd.Text != "" && txtAd.Text.Length <= 30)
            {


                TblKategori t = new TblKategori();
                t.AD = txtAd.Text;
                db.TblKategori.Add(t);
                db.SaveChanges();
                MessageBox.Show("Kategori Başarıyla Kaydedildi ");
            }
            else
                MessageBox.Show("Kategori Adı Boş Geçilemez ve Kategori Adı 30 Karakterden Uzun Olamaz");
        }

        private void Btnlistele_Click(object sender, EventArgs e)
        {
            var deger = from k in db.TblKategori
                        select new
                        {
                            k.ID,
                            k.AD,
                        };
            gridControl1.DataSource = deger.ToList();
        }

        private void txtAd_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            txtID.Text = gridView1.GetFocusedRowCellValue("ID").ToString();
            txtAd.Text = gridView1.GetFocusedRowCellValue("AD").ToString();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deger = db.TblKategori.Find(id);
            db.TblKategori.Remove(deger);
            db.SaveChanges();
            MessageBox.Show("Kategori Başarıyla Silindi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void Btnguncelle_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deger = db.TblKategori.Find(id);
            deger.AD = txtAd.Text;
            db.SaveChanges();
            MessageBox.Show("Kategori Başarıyla Güncellendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            txtAd.Text = "";
            txtID.Text = "";
        }
    }
}
