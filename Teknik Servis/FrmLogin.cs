using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teknik_Servis
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db =new  TeknikServisveÜrünTakipEntities();
        private void FrmLogin_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            var sorgu = from x in db.TblAdmin where x.KULLANICIADI==textBox1.Text&x.SIFRE==textBox2.Text select  x;
            if (sorgu.Any())
            {
                From1 frm = new From1();
                frm.Show();
                this.Hide();
            }
            else
                MessageBox.Show("Hatalı Giriş");
        }
    }
}
