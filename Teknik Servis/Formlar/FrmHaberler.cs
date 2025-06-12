using System;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmHaberler : Form
    {
        public FrmHaberler()
        {
            InitializeComponent();
        }

        private void FrmHaberler_Load(object sender, EventArgs e)
        {
            webBrowser1.Navigate("https://www.haberler.com/");
        }
    }
}
