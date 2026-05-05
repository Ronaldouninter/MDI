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
    public partial class FrmConvertidor : Form
    {
        public FrmConvertidor()
        {
            InitializeComponent();

            ComboBOpciones.Items.Add("Metros a centímetros");
            ComboBOpciones.Items.Add("Centímetros a metros");
            ComboBOpciones.Items.Add("Kilos a gramos");
            ComboBOpciones.Items.Add("Gramos a kilos");
        }

        private void BtnConvertir_Click(object sender, EventArgs e)
        {
            double valor;

            if (!double.TryParse(TextValor.Text, out valor))
            {
                MessageBox.Show("Ingresa un número válido");
                return;
            }

            if (ComboBOpciones.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una opción");
                return;
            }

            double resultado = 0;

            switch (ComboBOpciones.SelectedIndex)
            {
                case 0: resultado = valor * 100; break;
                case 1: resultado = valor / 100; break;
                case 2: resultado = valor * 1000; break;
                case 3: resultado = valor / 1000; break;
            }

            LblResultado.Text = "Resultado: " + resultado;
        }
    }
}
