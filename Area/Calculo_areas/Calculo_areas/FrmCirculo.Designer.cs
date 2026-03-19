namespace Calculo_areas
{
    partial class FrmCirculo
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
            btresultado = new Button();
            txtradio = new TextBox();
            btborrar = new Button();
            btsalir = new Button();
            label2 = new Label();
            txtarea = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(79, 127);
            label1.Name = "label1";
            label1.Size = new Size(270, 28);
            label1.TabIndex = 0;
            label1.Text = "Ingrese la medida del radio";
            // 
            // btresultado
            // 
            btresultado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btresultado.Location = new Point(115, 345);
            btresultado.Name = "btresultado";
            btresultado.Size = new Size(161, 68);
            btresultado.TabIndex = 1;
            btresultado.Text = "Ver Resultado";
            btresultado.UseVisualStyleBackColor = true;
            btresultado.Click += btresultado_Click;
            btresultado.MouseEnter += btresultado_MouseEnter;
            btresultado.MouseLeave += btresultado_MouseLeave;
            // 
            // txtradio
            // 
            txtradio.Location = new Point(369, 127);
            txtradio.Name = "txtradio";
            txtradio.Size = new Size(222, 27);
            txtradio.TabIndex = 2;
            // 
            // btborrar
            // 
            btborrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btborrar.Location = new Point(318, 345);
            btborrar.Name = "btborrar";
            btborrar.Size = new Size(161, 68);
            btborrar.TabIndex = 3;
            btborrar.Text = "Borrar";
            btborrar.UseVisualStyleBackColor = true;
            btborrar.Click += btborrar_Click;
            btborrar.MouseEnter += btborrar_MouseEnter;
            btborrar.MouseLeave += btborrar_MouseLeave;
            // 
            // btsalir
            // 
            btsalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btsalir.Location = new Point(518, 345);
            btsalir.Name = "btsalir";
            btsalir.Size = new Size(161, 68);
            btsalir.TabIndex = 4;
            btsalir.Text = "Salir";
            btsalir.UseVisualStyleBackColor = true;
            btsalir.Click += btsalir_Click;
            btsalir.MouseEnter += btsalir_MouseEnter;
            btsalir.MouseLeave += btsalir_MouseLeave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(115, 191);
            label2.Name = "label2";
            label2.Size = new Size(213, 28);
            label2.TabIndex = 5;
            label2.Text = "El area del circulo es ";
            // 
            // txtarea
            // 
            txtarea.Enabled = false;
            txtarea.Location = new Point(369, 191);
            txtarea.Name = "txtarea";
            txtarea.Size = new Size(223, 27);
            txtarea.TabIndex = 6;
            // 
            // FrmCirculo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(txtarea);
            Controls.Add(label2);
            Controls.Add(btsalir);
            Controls.Add(btborrar);
            Controls.Add(txtradio);
            Controls.Add(btresultado);
            Controls.Add(label1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "FrmCirculo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCirculo";
            Load += FrmCirculo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btresultado;
        private TextBox txtradio;
        private Button btborrar;
        private Button btsalir;
        private Label label2;
        private TextBox txtarea;
    }
}