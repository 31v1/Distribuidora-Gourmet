namespace ClienteGourmet
{
    partial class PedidoCliente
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
            label4 = new Label();
            label5 = new Label();
            cmbProducto = new ComboBox();
            label6 = new Label();
            btnRealizarPedido = new Button();
            nudCantidad = new NumericUpDown();
            txtCategoria = new TextBox();
            txtDisponibles = new TextBox();
            txtPrecio = new TextBox();
            groupBox1 = new GroupBox();
            label10 = new Label();
            lblTotal = new Label();
            lblIVA = new Label();
            lblSubTotal = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 26.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(124, 53);
            label1.Name = "label1";
            label1.Size = new Size(377, 74);
            label1.TabIndex = 0;
            label1.Text = "Nuevo Pedido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F);
            label2.Location = new Point(124, 189);
            label2.Name = "label2";
            label2.Size = new Size(128, 35);
            label2.TabIndex = 1;
            label2.Text = "Producto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F);
            label3.Location = new Point(124, 340);
            label3.Name = "label3";
            label3.Size = new Size(131, 35);
            label3.TabIndex = 2;
            label3.Text = "Categoria:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F);
            label4.Location = new Point(124, 421);
            label4.Name = "label4";
            label4.Size = new Size(154, 35);
            label4.TabIndex = 3;
            label4.Text = "Disponibles:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.Location = new Point(124, 509);
            label5.Name = "label5";
            label5.Size = new Size(192, 35);
            label5.TabIndex = 4;
            label5.Text = "Precio Unitario:";
            // 
            // cmbProducto
            // 
            cmbProducto.Font = new Font("Calibri", 18F);
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(126, 238);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(522, 59);
            cmbProducto.TabIndex = 5;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(124, 579);
            label6.Name = "label6";
            label6.Size = new Size(125, 35);
            label6.TabIndex = 6;
            label6.Text = "Cantidad:";
            // 
            // btnRealizarPedido
            // 
            btnRealizarPedido.BackColor = Color.FromArgb(46, 204, 113);
            btnRealizarPedido.FlatAppearance.BorderSize = 0;
            btnRealizarPedido.FlatStyle = FlatStyle.Flat;
            btnRealizarPedido.Font = new Font("Calibri", 12F);
            btnRealizarPedido.Location = new Point(343, 1027);
            btnRealizarPedido.Name = "btnRealizarPedido";
            btnRealizarPedido.Size = new Size(259, 79);
            btnRealizarPedido.TabIndex = 7;
            btnRealizarPedido.Text = "Realizar pedido";
            btnRealizarPedido.UseVisualStyleBackColor = false;
            btnRealizarPedido.Click += btnRealizarPedido_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Calibri", 18F);
            nudCantidad.Location = new Point(126, 631);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(210, 59);
            nudCantidad.TabIndex = 8;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // txtCategoria
            // 
            txtCategoria.Font = new Font("Calibri", 12F);
            txtCategoria.Location = new Point(343, 340);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.ReadOnly = true;
            txtCategoria.Size = new Size(305, 42);
            txtCategoria.TabIndex = 9;
            // 
            // txtDisponibles
            // 
            txtDisponibles.Font = new Font("Calibri", 12F);
            txtDisponibles.Location = new Point(343, 427);
            txtDisponibles.Name = "txtDisponibles";
            txtDisponibles.ReadOnly = true;
            txtDisponibles.Size = new Size(305, 42);
            txtDisponibles.TabIndex = 10;
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Calibri", 12F);
            txtPrecio.Location = new Point(343, 509);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(305, 42);
            txtPrecio.TabIndex = 11;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(lblTotal);
            groupBox1.Controls.Add(lblIVA);
            groupBox1.Controls.Add(lblSubTotal);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Font = new Font("Calibri", 12F);
            groupBox1.Location = new Point(404, 631);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(567, 329);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // label10
            // 
            label10.BackColor = Color.FromArgb(11, 42, 74);
            label10.BorderStyle = BorderStyle.Fixed3D;
            label10.Location = new Point(0, 208);
            label10.Name = "label10";
            label10.Size = new Size(565, 10);
            label10.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(277, 267);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 35);
            lblTotal.TabIndex = 5;
            // 
            // lblIVA
            // 
            lblIVA.AutoSize = true;
            lblIVA.Location = new Point(277, 137);
            lblIVA.Name = "lblIVA";
            lblIVA.Size = new Size(0, 35);
            lblIVA.TabIndex = 4;
            // 
            // lblSubTotal
            // 
            lblSubTotal.AutoSize = true;
            lblSubTotal.Location = new Point(277, 63);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(0, 35);
            lblSubTotal.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(29, 267);
            label9.Name = "label9";
            label9.Size = new Size(81, 35);
            label9.TabIndex = 2;
            label9.Text = "Total:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 12F);
            label8.Location = new Point(29, 137);
            label8.Name = "label8";
            label8.Size = new Size(123, 35);
            label8.TabIndex = 1;
            label8.Text = "IVA (13%)";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 12F);
            label7.Location = new Point(29, 63);
            label7.Name = "label7";
            label7.Size = new Size(118, 35);
            label7.TabIndex = 0;
            label7.Text = "Subtotal:";
            // 
            // PedidoCliente
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(txtPrecio);
            Controls.Add(txtDisponibles);
            Controls.Add(txtCategoria);
            Controls.Add(nudCantidad);
            Controls.Add(btnRealizarPedido);
            Controls.Add(label6);
            Controls.Add(cmbProducto);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PedidoCliente";
            Size = new Size(1046, 1236);
            Load += PedidoCliente_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbProducto;
        private Label label6;
        private Button btnRealizarPedido;
        private NumericUpDown nudCantidad;
        private TextBox txtCategoria;
        private TextBox txtDisponibles;
        private TextBox txtPrecio;
        private GroupBox groupBox1;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label lblTotal;
        private Label lblIVA;
        private Label lblSubTotal;
        private Label label10;
    }
}
