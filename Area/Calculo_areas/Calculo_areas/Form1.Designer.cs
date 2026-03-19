namespace Calculo_areas
{
    partial class FrmTriangulo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txt = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnsalir = new Button();
            btnborrar = new Button();
            bnts = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(110, 90);
            label1.Name = "label1";
            label1.Size = new Size(281, 28);
            label1.TabIndex = 0;
            label1.Text = "Ingrese la medida de la base";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(97, 144);
            label2.Name = "label2";
            label2.Size = new Size(294, 28);
            label2.TabIndex = 1;
            label2.Text = "Ingrese la medida de la altura";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(97, 196);
            label3.Name = "label3";
            label3.Size = new Size(245, 28);
            label3.TabIndex = 2;
            label3.Text = "El area del rectangulo es";
            // 
            // txt
            // 
            txt.BackColor = SystemColors.Highlight;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Location = new Point(407, 94);
            txt.Name = "txt";
            txt.Size = new Size(207, 27);
            txt.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ButtonFace;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Enabled = false;
            textBox2.Location = new Point(388, 200);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(207, 27);
            textBox2.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.Highlight;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Location = new Point(421, 144);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(207, 27);
            textBox3.TabIndex = 5;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // btnsalir
            // 
            btnsalir.BackColor = SystemColors.ActiveCaption;
            btnsalir.Location = new Point(174, 336);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(146, 48);
            btnsalir.TabIndex = 6;
            btnsalir.Text = "Calcular";
            btnsalir.UseVisualStyleBackColor = false;
            btnsalir.Click += btnsalir_Click;
            btnsalir.Enter += btnsalir_Enter;
            btnsalir.MouseEnter += btnsalir_MouseEnter;
            btnsalir.MouseLeave += btnsalir_MouseLeave;
            // 
            // btnborrar
            // 
            btnborrar.BackColor = SystemColors.ActiveCaption;
            btnborrar.Location = new Point(349, 336);
            btnborrar.Name = "btnborrar";
            btnborrar.Size = new Size(146, 48);
            btnborrar.TabIndex = 7;
            btnborrar.Text = "Borrar";
            btnborrar.UseVisualStyleBackColor = false;
            btnborrar.Click += btnborrar_Click;
            // 
            // bnts
            // 
            bnts.BackColor = SystemColors.ActiveCaption;
            bnts.Location = new Point(522, 336);
            bnts.Name = "bnts";
            bnts.Size = new Size(146, 48);
            bnts.TabIndex = 8;
            bnts.Text = "Salir";
            bnts.UseVisualStyleBackColor = false;
            bnts.Click += bnts_Click;
            // 
            // FrmTriangulo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(bnts);
            Controls.Add(btnborrar);
            Controls.Add(btnsalir);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(txt);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmTriangulo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Areadeuntriangulo";
            Load += FrmTriangulo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txt;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button btnsalir;
        private Button btnborrar;
        private Button bnts;
    }
}
