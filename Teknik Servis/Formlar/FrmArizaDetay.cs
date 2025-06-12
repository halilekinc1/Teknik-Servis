using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;


namespace Teknik_Servis.Formlar
{
    public partial class FrmArizaDetay : Form
    {
        public FrmArizaDetay()
        {
            InitializeComponent();
        }

        private void textEdit7_EditValueChanged(object sender, EventArgs e)
        {

        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        public string id, serino;
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {

           
            TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
            Tbluruntakıp t = new Tbluruntakıp();
            t.ACIKLAMA = TxtArızaDetay.Text;
            t.SERİNO = TxtSeriNo.Text;
            t.TARIH = DateTime.Parse(TxtTarih.Text);
            db.Tbluruntakıp.Add(t);
            db.SaveChanges();
            MessageBox.Show("Arıza Datayları Güncellendi");
            }
            catch (Exception)
            {

                MessageBox.Show("bir hata oluştu ");
            }
        }

        private void TxtSeriNo_Click(object sender, EventArgs e)
        {
            TxtSeriNo.Text = "";
        }

        private void TxtTarih_Click(object sender, EventArgs e)
        {
            TxtTarih.Text = "";
        }

        private void TxtArızaDetay_Click(object sender, EventArgs e)
        {
            TxtArızaDetay.Text = "";
        }

        private void Btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FrmArizaDetay_Load(object sender, EventArgs e)
        {
            /*
            TxtSeriNo.Text = serino;
            lookUpEdit1.Properties.DataSource = from x in TblUrunkabul
                                                select new
                                                {
                                                    x.URUNSERİNO

                                                };*/
        }
    }
}
