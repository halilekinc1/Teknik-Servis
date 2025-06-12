using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmYeniCari : Form
    {
        public FrmYeniCari()
        {
            InitializeComponent();
        }
        int secilen;
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {

          
            TblCari t = new TblCari();
            t.AD = TxtAd.Text;
            t.SOYAD = TxtSoyad.Text;
            t.IL = txtİl.Text;
            t.ILCE = txtilce.Text;
            db.TblCari.Add(t);
            db.SaveChanges();
            MessageBox.Show("Yeni Cari Sisteme Başarılı Bir Şekilde Kayıt Edildi ","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (Exception)
            {

                MessageBox.Show("Bİr Hata Oluştu Lütfen Tekrar Deneyiniz");
            }
        }

        private void Btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmYeniCari_Load(object sender, EventArgs e)
        {
            txtİl.Properties.DataSource = (from x in db.iller
                                           select new
                                           {
                                               x.id,
                                               x.sehir
                                           }).ToList();
        }

        private void txtilce_EditValueChanged(object sender, EventArgs e)
        {
          
        }

        private void txtİl_EditValueChanged(object sender, EventArgs e)
        {
            secilen = int.Parse(txtİl.EditValue.ToString());
            txtilce.Properties.DataSource = (from y in db.ilceler
                                             select new
                                             {
                                                 y.id,
                                                 y.ilce,
                                                 y.sehir
                                             }).Where(z => z.sehir == secilen).ToList();
        }

        private void pictureEdit14_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
