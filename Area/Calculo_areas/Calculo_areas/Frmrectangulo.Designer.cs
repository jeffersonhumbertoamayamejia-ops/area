namespace Calculo_areas
{
    partial class Frmrectangulo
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
            btcalcular = new Button();
            btborrar = new Button();
            btsalir = new Button();
            label1 = new Label();
            label2 = new Label();
            txtbase = new TextBox();
            txtaltura = new TextBox();
            label3 = new Label();
            txtarea = new TextBox();
            SuspendLayout();
            // 
            // btcalcular
            // 
            btcalcular.Font = new Font("Segoe UI Historic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btcalcular.Location = new Point(147, 345);
            btcalcular.Name = "btcalcular";
            btcalcular.Size = new Size(121, 42);
            btcalcular.TabIndex = 0;
            btcalcular.Text = "Calcular";
            btcalcular.UseVisualStyleBackColor = true;
            btcalcular.Click += btcalcular_Click;
            btcalcular.MouseEnter += btcalcular_MouseEnter;
            btcalcular.MouseLeave += btcalcular_MouseLeave;
            // 
            // btborrar
            // 
            btborrar.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btborrar.Location = new Point(307, 345);
            btborrar.Name = "btborrar";
            btborrar.Size = new Size(121, 42);
            btborrar.TabIndex = 1;
            btborrar.Text = "borrar";
            btborrar.UseVisualStyleBackColor = true;
            btborrar.Click += btborrar_Click;
            btborrar.MouseEnter += btborrar_MouseEnter;
            btborrar.MouseLeave += btborrar_MouseLeave;
            // 
            // btsalir
            // 
            btsalir.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btsalir.Location = new Point(500, 345);
            btsalir.Name = "btsalir";
            btsalir.Size = new Size(121, 42);
            btsalir.TabIndex = 2;
            btsalir.Text = "salir";
            btsalir.UseVisualStyleBackColor = true;
            btsalir.Click += btsalir_Click;
            btsalir.MouseEnter += btsalir_MouseEnter;
            btsalir.MouseLeave += btsalir_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveBorder;
            label1.Font = new Font("Segoe UI Historic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(124, 91);
            label1.Name = "label1";
            label1.Size = new Size(266, 25);
            label1.TabIndex = 3;
            label1.Text = "Ingrese la medida de la base";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveBorder;
            label2.Font = new Font("Segoe UI Emoji", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(117, 157);
            label2.Name = "label2";
            label2.Size = new Size(273, 24);
            label2.TabIndex = 4;
            label2.Text = "Ingrese la medida de la altura";
            // 
            // txtbase
            // 
            txtbase.Location = new Point(396, 91);
            txtbase.Name = "txtbase";
            txtbase.Size = new Size(181, 27);
            txtbase.TabIndex = 5;
            // 
            // txtaltura
            // 
            txtaltura.Location = new Point(396, 154);
            txtaltura.Name = "txtaltura";
            txtaltura.Size = new Size(181, 27);
            txtaltura.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveBorder;
            label3.Font = new Font("Segoe UI Symbol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(117, 227);
            label3.Name = "label3";
            label3.Size = new Size(217, 25);
            label3.TabIndex = 7;
            label3.Text = "El area del cuadrado es";
            label3.Click += label3_Click;
            // 
            // txtarea
            // 
            txtarea.Enabled = false;
            txtarea.Location = new Point(396, 225);
            txtarea.Name = "txtarea";
            txtarea.Size = new Size(221, 27);
            txtarea.TabIndex = 8;
            // 
            // Frmrectangulo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(txtarea);
            Controls.Add(label3);
            Controls.Add(txtaltura);
            Controls.Add(txtbase);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btsalir);
            Controls.Add(btborrar);
            Controls.Add(btcalcular);
            Name = "Frmrectangulo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frmrectangulo";
            Load += Frmrectangulo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btcalcular;
        private Button btborrar;
        private Button btsalir;
        private Label label1;
        private Label label2;
        private TextBox txtbase;
        private TextBox txtaltura;
        private Label label3;
        private TextBox txtarea;
    }
}