using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraBasica_WFApp
{
    public partial class Form1 : Form
    {
        double primerNumero;
        string operacion;
        bool operacionPresionada = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "3";
        }

        private void btnUno_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "1";
        }

        private void btnDos_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "2";
        }

        private void btnSiete_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "7";
        }

        private void btnOcho_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "8";
        }

        private void btnNueve_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "9";
        }

        private void btnCero_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "0";
        }

        private void btnCuatro_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "4";
        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "5";
        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "6";
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(txtResultado.Text);
            operacion = "+";
            operacionPresionada = true;
            txtResultado.Text = "";
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(txtResultado.Text);
            operacion = "-";
            operacionPresionada = true;
            txtResultado.Text = "";
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(txtResultado.Text);
            operacion = "*";
            operacionPresionada = true;
            txtResultado.Text = "";
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(txtResultado.Text);
            operacion = "/";
            operacionPresionada = true;
            txtResultado.Text = "";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            double segundoNumero = Convert.ToDouble(txtResultado.Text);
            double resultado = 0;

            if (operacion == "+")
            {
                resultado = primerNumero + segundoNumero;
            }
            // Se agrega aquí las demás operaciones (resta, multiplicación, división)
            if (operacion == "-")
            {
                resultado = primerNumero - segundoNumero;
            }

            if (operacion == "*")
            {
                resultado = primerNumero * segundoNumero;
            }

            if (operacion == "/")
            {
                resultado = primerNumero / segundoNumero;
            }

            txtResultado.Text = resultado.ToString();
            operacionPresionada = false;
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            txtResultado.Text += ".";
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            operacionPresionada = false;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
