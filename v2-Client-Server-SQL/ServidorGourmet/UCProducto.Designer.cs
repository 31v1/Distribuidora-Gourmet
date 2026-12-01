namespace ServidorGourmet
{
    partial class UCProducto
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            btnGuardar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnLimpiar = new Button();
            groupBox1 = new GroupBox();
            txtPrecio = new TextBox();
            txtCategoria = new TextBox();
            label6 = new Label();
            txtNombre = new TextBox();
            label5 = new Label();
            txtId = new TextBox();
            dgvProductos = new DataGridView();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(86, 527);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 54);
            btnGuardar.TabIndex = 34;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 36);
            label2.Name = "label2";
            label2.Size = new Size(396, 59);
            label2.TabIndex = 32;
            label2.Text = "Registrar producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F);
            label3.Location = new Point(15, 56);
            label3.Name = "label3";
            label3.Size = new Size(102, 35);
            label3.TabIndex = 3;
            label3.Text = "Código:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F);
            label4.Location = new Point(15, 123);
            label4.Name = "label4";
            label4.Size = new Size(117, 35);
            label4.TabIndex = 4;
            label4.Text = "Nombre:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(246, 527);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 35;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtPrecio);
            groupBox1.Controls.Add(txtCategoria);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtId);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(55, 121);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 400);
            groupBox1.TabIndex = 33;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos del Producto";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecio.Location = new Point(270, 236);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(356, 42);
            txtPrecio.TabIndex = 12;
            // 
            // txtCategoria
            // 
            txtCategoria.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCategoria.Location = new Point(270, 176);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(356, 42);
            txtCategoria.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 183);
            label6.Name = "label6";
            label6.Size = new Size(131, 35);
            label6.TabIndex = 6;
            label6.Text = "Categoria:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(267, 116);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(359, 42);
            txtNombre.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.Location = new Point(15, 243);
            label5.Name = "label5";
            label5.Size = new Size(199, 35);
            label5.TabIndex = 13;
            label5.Text = "Precio de venta:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtId
            // 
            txtId.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(267, 49);
            txtId.Name = "txtId";
            txtId.Size = new Size(359, 42);
            txtId.TabIndex = 8;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToOrderColumns = true;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Transparent;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.Format = "C0";
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = null;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProductos.Location = new Point(55, 717);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 72;
            dgvProductos.Size = new Size(1261, 460);
            dgvProductos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(55, 634);
            label1.Name = "label1";
            label1.Size = new Size(442, 59);
            label1.TabIndex = 39;
            label1.Text = "Listado de productos";
            // 
            // UCProducto
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(dgvProductos);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(groupBox1);
            Name = "UCProducto";
            Size = new Size(1411, 1250);
            Load += UCProducto_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnLimpiar;
        private GroupBox groupBox1;
        private TextBox txtPrecio;
        private Label label6;
        private Label label5;
        private TextBox txtId;
        private DataGridView dgvProductos;
        private TextBox txtCategoria;
        private TextBox txtNombre;
        private Label label1;
    }
}
