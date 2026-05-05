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
    public partial class FrmCalculadora : Form
    {
        double valor1 = 0;
        string operacion = "";

        public FrmCalculadora()
        {
            InitializeComponent();
        }

        private void FrmCalculadora_Load(object sender, EventArgs e)
        {
            
        }

        private void AgregarNumero(string num)
        {
            txtPantalla.Text += num;
        }
       
        private void Btn0_Click(object sender, EventArgs e)
        {
            AgregarNumero("0");
        }

        private void Btn1_Click(object sender, EventArgs e)
        {
            AgregarNumero("1");
        }

        private void Btn2_Click(object sender, EventArgs e)
        {
            AgregarNumero("2");     
        }

        private void Btn3_Click(object sender, EventArgs e)
        {
            AgregarNumero("3");
        }

        private void Btn4_Click(object sender, EventArgs e)
        {
            AgregarNumero("4");
        }

        private void Btn5_Click(object sender, EventArgs e)
        {
            AgregarNumero("5");
        }

        private void Bnt6_Click(object sender, EventArgs e)
        {
            AgregarNumero("6");
        }

        private void Btn7_Click(object sender, EventArgs e)
        {
            AgregarNumero("7");
        }

        private void Btn8_Click(object sender, EventArgs e)
        {
            AgregarNumero("8");
        }

        private void Btn9_Click(object sender, EventArgs e)
        {
            AgregarNumero("9");
        }

        private void BtnSuma_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out valor1))
            {
                operacion = "+";
                txtPantalla.Clear();
            }
        }

        private void BtnResta_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out valor1))
            {
                operacion = "-";
                txtPantalla.Clear();
            }
        }

        private void BtnMultiplicar_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out valor1))
            {
                operacion = "*";
                txtPantalla.Clear();
            }
        }

        private void BtnDividir_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPantalla.Text, out valor1))
            {
                operacion = "/";
                txtPantalla.Clear();
            }
        }

        private void BtnIgual_Click(object sender, EventArgs e)
        {

            double valor2;

            if (!double.TryParse(txtPantalla.Text, out valor2))
            {
                MessageBox.Show("Número inválido");
                return;
            }

            double resultado = 0;

            switch (operacion)
            {
                case "+": resultado = valor1 + valor2; break;
                case "-": resultado = valor1 - valor2; break;
                case "*": resultado = valor1 * valor2; break;
                case "/":
                    if (valor2 == 0)
                    {
                        MessageBox.Show("No se puede dividir entre 0");
                        return;
                    }
                    resultado = valor1 / valor2;
                    break;
            }

            txtPantalla.Text = resultado.ToString();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtPantalla.Clear();
            valor1 = 0;
            operacion = "";
        }
    }
}
