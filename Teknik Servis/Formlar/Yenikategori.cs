using System;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class Yenikategori : Form
    {
        public Yenikategori()
        {
            InitializeComponent();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (txtad.Text != "" && txtad.Text.Length <= 30)
            {
                TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
                TblKategori t = new TblKategori();
                t.AD = txtad.Text;
                db.TblKategori.Add(t);
                db.SaveChanges();
                MessageBox.Show("Kategori Başarıyla Eklendi");
            }
            else
                MessageBox.Show("Lütfen Karakter Sayısını 0-30 Arasında Giriniz", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void pictureEdit2_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void pictureEdit2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
