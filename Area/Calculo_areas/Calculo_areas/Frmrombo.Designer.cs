namespace Calculo_areas
{
    partial class Frmrombo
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
            label2 = new Label();
            label3 = new Label();
            btresultado = new Button();
            btsalir = new Button();
            btborrar = new Button();
            txtmayor = new TextBox();
            txtmenor = new TextBox();
            txtarea = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveBorder;
            label1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(88, 88);
            label1.Name = "label1";
            label1.Size = new Size(265, 28);
            label1.TabIndex = 0;
            label1.Text = "Ingrese la Diagonal mayor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveBorder;
            label2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(88, 163);
            label2.Name = "label2";
            label2.Size = new Size(266, 28);
            label2.TabIndex = 1;
            label2.Text = "Ingrese la Diagonal menor";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveBorder;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(88, 228);
            label3.Name = "label3";
            label3.Size = new Size(215, 28);
            label3.TabIndex = 2;
            label3.Text = "El area del rombo es ";
            // 
            // btresultado
            // 
            btresultado.Font = new Font("Segoe UI Historic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btresultado.Location = new Point(88, 343);
            btresultado.Name = "btresultado";
            btresultado.Size = new Size(181, 57);
            btresultado.TabIndex = 3;
            btresultado.Text = "Ver Resultado";
            btresultado.UseVisualStyleBackColor = true;
            btresultado.Click += btresultado_Click;
            btresultado.MouseEnter += btresultado_MouseEnter;
            btresultado.MouseLeave += btresultado_MouseLeave;
            // 
            // btsalir
            // 
            btsalir.Font = new Font("Segoe UI Historic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btsalir.Location = new Point(521, 343);
            btsalir.Name = "btsalir";
            btsalir.Size = new Size(181, 57);
            btsalir.TabIndex = 4;
            btsalir.Text = "Salir";
            btsalir.UseVisualStyleBackColor = true;
            btsalir.Click += btsalir_Click;
            btsalir.MouseEnter += btsalir_MouseEnter;
            btsalir.MouseLeave += btsalir_MouseLeave;
            // 
            // btborrar
            // 
            btborrar.Font = new Font("Segoe UI Historic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btborrar.Location = new Point(296, 343);
            btborrar.Name = "btborrar";
            btborrar.Size = new Size(181, 57);
            btborrar.TabIndex = 5;
            btborrar.Text = "Borrar";
            btborrar.UseVisualStyleBackColor = true;
            btborrar.Click += btborrar_Click;
            btborrar.MouseEnter += btborrar_MouseEnter;
            btborrar.MouseLeave += btborrar_MouseLeave;
            // 
            // txtmayor
            // 
            txtmayor.BorderStyle = BorderStyle.FixedSingle;
            txtmayor.Location = new Point(381, 89);
            txtmayor.Name = "txtmayor";
            txtmayor.Size = new Size(254, 27);
            txtmayor.TabIndex = 6;
            // 
            // txtmenor
            // 
            txtmenor.BorderStyle = BorderStyle.FixedSingle;
            txtmenor.Location = new Point(381, 163);
            txtmenor.Name = "txtmenor";
            txtmenor.Size = new Size(254, 27);
            txtmenor.TabIndex = 7;
            // 
            // txtarea
            // 
            txtarea.BorderStyle = BorderStyle.FixedSingle;
            txtarea.Enabled = false;
            txtarea.Location = new Point(381, 233);
            txtarea.Name = "txtarea";
            txtarea.Size = new Size(254, 27);
            txtarea.TabIndex = 8;
            // 
            // Frmrombo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(txtarea);
            Controls.Add(txtmenor);
            Controls.Add(txtmayor);
            Controls.Add(btborrar);
            Controls.Add(btsalir);
            Controls.Add(btresultado);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frmrombo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frmrombo";
            Load += Frmrombo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btresultado;
        private Button btsalir;
        private Button btborrar;
        private TextBox txtmayor;
        private TextBox txtmenor;
        private TextBox txtarea;
    }
}