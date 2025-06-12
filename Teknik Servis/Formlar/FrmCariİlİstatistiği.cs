using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
namespace Teknik_Servis.Formlar
{
    public partial class FrmCariİlİstatistiği : Form
    {
        public FrmCariİlİstatistiği()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        SqlConnection baglantı = new SqlConnection(@"Data Source=.;Initial Catalog=TeknikServisveÜrünTakip;Integrated Security=True");
        private void FrmCariİlİstatistiği_Load(object sender, EventArgs e)
        {
            //chartControl1.Series["Series 1"].Points.AddPoint("Ankara", 22);
            //chartControl1.Series["Series 1"].Points.AddPoint("Kayseri", 15);
            //chartControl1.Series["Series 1"].Points.AddPoint("İzmir", 20);
            //chartControl1.Series["Series 1"].Points.AddPoint("İstanbul", 10);


            gridControl1.DataSource = db.TblCari.OrderBy(x => x.IL).
                  GroupBy(y => y.IL).
                  Select(z => new { il = z.Key, TOPLAM = z.Count() }).ToList();
            baglantı.Open();
            SqlCommand komut = new SqlCommand("select IL,COUNT(*)FROM TblCari group by IL", baglantı);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                chartControl1.Series["Series 1"].Points.AddPoint(Convert.ToString(dr[0]), int.Parse(dr[1].ToString()));
            }
            baglantı.Close();
        }
    }
}
