using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConversionTemperaturas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(tbCelsius.Text))
            if (tbCelsius.Text != "" || tbFahrenheit.Text != " " || tbKelvin.Text != " ")
                //
                if (!string.IsNullOrEmpty(tbCelsius.Text))
                {
                    float Ce = float.Parse(tbCelsius.Text);
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFahrenheit.Text = Fa2.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbFahrenheit.Text))
                {
                    float Fa = float.Parse(tbFahrenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    tbCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbKelvin.Text))
                {
                    float Ke = float.Parse(tbKelvin.Text);
                    float Ce = Ke - 273;
                    tbCelsius.Text = Ke.ToString();
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFahrenheit.Text = Fa2.ToString();
                }
                else
                {
                    MessageBox.Show("Ingrese valores para el calculo de temperatura");
                }
        } 
        
        private void tbFahrenheit_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbKelvin_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbFah_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se borraran los valores de los TextBox");
            //
            //
            //
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }
    }
}
