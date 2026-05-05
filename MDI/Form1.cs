using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Menucalculadora_Click(object sender, EventArgs e)
        {
            FrmCalculadora f = new FrmCalculadora();
            f.MdiParent = this;
            f.Show();
        }

        private void MenuConvertidor_Click(object sender, EventArgs e)
        {
            FrmConvertidor f = new FrmConvertidor();
            f.MdiParent = this;
            f.Show();
        }

        private void MenuSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
