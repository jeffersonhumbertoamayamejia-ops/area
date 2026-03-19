using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculo_areas
{
    public partial class Frmrombo : Form
    {
        public Frmrombo()
        {
            InitializeComponent();
        }

        private void btresultado_Click(object sender, EventArgs e)
        {
            double Dmayor = Convert.ToDouble(txtmayor.Text);
            double Dmenor = Convert.ToDouble(txtmenor.Text);
            double area = (Dmayor * Dmenor) / 2;
            txtarea.Text = Convert.ToString(area);
        }

        private void btborrar_Click(object sender, EventArgs e)
        {
            txtmayor.Text = "";
            txtmenor.Text = "";
            txtarea.Text = "";
            txtmayor.Focus();
        }

        private void btsalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "¿Esta seguro que desea salir?", "Confirmacion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Salir == DialogResult.Yes) 
            this.Close();
        }

        private void btresultado_MouseEnter(object sender, EventArgs e)
        {
            btresultado.BackColor = Color.Red;
        }

        private void btresultado_MouseLeave(object sender, EventArgs e)
        {
            btresultado.BackColor = Color.White;
        }

        private void btborrar_MouseEnter(object sender, EventArgs e)
        {
            btborrar.BackColor = Color.Orange;
        }

        private void btborrar_MouseLeave(object sender, EventArgs e)
        {
            btborrar.BackColor = Color.White;
        }

        private void btsalir_MouseEnter(object sender, EventArgs e)
        {
            btsalir.BackColor = Color.Yellow;
        }

        private void btsalir_MouseLeave(object sender, EventArgs e)
        {
            btsalir.BackColor = Color.White;
        }

        private void Frmrombo_Load(object sender, EventArgs e)
        {

        }
    }
}
