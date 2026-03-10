using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PVolume
{
    public partial class Form1 : Form
    {
        double raio, altura, volume;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            raio = 0;
            altura = 0;
            volume = 0;
            txtAltura.Text = "";
            txtRaio.Text = "";
            txtVolume.Text = "";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            volume = Math.PI * Math.Pow(raio, 2) * altura;
            txtVolume.Text = volume.ToString("N2");
        }

        private void txtRaio_Validated(object sender, EventArgs e)
        {
            if (!double.TryParse(txtRaio.Text, out raio) || raio <= 0)
            {

                MessageBox.Show("raio inválido");
                txtRaio.Focus();
            }
        }
private void txtAltura_Validated(object sender, EventArgs e)
        {
            if (!double.TryParse(txtAltura.Text, out altura) || altura <= 0)
            {
                MessageBox.Show("Altura inválida");
                txtAltura.Focus();
            }
       }

        private void txtVolume_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRaio_Validating(object sender, CancelEventArgs e)
        {

        }
    }
}
