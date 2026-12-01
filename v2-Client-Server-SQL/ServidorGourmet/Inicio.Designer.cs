namespace ServidorGourmet
{
    partial class Inicio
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label11 = new Label();
            panel1 = new Panel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(10, 37, 64);
            label1.Location = new Point(225, 165);
            label1.Name = "label1";
            label1.Size = new Size(555, 68);
            label1.TabIndex = 0;
            label1.Text = "Distribuidora Gourmet";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 14.1428576F, FontStyle.Bold);
            label2.Location = new Point(279, 310);
            label2.Name = "label2";
            label2.Size = new Size(445, 40);
            label2.TabIndex = 1;
            label2.Text = "Sistema de gestión Empresarial";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 14.1428576F, FontStyle.Bold);
            label3.Location = new Point(132, 661);
            label3.Name = "label3";
            label3.Size = new Size(715, 80);
            label3.TabIndex = 2;
            label3.Text = "Sistema de Administración y Control de Inventario,\nProducción y Ventas";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Calibri", 14.1428576F, FontStyle.Bold);
            label11.Location = new Point(236, 530);
            label11.Name = "label11";
            label11.Size = new Size(498, 40);
            label11.TabIndex = 10;
            label11.Text = "Bienvenido al Panel Administrativo";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(212, 175, 55);
            panel1.Location = new Point(132, 429);
            panel1.Name = "panel1";
            panel1.Size = new Size(717, 10);
            panel1.TabIndex = 12;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(label11);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Inicio";
            Size = new Size(1046, 1236);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Panel panel1;
    }
}
