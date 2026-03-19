using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Calculo_areas
{
    public partial class FrmCuadrado : Form
    {
        public FrmCuadrado()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Double Lado = Convert.ToDouble(txtlado.Text);
            Double area = (Lado * Lado);
            txtarea.Text = Convert.ToString(area);
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            txtlado.Text = "";
            txtarea.Text = "";
            txtlado.Focus();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "¿Esta seguro que desea salir?", "Confirmacion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Salir == DialogResult.Yes) 
            this.Close();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Purple;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;
        }

        private void btBorrar_MouseEnter(object sender, EventArgs e)
        {
            btBorrar.BackColor = Color.BlueViolet;
        }

        private void btBorrar_MouseLeave(object sender, EventArgs e)
        {
            btBorrar.BackColor = Color.White;
        }

        private void btSalir_MouseEnter(object sender, EventArgs e)
        {
            btSalir.BackColor = Color.BlanchedAlmond;
        }

        private void btSalir_MouseLeave(object sender, EventArgs e)
        {
            btSalir.BackColor = Color.White;
        }

        private void FrmCuadrado_Load(object sender, EventArgs e)
        {

        }
    }
}
