using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmDepartman : Form
    {
        public FrmDepartman()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmDepartman_Load(object sender, EventArgs e)
        {


            var degerler = from u in db.TblDepartman
                           select new
                           {
                               u.ID,
                               u.AD

                           };

            gridControl1.DataSource = db.TblDepartman.ToList();
            labelControl11.Text = db.TblDepartman.Count().ToString();
            labelControl13.Text = db.TblDepartman.Count().ToString();

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblDepartman t = new TblDepartman();
            if (TxtAd.Text.Length <= 50 && TxtAd.Text != "" && richTextBox1.Text.Length > 1)
            {
                t.AD = TxtAd.Text;
                t.ACIKLAMA = richTextBox1.Text;
                db.TblDepartman.Add(t);
                db.SaveChanges();
                MessageBox.Show("Departman Başarıyla Oluşturuldu", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Bir Hata Oluştu Tekrar Deneyiniz", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Btnlistele_Click(object sender, EventArgs e)
        {
            var degerler = from u in db.TblDepartman
                           select new
                           {
                               u.ID,
                               u.AD
                           };
            gridControl1.DataSource = degerler.ToList();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            txtID.Text = gridView1.GetFocusedRowCellValue("ID").ToString();
            TxtAd.Text = gridView1.GetFocusedRowCellValue("AD").ToString();
            //richTextBox1.Text = gridView1.GetFocusedRowCellValue("ACIKLAMA").ToString();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deger = db.TblDepartman.Find(id);
            db.TblDepartman.Remove(deger);
            db.SaveChanges();
            MessageBox.Show("Ürün Başarıyla Silindi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void Btnguncelle_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deger = db.TblDepartman.Find(id);
            deger.AD = TxtAd.Text;
            db.SaveChanges();
            MessageBox.Show("Ürün Başarıyla Güncellendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
