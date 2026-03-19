using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculo_areas
{
    public partial class FrmCirculo : Form
    {
        public FrmCirculo()
        {
            InitializeComponent();
        }

        private void btresultado_Click(object sender, EventArgs e)
        {
            Double radio = Convert.ToDouble(txtradio.Text);
            Double area = (3.1416 * radio * radio);
            txtarea.Text = Convert.ToString(area);
        }

        private void btborrar_Click(object sender, EventArgs e)
        {
            txtradio.Text = "";
            txtarea.Text = "";
            txtradio.Focus();
        }

        private void btsalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "Esta seguro que desea cerrar", "Confirmacion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Salir == DialogResult.Yes) 
            this.Close();
        }

        private void btresultado_MouseEnter(object sender, EventArgs e)
        {
            btresultado.BackColor = Color.GreenYellow;
        }

        private void btresultado_MouseLeave(object sender, EventArgs e)
        {
            btresultado.BackColor = Color.White;
        }

        private void btborrar_MouseEnter(object sender, EventArgs e)
        {
            btborrar.BackColor = Color.OrangeRed;
        }

        private void btborrar_MouseLeave(object sender, EventArgs e)
        {
            btborrar.BackColor = Color.White;
        }

        private void btsalir_MouseEnter(object sender, EventArgs e)
        {
            btsalir.BackColor = Color.LightGoldenrodYellow;
        }

        private void btsalir_MouseLeave(object sender, EventArgs e)
        {
            btsalir.BackColor = Color.White;
        }

        private void FrmCirculo_Load(object sender, EventArgs e)
        {

        }
    }
}
