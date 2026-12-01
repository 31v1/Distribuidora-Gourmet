namespace ServidorGourmet
{
    partial class UCVentas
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvVenta = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            btnGuardar = new Button();
            label2 = new Label();
            btnLimpiar = new Button();
            groupBox1 = new GroupBox();
            txtCantidad = new TextBox();
            cmbProduccion = new ComboBox();
            cmbCajero = new ComboBox();
            cmbCliente = new ComboBox();
            dtpFechaVenta = new DateTimePicker();
            label7 = new Label();
            label1 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvVenta
            // 
            dgvVenta.AllowUserToOrderColumns = true;
            dgvVenta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVenta.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvVenta.DefaultCellStyle = dataGridViewCellStyle1;
            dgvVenta.ImeMode = ImeMode.NoControl;
            dgvVenta.Location = new Point(37, 761);
            dgvVenta.Name = "dgvVenta";
            dgvVenta.ReadOnly = true;
            dgvVenta.RowHeadersWidth = 72;
            dgvVenta.Size = new Size(1338, 460);
            dgvVenta.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F);
            label3.Location = new Point(15, 56);
            label3.Name = "label3";
            label3.Size = new Size(102, 35);
            label3.TabIndex = 3;
            label3.Text = "Cliente:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F);
            label4.Location = new Point(15, 123);
            label4.Name = "label4";
            label4.Size = new Size(89, 35);
            label4.TabIndex = 4;
            label4.Text = "Cajero";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 192);
            label6.Name = "label6";
            label6.Size = new Size(152, 35);
            label6.TabIndex = 6;
            label6.Text = "Producción:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(59, 545);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 54);
            btnGuardar.TabIndex = 55;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 21);
            label2.Name = "label2";
            label2.Size = new Size(483, 59);
            label2.TabIndex = 53;
            label2.Text = "Registrar venta interna";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(271, 545);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 56;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCantidad);
            groupBox1.Controls.Add(cmbProduccion);
            groupBox1.Controls.Add(cmbCajero);
            groupBox1.Controls.Add(cmbCliente);
            groupBox1.Controls.Add(dtpFechaVenta);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label6);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(37, 106);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 402);
            groupBox1.TabIndex = 54;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos de la venta";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(249, 256);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(359, 39);
            txtCantidad.TabIndex = 22;
            // 
            // cmbProduccion
            // 
            cmbProduccion.FormattingEnabled = true;
            cmbProduccion.Location = new Point(249, 187);
            cmbProduccion.Name = "cmbProduccion";
            cmbProduccion.Size = new Size(359, 40);
            cmbProduccion.TabIndex = 21;
            // 
            // cmbCajero
            // 
            cmbCajero.FormattingEnabled = true;
            cmbCajero.Location = new Point(249, 118);
            cmbCajero.Name = "cmbCajero";
            cmbCajero.Size = new Size(359, 40);
            cmbCajero.TabIndex = 20;
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(249, 51);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(359, 40);
            cmbCliente.TabIndex = 19;
            // 
            // dtpFechaVenta
            // 
            dtpFechaVenta.Location = new Point(249, 319);
            dtpFechaVenta.Name = "dtpFechaVenta";
            dtpFechaVenta.Size = new Size(359, 39);
            dtpFechaVenta.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(15, 323);
            label7.Name = "label7";
            label7.Size = new Size(195, 35);
            label7.TabIndex = 16;
            label7.Text = "Fecha de venta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 260);
            label1.Name = "label1";
            label1.Size = new Size(125, 35);
            label1.TabIndex = 15;
            label1.Text = "Cantidad:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(37, 685);
            label5.Name = "label5";
            label5.Size = new Size(373, 59);
            label5.TabIndex = 45;
            label5.Text = "Listado de ventas";
            // 
            // UCVentas
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label5);
            Controls.Add(dgvVenta);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(groupBox1);
            Name = "UCVentas";
            Size = new Size(1411, 1250);
            Load += UCVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVenta;
        private Label label3;
        private Label label4;
        private Label label6;
        private TextBox txtId;
        private Button btnGuardar;
        private Label label2;
        private Button btnLimpiar;
        private GroupBox groupBox1;
        private TextBox txtCosto;
        private DateTimePicker dtpFechaVenta;
        private TextBox txtCantidadProducida;
        private Label label7;
        private Label label1;
        private TextBox txtCantidad;
        private ComboBox cmbProduccion;
        private ComboBox cmbCajero;
        private ComboBox cmbCliente;
        private ComboBox cmbProducto;
        private Label label5;
    }
}
