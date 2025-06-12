using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmNotlarım : Form
    {
        public FrmNotlarım()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();

        private void FrmNotlarım_Load(object sender, EventArgs e)
        {
            gridControl1.DataSource = db.TblNotlarım.Where(x => x.DURUM == false).ToList();
            gridControl2.DataSource = db.TblNotlarım.Where(y => y.DURUM == true).ToList();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblNotlarım t = new TblNotlarım();
            t.BASLIK = TxtBaslık.Text;
            t.ICERIK = Txtİcerik.Text;
            t.DURUM = false;
            //t.TARIH = DateTime.Parse(TxtTarih.Text);
            db.TblNotlarım.Add(t);
            db.SaveChanges();
            MessageBox.Show("Not Ajandaya Kayıt Edildi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Btnguncelle_Click(object sender, EventArgs e)
        {
            if (checkEdit1.Checked == true)
            {

                int id = int.Parse(txtID.Text);
                var deger = db.TblNotlarım.Find(id);
                deger.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Ürün Başarıyla Güncellendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            txtID.Text = gridView1.GetFocusedRowCellValue("ID").ToString();

        }

        private void Btnlistele_Click(object sender, EventArgs e)
        {
            var deger = from k in db.TblNotlarım
                        select new
                        {
                            k.ID,
                            k.BASLIK,
                            k.ICERIK,
                            k.DURUM,
                            k.TARIH
                        };
            gridControl1.DataSource = deger.ToList();
        }
    }
}
