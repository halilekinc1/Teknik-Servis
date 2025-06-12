using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
namespace Teknik_Servis.Formlar
{
    public partial class FrmMarkalar : Form
    {
        public FrmMarkalar()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmMarkalar_Load(object sender, EventArgs e)
        {
            var degerler = db.TblUrun.OrderBy(x => x.Marka).GroupBy(y => y.Marka)
                .Select(z => new
                {
                    Marka = z.Key,
                    Toplam = z.Count()

                });
            gridControl1.DataSource = degerler.ToList();
            labelControl2.Text = db.TblUrun.Count().ToString();
            labelControl3.Text = (from x in db.TblUrun
                                  select x.Marka).Distinct().Count().ToString();
            labelControl7.Text = (from x in db.TblUrun
                                  orderby x.Satısfiyat descending
                                  select x.Marka).FirstOrDefault();
            /*chartControl1.Series["Series 1"].Points.AddPoint("Siemens", 4);
            chartControl1.Series["Series 1"].Points.AddPoint("Casper", 2);
            chartControl1.Series["Series 1"].Points.AddPoint("Bosch", 9);
            chartControl1.Series["Series 1"].Points.AddPoint("Lenovo", 4);
            chartControl1.Series["Series 1"].Points.AddPoint("HP", 5);*/

            SqlConnection baglantı = new SqlConnection(@"Data Source=DESKTOP-OP3ARML\SQLEXPRESS;Initial Catalog=TeknikServisveÜrünTakip;Integrated Security=True");
            baglantı.Open();
            SqlCommand komut = new SqlCommand("select  Marka,count (*) from TblUrun group by Marka ", baglantı);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                chartControl1.Series["Series 1"].Points.AddPoint(Convert.ToString(dr[0]), int.Parse(dr[1].ToString()));
            }
            baglantı.Close();




            //2. chart 
            baglantı.Open();
            SqlCommand komut2 = new SqlCommand("select  TblKategori.AD,count(*) from TblUrun INNER JOIN TblKategori on TblKategori.ID=TblUrun.Kategori group by TblKategori.AD ", baglantı);
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                chartControl2.Series["Series 1"].Points.AddPoint(Convert.ToString(dr2[0]), int.Parse(dr2[1].ToString()));
            }
            baglantı.Close();

            labelControl3.Text = db.maksurunmarka().FirstOrDefault();
        }

        private void labelControl7_Click(object sender, EventArgs e)
        {

        }

        private void panelControl3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
