namespace ClienteGourmet
{
    partial class MenuCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuCliente));
            pbLogo = new PictureBox();
            panel1 = new Panel();
            btnCompras = new Button();
            btnNuevoPedido = new Button();
            pContenido = new Panel();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.FromArgb(10, 37, 64);
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(-38, -1);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(434, 403);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 2;
            pbLogo.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 37, 64);
            panel1.Controls.Add(btnCompras);
            panel1.Controls.Add(btnNuevoPedido);
            panel1.Location = new Point(-3, 396);
            panel1.Name = "panel1";
            panel1.Size = new Size(350, 793);
            panel1.TabIndex = 3;
            // 
            // btnCompras
            // 
            btnCompras.Dock = DockStyle.Top;
            btnCompras.FlatAppearance.BorderSize = 0;
            btnCompras.FlatStyle = FlatStyle.Flat;
            btnCompras.Font = new Font("Calibri", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompras.ForeColor = Color.FromArgb(212, 175, 55);
            btnCompras.Location = new Point(0, 84);
            btnCompras.Margin = new Padding(0);
            btnCompras.Name = "btnCompras";
            btnCompras.Size = new Size(350, 76);
            btnCompras.TabIndex = 0;
            btnCompras.Text = "Mis compras";
            btnCompras.UseVisualStyleBackColor = true;
            btnCompras.Click += btnCompras_Click;
            // 
            // btnNuevoPedido
            // 
            btnNuevoPedido.Dock = DockStyle.Top;
            btnNuevoPedido.FlatAppearance.BorderSize = 0;
            btnNuevoPedido.FlatStyle = FlatStyle.Flat;
            btnNuevoPedido.Font = new Font("Calibri", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevoPedido.ForeColor = Color.FromArgb(212, 175, 55);
            btnNuevoPedido.Location = new Point(0, 0);
            btnNuevoPedido.Margin = new Padding(0);
            btnNuevoPedido.Name = "btnNuevoPedido";
            btnNuevoPedido.Size = new Size(350, 84);
            btnNuevoPedido.TabIndex = 3;
            btnNuevoPedido.Text = "Nuevo pedido";
            btnNuevoPedido.UseVisualStyleBackColor = true;
            btnNuevoPedido.Click += btnNuevoPedido_Click;
            // 
            // pContenido
            // 
            pContenido.BackColor = Color.FromArgb(245, 247, 250);
            pContenido.Location = new Point(347, -4);
            pContenido.Name = "pContenido";
            pContenido.Size = new Size(1039, 1193);
            pContenido.TabIndex = 4;
            // 
            // MenuCliente
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1387, 1186);
            Controls.Add(pContenido);
            Controls.Add(pbLogo);
            Controls.Add(panel1);
            Name = "MenuCliente";
            Text = "MenuCliente";

            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pbLogo;
        private Panel panel1;
        private Panel pContenido;
        private Button btnCompras;
        private Button btnNuevoPedido;
    }
}