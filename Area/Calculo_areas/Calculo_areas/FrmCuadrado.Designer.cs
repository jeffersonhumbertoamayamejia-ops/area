namespace Calculo_areas
{
    partial class FrmCuadrado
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
            button1 = new Button();
            txtlado = new TextBox();
            label2 = new Label();
            txtarea = new TextBox();
            btBorrar = new Button();
            btSalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(60, 111);
            label1.Name = "label1";
            label1.Size = new Size(262, 28);
            label1.TabIndex = 0;
            label1.Text = "Ingrese la medida del lado";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(84, 338);
            button1.Name = "button1";
            button1.Size = new Size(166, 48);
            button1.TabIndex = 1;
            button1.Text = "Ver Resultado";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            button1.MouseEnter += button1_MouseEnter;
            button1.MouseLeave += button1_MouseLeave;
            // 
            // txtlado
            // 
            txtlado.BorderStyle = BorderStyle.FixedSingle;
            txtlado.Location = new Point(318, 111);
            txtlado.Name = "txtlado";
            txtlado.Size = new Size(157, 27);
            txtlado.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(60, 170);
            label2.Name = "label2";
            label2.Size = new Size(236, 28);
            label2.TabIndex = 3;
            label2.Text = "El area del cuadrado es:";
            // 
            // txtarea
            // 
            txtarea.BorderStyle = BorderStyle.FixedSingle;
            txtarea.Enabled = false;
            txtarea.Location = new Point(318, 175);
            txtarea.Name = "txtarea";
            txtarea.Size = new Size(157, 27);
            txtarea.TabIndex = 4;
            // 
            // btBorrar
            // 
            btBorrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btBorrar.Location = new Point(309, 338);
            btBorrar.Name = "btBorrar";
            btBorrar.Size = new Size(166, 48);
            btBorrar.TabIndex = 5;
            btBorrar.Text = "Borrar";
            btBorrar.UseVisualStyleBackColor = true;
            btBorrar.Click += btBorrar_Click;
            btBorrar.MouseEnter += btBorrar_MouseEnter;
            btBorrar.MouseLeave += btBorrar_MouseLeave;
            // 
            // btSalir
            // 
            btSalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btSalir.Location = new Point(509, 338);
            btSalir.Name = "btSalir";
            btSalir.Size = new Size(166, 48);
            btSalir.TabIndex = 6;
            btSalir.Text = "Salir";
            btSalir.UseVisualStyleBackColor = true;
            btSalir.Click += btSalir_Click;
            btSalir.MouseEnter += btSalir_MouseEnter;
            btSalir.MouseLeave += btSalir_MouseLeave;
            // 
            // FrmCuadrado
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(btSalir);
            Controls.Add(btBorrar);
            Controls.Add(txtarea);
            Controls.Add(label2);
            Controls.Add(txtlado);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "FrmCuadrado";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCuadrado";
            Load += FrmCuadrado_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private TextBox txtlado;
        private Label label2;
        private TextBox txtarea;
        private Button btBorrar;
        private Button btSalir;
    }
}