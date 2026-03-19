using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculo_areas
{
    public partial class FrmPoligono : Form
    {
        public FrmPoligono()
        {
            InitializeComponent();
        }

        private void btResultado_Click(object sender, EventArgs e)
        {
            Double Lado = Convert.ToDouble(txtlado.Text);
            Double Valor = Convert.ToDouble(txtvalor.Text);
            Double apotema = Convert.ToDouble(txtapotema.Text);
            Double area = (Lado * Valor * apotema) / 2;
            txtarea.Text = Convert.ToString(area);
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            txtlado.Text = "";
            txtvalor.Text = "";
            txtapotema.Text = "";
            txtarea.Text = "";
            txtlado.Focus();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "Esta seguro que quiere salir", "Confirmacion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Salir == DialogResult.Yes)
                this.Close();
        }

        private void btResultado_MouseEnter(object sender, EventArgs e)
        {
            btResultado.BackColor = Color.AliceBlue;
        }

        private void btResultado_MouseLeave(object sender, EventArgs e)
        {
            btResultado.BackColor = Color.White;
        }

        private void btBorrar_MouseEnter(object sender, EventArgs e)
        {
            btBorrar.BackColor = Color.MediumAquamarine;
        }

        private void btBorrar_MouseLeave(object sender, EventArgs e)
        {
            btBorrar.BackColor = Color.White;
        }

        private void btSalir_MouseEnter(object sender, EventArgs e)
        {
            btSalir.BackColor = Color.DarkOrange;
        }

        private void btSalir_MouseLeave(object sender, EventArgs e)
        {
            btSalir.BackColor = Color.White;
        }
    }
}
