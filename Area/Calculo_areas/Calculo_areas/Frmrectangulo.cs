using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Calculo_areas
{
    public partial class Frmrectangulo : Form
    {
        public Frmrectangulo()
        {
            InitializeComponent();
        }

        private void btcalcular_Click(object sender, EventArgs e)
        {

            double vbase = Convert.ToDouble(txtbase.Text);
            double altura = Convert.ToDouble(txtaltura.Text);
            double area = (vbase * altura);
            txtarea.Text = Convert.ToString(area);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btborrar_Click(object sender, EventArgs e)
        {
            txtbase.Text = "";
            txtaltura.Text = "";
            txtarea.Text = "";
            txtbase.Focus();

        }

        private void btsalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
             "Seguro que deseas cerrar", "Confirmacion",
             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (salir == DialogResult.Yes)

                this.Close();
        }

        private void btsalir_MouseEnter(object sender, EventArgs e)
        {
            btsalir.BackColor = Color.Blue;
        }

        private void btsalir_MouseLeave(object sender, EventArgs e)
        {
            btsalir.BackColor = Color.White;
        }

        private void btborrar_MouseEnter(object sender, EventArgs e)
        {
            btborrar.BackColor = Color.Gray;
        }

        private void btborrar_MouseLeave(object sender, EventArgs e)
        {
            btborrar.BackColor = Color.White;
        }

        private void btcalcular_MouseEnter(object sender, EventArgs e)
        {
            btcalcular.BackColor = Color.Green;
        }

        private void btcalcular_MouseLeave(object sender, EventArgs e)
        {
            btcalcular.BackColor = Color.White;
        }

        private void Frmrectangulo_Load(object sender, EventArgs e)
        {

        }
    }
}
