namespace Calculo_areas
{
    partial class FrmPoligono
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtlado = new TextBox();
            btResultado = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtvalor = new TextBox();
            txtapotema = new TextBox();
            txtarea = new TextBox();
            btBorrar = new Button();
            btSalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(106, 114);
            label1.Name = "label1";
            label1.Size = new Size(242, 25);
            label1.TabIndex = 0;
            label1.Text = "Ingrese el numero de lados";
            // 
            // txtlado
            // 
            txtlado.Location = new Point(354, 115);
            txtlado.Name = "txtlado";
            txtlado.Size = new Size(218, 27);
            txtlado.TabIndex = 1;
            // 
            // btResultado
            // 
            btResultado.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btResultado.Location = new Point(95, 366);
            btResultado.Name = "btResultado";
            btResultado.Size = new Size(156, 72);
            btResultado.TabIndex = 2;
            btResultado.Text = "Ver Resultado";
            btResultado.UseVisualStyleBackColor = true;
            btResultado.Click += btResultado_Click;
            btResultado.MouseEnter += btResultado_MouseEnter;
            btResultado.MouseLeave += btResultado_MouseLeave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(106, 220);
            label2.Name = "label2";
            label2.Size = new Size(175, 25);
            label2.TabIndex = 3;
            label2.Text = "Ingrese el apotema";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(106, 167);
            label3.Name = "label3";
            label3.Size = new Size(216, 25);
            label3.TabIndex = 4;
            label3.Text = "Ingrese el valor del lado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(106, 272);
            label4.Name = "label4";
            label4.Size = new Size(208, 25);
            label4.TabIndex = 5;
            label4.Text = "El area del Poligono es:";
            // 
            // txtvalor
            // 
            txtvalor.Location = new Point(354, 167);
            txtvalor.Name = "txtvalor";
            txtvalor.Size = new Size(218, 27);
            txtvalor.TabIndex = 6;
            // 
            // txtapotema
            // 
            txtapotema.Location = new Point(354, 221);
            txtapotema.Name = "txtapotema";
            txtapotema.Size = new Size(218, 27);
            txtapotema.TabIndex = 7;
            // 
            // txtarea
            // 
            txtarea.Enabled = false;
            txtarea.Location = new Point(354, 273);
            txtarea.Name = "txtarea";
            txtarea.Size = new Size(218, 27);
            txtarea.TabIndex = 8;
            // 
            // btBorrar
            // 
            btBorrar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btBorrar.Location = new Point(301, 366);
            btBorrar.Name = "btBorrar";
            btBorrar.Size = new Size(156, 72);
            btBorrar.TabIndex = 9;
            btBorrar.Text = "Borrar";
            btBorrar.UseVisualStyleBackColor = true;
            btBorrar.Click += btBorrar_Click;
            btBorrar.MouseEnter += btBorrar_MouseEnter;
            btBorrar.MouseLeave += btBorrar_MouseLeave;
            // 
            // btSalir
            // 
            btSalir.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btSalir.Location = new Point(507, 366);
            btSalir.Name = "btSalir";
            btSalir.Size = new Size(156, 72);
            btSalir.TabIndex = 10;
            btSalir.Text = "Salir";
            btSalir.UseVisualStyleBackColor = true;
            btSalir.Click += btSalir_Click;
            btSalir.MouseEnter += btSalir_MouseEnter;
            btSalir.MouseLeave += btSalir_MouseLeave;
            // 
            // FrmPoligono
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(btSalir);
            Controls.Add(btBorrar);
            Controls.Add(txtarea);
            Controls.Add(txtapotema);
            Controls.Add(txtvalor);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btResultado);
            Controls.Add(txtlado);
            Controls.Add(label1);
            Name = "FrmPoligono";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPoligono";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtlado;
        private Button btResultado;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtvalor;
        private TextBox txtapotema;
        private TextBox txtarea;
        private Button btBorrar;
        private Button btSalir;
    }
}