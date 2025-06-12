using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmArızaListesi : Form
    {
        public FrmArızaListesi()
        {
            InitializeComponent();
        }
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        private void FrmArızaListesi_Load(object sender, EventArgs e)
        {
            var degerler = from x in db.TblUrunkabul
                           select new
                           {
                               x.ISLEMID,

                               CARİ = x.TblCari.AD + " " + x.TblCari.SOYAD,
                               PERSONEL = x.TblPersonel.AD + " " + x.TblPersonel.SOYAD,

                               x.GELISTARIH,
                               x.CIKISTARIH,
                               x.URUNSERİNO,
                               x.URUNDURUMDETAY

                           };
            gridControl1.DataSource = degerler.ToList();
            labelControl5.Text = db.TblUrunkabul.Count(X => X.URUNDURUM == true).ToString();
            labelControl3.Text = db.TblUrunkabul.Count(X => X.URUNDURUM == false).ToString();
            labelControl11.Text = db.TblUrun.Count().ToString();
            labelControl7.Text = db.TblUrunkabul.Count(x => x.URUNDURUMDETAY == "Parça Bekliyor").ToString();
            labelControl13.Text = db.TblUrunkabul.Count(x => x.URUNDURUMDETAY == "Mesaj Bekliyor").ToString();
            labelControl15.Text = db.TblUrunkabul.Count(x => x.URUNDURUMDETAY == " İptal Bekliyor").ToString();

            SqlConnection baglanti = new SqlConnection(@"Data Source=.;Initial Catalog=TeknikServisveÜrünTakip;Integrated Security=True");
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT URUNDURUMDETAY,COUNT (*) FROM TblUrunkabul GROUP BY URUNDURUMDETAY", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                chartControl1.Series["Series 1"].Points.AddPoint(Convert.ToString(dr[0]), int.Parse(dr[1].ToString()));
            }
            baglanti.Close();
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            FrmArizaDetay fr = new FrmArizaDetay();
            fr.id = gridView1.GetFocusedRowCellValue("ISLEMID").ToString();
            fr.serino = gridView1.GetFocusedRowCellValue("URUNSERİNO").ToString();
            fr.Show();
        }
    }
}
