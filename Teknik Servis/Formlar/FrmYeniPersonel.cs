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
    public partial class FrmYeniPersonel : Form
    {
        public FrmYeniPersonel()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmYeniPersonel_Load(object sender, EventArgs e)
        {
            lookUpEdit1.Properties.DataSource = (from x in db.TblDepartman
                                                 select new
                                                 {
                                                     x.ID,
                                                     x.AD
                                                 }).ToList();
        }

        private void Btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TblPersonel t = new TblPersonel();
            t.AD = txturunad.Text;
            t.SOYAD = txtsoyad.Text;
            t.DEPARTMAN = byte.Parse(lookUpEdit1.EditValue.ToString());
            t.MAIL = txtmail.Text;
            t.TELEFON = txttelefon.Text;
            db.TblPersonel.Add(t);
            db.SaveChanges();
            MessageBox.Show("Ürün Personel Eklendi");
        }

        private void txturunad_Click(object sender, EventArgs e)
        {
            txturunad.Text = "";
        }

        private void txtsoyad_Click(object sender, EventArgs e)
        {
            txtsoyad.Text = "";
        }

        private void txtmail_Click(object sender, EventArgs e)
        {
            txtmail.Text = "";
        }

        private void txttelefon_Click(object sender, EventArgs e)
        {
            txttelefon.Text = "";
        }
    }
}
