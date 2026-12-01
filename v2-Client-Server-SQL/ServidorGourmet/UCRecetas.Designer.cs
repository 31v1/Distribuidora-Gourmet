namespace ServidorGourmet
{
    partial class UCRecetas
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
            dgvRecetas = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            txtCantidad = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txtId = new TextBox();
            btnGuardar = new Button();
            label2 = new Label();
            btnLimpiar = new Button();
            groupBox1 = new GroupBox();
            lblUnidad = new Label();
            cmbIngrediente = new ComboBox();
            cmbProducto = new ComboBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRecetas).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRecetas
            // 
            dgvRecetas.AllowUserToOrderColumns = true;
            dgvRecetas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecetas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvRecetas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecetas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = null;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecetas.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecetas.Location = new Point(44, 661);
            dgvRecetas.Name = "dgvRecetas";
            dgvRecetas.ReadOnly = true;
            dgvRecetas.RowHeadersWidth = 72;
            dgvRecetas.Size = new Size(1261, 554);
            dgvRecetas.TabIndex = 0;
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
            // txtCantidad
            // 
            txtCantidad.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCantidad.Location = new Point(267, 236);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(356, 42);
            txtCantidad.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 183);
            label6.Name = "label6";
            label6.Size = new Size(155, 35);
            label6.TabIndex = 6;
            label6.Text = "Ingrediente:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.Location = new Point(15, 243);
            label5.Name = "label5";
            label5.Size = new Size(243, 35);
            label5.TabIndex = 13;
            label5.Text = "Cantidad requerida:";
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
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(86, 537);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 54);
            btnGuardar.TabIndex = 42;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 46);
            label2.Name = "label2";
            label2.Size = new Size(338, 59);
            label2.TabIndex = 40;
            label2.Text = "Registrar receta";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(246, 537);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 43;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblUnidad);
            groupBox1.Controls.Add(cmbIngrediente);
            groupBox1.Controls.Add(cmbProducto);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtCantidad);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtId);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(55, 131);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 400);
            groupBox1.TabIndex = 41;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos de la receta";
            // 
            // lblUnidad
            // 
            lblUnidad.AutoSize = true;
            lblUnidad.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnidad.Location = new Point(505, 183);
            lblUnidad.Name = "lblUnidad";
            lblUnidad.Size = new Size(86, 35);
            lblUnidad.TabIndex = 16;
            lblUnidad.Text = "label1";
            lblUnidad.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbIngrediente
            // 
            cmbIngrediente.FormattingEnabled = true;
            cmbIngrediente.Location = new Point(267, 178);
            cmbIngrediente.Name = "cmbIngrediente";
            cmbIngrediente.Size = new Size(212, 40);
            cmbIngrediente.TabIndex = 15;
            cmbIngrediente.SelectedIndexChanged += cmbIngrediente_SelectedIndexChanged;
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(267, 118);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(212, 40);
            cmbProducto.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 599);
            label1.Name = "label1";
            label1.Size = new Size(384, 59);
            label1.TabIndex = 44;
            label1.Text = "Listado de recetas";
            // 
            // UCRecetas
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(dgvRecetas);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(groupBox1);
            Name = "UCRecetas";
            Size = new Size(1411, 1250);
            Load += UCRecetas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRecetas).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnModificar;
        private DataGridView dgvRecetas;
        private Label label3;
        private Label label4;
        private TextBox txtCantidad;
        private Label label6;
        private Label label5;
        private TextBox txtId;
        private Button btnGuardar;
        private Label label2;
        private Button btnLimpiar;
        private GroupBox groupBox1;
        private Button button4;
        private ComboBox cmbIngrediente;
        private ComboBox cmbProducto;
        private Label lblUnidad;
        private Label label1;
    }
}
