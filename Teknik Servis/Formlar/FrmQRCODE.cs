using MessagingToolkit.QRCode.Codec;
using System;
using System.Windows.Forms;

namespace Teknik_Servis.Formlar
{
    public partial class FrmQRCODE : Form
    {
        public FrmQRCODE()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            QRCodeEncoder enc = new QRCodeEncoder();
            pictureEdit1.Image = enc.Encode(textEdit1.Text);
        }

        private void pictureEdit2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
