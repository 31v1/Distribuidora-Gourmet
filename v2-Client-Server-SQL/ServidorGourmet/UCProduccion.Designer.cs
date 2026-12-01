namespace ServidorGourmet
{
    partial class UCProduccion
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
            dgvProduccion = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            txtId = new TextBox();
            btnGuardar = new Button();
            label2 = new Label();
            btnLimpiar = new Button();
            groupBox1 = new GroupBox();
            txtCosto = new TextBox();
            dtpFechaProduccion = new DateTimePicker();
            txtCantidadProducida = new TextBox();
            label7 = new Label();
            label1 = new Label();
            cmbProducto = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProduccion).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProduccion
            // 
            dgvProduccion.AllowUserToOrderColumns = true;
            dgvProduccion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduccion.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvProduccion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvProduccion.DefaultCellStyle = dataGridViewCellStyle1;
            dgvProduccion.Location = new Point(11, 714);
            dgvProduccion.Name = "dgvProduccion";
            dgvProduccion.ReadOnly = true;
            dgvProduccion.RowHeadersWidth = 72;
            dgvProduccion.Size = new Size(1261, 511);
            dgvProduccion.TabIndex = 0;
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
            label4.Size = new Size(128, 35);
            label4.TabIndex = 4;
            label4.Text = "Producto:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 192);
            label6.Name = "label6";
            label6.Size = new Size(247, 35);
            label6.TabIndex = 6;
            label6.Text = "Cantidad producida:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtId
            // 
            txtId.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(351, 49);
            txtId.Name = "txtId";
            txtId.Size = new Size(359, 42);
            txtId.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(33, 576);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 54);
            btnGuardar.TabIndex = 50;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(437, 59);
            label2.TabIndex = 48;
            label2.Text = "Registrar producción";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(242, 576);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 51;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCosto);
            groupBox1.Controls.Add(dtpFechaProduccion);
            groupBox1.Controls.Add(txtCantidadProducida);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbProducto);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtId);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 85);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 425);
            groupBox1.TabIndex = 49;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos de la producción";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(351, 344);
            txtCosto.Name = "txtCosto";
            txtCosto.ReadOnly = true;
            txtCosto.Size = new Size(363, 39);
            txtCosto.TabIndex = 19;
            // 
            // dtpFechaProduccion
            // 
            dtpFechaProduccion.Location = new Point(351, 260);
            dtpFechaProduccion.Name = "dtpFechaProduccion";
            dtpFechaProduccion.Size = new Size(359, 39);
            dtpFechaProduccion.TabIndex = 18;
            // 
            // txtCantidadProducida
            // 
            txtCantidadProducida.Location = new Point(355, 188);
            txtCantidadProducida.Name = "txtCantidadProducida";
            txtCantidadProducida.Size = new Size(359, 39);
            txtCantidadProducida.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(15, 344);
            label7.Name = "label7";
            label7.Size = new Size(259, 35);
            label7.TabIndex = 16;
            label7.Text = "Costo de producción:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 260);
            label1.Name = "label1";
            label1.Size = new Size(261, 35);
            label1.TabIndex = 15;
            label1.Text = "Fecha de producción:";
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(355, 123);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(359, 40);
            cmbProducto.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(14, 654);
            label5.Name = "label5";
            label5.Size = new Size(507, 59);
            label5.TabIndex = 52;
            label5.Text = "Listado de producciones";
            // 
            // UCProduccion
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label5);
            Controls.Add(dgvProduccion);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(groupBox1);
            Name = "UCProduccion";
            Size = new Size(1411, 1275);
            Load += UCProduccion_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduccion).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label label3;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox txtId;
        private Button btnGuardar;
        private Label label2;
        private Button btnLimpiar;
        private GroupBox groupBox1;
        private ComboBox cmbProducto;
        private TextBox txtCantidadRequerida;
        private TextBox txtCosto;
        private DateTimePicker dtpFechaProduccion;
        private TextBox txtCantidadProducida;
        private Label label7;
        private Label label1;
        private DataGridView dgvProduccion;
    }
}
