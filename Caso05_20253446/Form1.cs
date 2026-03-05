using System;
using System.Collections;
using System.Windows.Forms;

namespace Caso05_20253446
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            frmCredito f = new frmCredito();
            f.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmContado f = new frmContado();
            f.Show();
        }
    }
}
