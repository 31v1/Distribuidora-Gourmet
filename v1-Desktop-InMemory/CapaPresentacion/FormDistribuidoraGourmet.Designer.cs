namespace CapaPresentacion
{
    partial class FormDistribuidoraGourmet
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
            btnEntrar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 192, 192);
            label1.Location = new Point(130, 93);
            label1.Name = "label1";
            label1.Size = new Size(540, 65);
            label1.TabIndex = 0;
            label1.Text = "Distribuidora Gourmet";
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(246, 205);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(304, 48);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Entrar al sistema de registro";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // btnSalir
            // 
            btnSalir.ForeColor = Color.Red;
            btnSalir.Location = new Point(367, 301);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(78, 51);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FormDistribuidoraGourmet
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnEntrar);
            Controls.Add(label1);
            Name = "FormDistribuidoraGourmet";
            Text = "FormDistribuidoraGourmet";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnEntrar;
        private Button btnSalir;
    }
}