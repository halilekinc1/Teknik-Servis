using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class YeniUrun : Form
    {
        public YeniUrun()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void Btnİptal_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {

            TblUrun t = new TblUrun();
            t.AD = txturunad.Text;
            t.Alısfiyat = decimal.Parse(txtalısfiyat.Text);
            t.Satısfiyat = decimal.Parse(txtsatısfiyat.Text);
            t.Stok = short.Parse(txtstok.Text);
            t.Kategori = byte.Parse(lookUpEdit1.EditValue.ToString());
            t.Marka = txtMarka.Text;
            db.TblUrun.Add(t);
            db.SaveChanges();
            MessageBox.Show("Ürün Başarıyla Eklendi");
        }

        private void txturunad_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void txturunad_Click(object sender, EventArgs e)
        {
            txturunad.Text = "";
            txturunad.Focus();
        }

        private void txtMarka_Click(object sender, EventArgs e)
        {
            txtMarka.Text = "";
        }

        private void txtKategori_Click(object sender, EventArgs e)
        {
            //txtKategori.Text = "";
        }

        private void txtalısfiyat_Click(object sender, EventArgs e)
        {
            txtalısfiyat.Text = "";
        }

        private void txtsatısfiyat_Click(object sender, EventArgs e)
        {
            txtsatısfiyat.Text = "";
        }

        private void txtstok_Click(object sender, EventArgs e)
        {
            txtstok.Text = "";
        }

        private void YeniUrun_Load(object sender, EventArgs e)
        {
            lookUpEdit1.Properties.DataSource = (from x in db.TblKategori
                                                 select new
                                                 {
                                                     x.ID,
                                                     x.AD
                                                 }).ToList();
        }

        private void textEdit7_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
