using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pry_Practica_Calculadora
{
    public partial class frmPrincipal : Form
    {
        ClsCalculadora calculadora = new ClsCalculadora();
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            calculadora.numero1 = Convert.ToDouble(txtNumero1.Text);
            calculadora.numero2 = Convert.ToDouble(txtNumero2.Text);

            double resultado = calculadora.sumar();

            txtResultado.Text = resultado.ToString();
        }
    }
}
