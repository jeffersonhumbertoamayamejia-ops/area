namespace Calculo_areas
{
    public partial class FrmTriangulo : Form
    {
        public FrmTriangulo()
        {
            InitializeComponent();
        }

        private void FrmTriangulo_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsalir_Click(object sender, EventArgs e)
        {

            double vbase = Convert.ToDouble(txt.Text);
            double altura = Convert.ToDouble(textBox3.Text);
            double area = (vbase * altura) / 2;
            textBox2.Text = Convert.ToString(area);




        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txt.Text = "";
            textBox3.Text = "";
            textBox2.Text = "";
            txt.Focus();

        }

        private void bnts_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
              "Seguro que deseas cerrar", "Confirmacion",
              MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (salir == DialogResult.Yes)
            {
                this.Close();
            }

        }

        private void btnsalir_Enter(object sender, EventArgs e)
        {

        }

        private void btnsalir_MouseEnter(object sender, EventArgs e)
        {
            btnsalir.BackColor = Color.Red;
        }

        private void btnsalir_MouseLeave(object sender, EventArgs e)
        {
            btnsalir.BackColor = Color.White;
        }
    }
}
