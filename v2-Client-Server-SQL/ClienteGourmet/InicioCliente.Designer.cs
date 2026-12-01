namespace ClienteGourmet
{
    partial class InicioCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InicioCliente));
            PanelImagen = new Panel();
            boxImagen = new PictureBox();
            panelAZUL = new Panel();
            lblResultado = new Label();
            btnConectar = new Button();
            txtId = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            PanelImagen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)boxImagen).BeginInit();
            panelAZUL.SuspendLayout();
            SuspendLayout();
            // 
            // PanelImagen
            // 
            PanelImagen.BackColor = Color.PapayaWhip;
            PanelImagen.Controls.Add(boxImagen);
            PanelImagen.Dock = DockStyle.Left;
            PanelImagen.Location = new Point(0, 0);
            PanelImagen.Name = "PanelImagen";
            PanelImagen.Size = new Size(410, 1186);
            PanelImagen.TabIndex = 2;
            // 
            // boxImagen
            // 
            boxImagen.BackColor = Color.FromArgb(5, 38, 72);
            boxImagen.Dock = DockStyle.Fill;
            boxImagen.Image = (Image)resources.GetObject("boxImagen.Image");
            boxImagen.Location = new Point(0, 0);
            boxImagen.Name = "boxImagen";
            boxImagen.Size = new Size(410, 1186);
            boxImagen.SizeMode = PictureBoxSizeMode.Zoom;
            boxImagen.TabIndex = 0;
            boxImagen.TabStop = false;
            // 
            // panelAZUL
            // 
            panelAZUL.BackColor = Color.FromArgb(245, 247, 250);
            panelAZUL.Controls.Add(lblResultado);
            panelAZUL.Controls.Add(btnConectar);
            panelAZUL.Controls.Add(txtId);
            panelAZUL.Controls.Add(label3);
            panelAZUL.Controls.Add(label2);
            panelAZUL.Controls.Add(label1);
            panelAZUL.Dock = DockStyle.Fill;
            panelAZUL.Location = new Point(0, 0);
            panelAZUL.Name = "panelAZUL";
            panelAZUL.Size = new Size(1387, 1186);
            panelAZUL.TabIndex = 3;
            // 
            // lblResultado
            // 
            lblResultado.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(691, 717);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(370, 89);
            lblResultado.TabIndex = 6;
            // 
            // btnConectar
            // 
            btnConectar.BackColor = Color.FromArgb(46, 204, 113);
            btnConectar.FlatAppearance.BorderSize = 0;
            btnConectar.FlatStyle = FlatStyle.Flat;
            btnConectar.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConectar.Location = new Point(728, 589);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(300, 69);
            btnConectar.TabIndex = 5;
            btnConectar.Text = "Conectar e Ingresar";
            btnConectar.UseVisualStyleBackColor = false;
            btnConectar.Click += btnConectar_Click;
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(656, 455);
            txtId.Multiline = true;
            txtId.Name = "txtId";
            txtId.Size = new Size(466, 70);
            txtId.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(737, 308);
            label3.Name = "label3";
            label3.Size = new Size(291, 35);
            label3.TabIndex = 2;
            label3.Text = "Ingrese su identificación";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 14.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(691, 214);
            label2.Name = "label2";
            label2.Size = new Size(385, 40);
            label2.TabIndex = 1;
            label2.Text = "Sistema de Pedidos en línea";
            // 
            // label1
            // 
            label1.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(656, 101);
            label1.Name = "label1";
            label1.Size = new Size(474, 96);
            label1.TabIndex = 0;
            label1.Text = "Bienvenido";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // InicioCliente
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1387, 1186);
            Controls.Add(PanelImagen);
            Controls.Add(panelAZUL);
            Name = "InicioCliente";
            Text = "InicioCliente";
            PanelImagen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)boxImagen).EndInit();
            panelAZUL.ResumeLayout(false);
            panelAZUL.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelImagen;
        private PictureBox boxImagen;
        private Panel panelAZUL;
        private Button btnConectar;
        private TextBox txtId;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblResultado;
    }
}