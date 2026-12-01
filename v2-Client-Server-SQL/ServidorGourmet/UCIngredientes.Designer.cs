namespace ServidorGourmet
{
    partial class UCIngredientes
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
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            txtExistencia = new TextBox();
            txtMedida = new TextBox();
            txtNombre = new TextBox();
            btnLimpiar = new Button();
            txtCosto = new TextBox();
            lblCosto = new Label();
            btnGuardar = new Button();
            label5 = new Label();
            txtId = new TextBox();
            groupBox1 = new GroupBox();
            label2 = new Label();
            dgvIngredientes = new DataGridView();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngredientes).BeginInit();
            SuspendLayout();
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
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 183);
            label6.Name = "label6";
            label6.Size = new Size(231, 35);
            label6.TabIndex = 6;
            label6.Text = "Unidad de medida:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtExistencia
            // 
            txtExistencia.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtExistencia.Location = new Point(270, 236);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(356, 42);
            txtExistencia.TabIndex = 12;
            // 
            // txtMedida
            // 
            txtMedida.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMedida.Location = new Point(270, 176);
            txtMedida.Name = "txtMedida";
            txtMedida.Size = new Size(356, 42);
            txtMedida.TabIndex = 11;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(267, 116);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(359, 42);
            txtNombre.TabIndex = 9;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(237, 525);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 27;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // txtCosto
            // 
            txtCosto.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCosto.Location = new Point(270, 312);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(356, 42);
            txtCosto.TabIndex = 15;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Calibri", 12F);
            lblCosto.Location = new Point(15, 312);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(189, 35);
            lblCosto.TabIndex = 14;
            lblCosto.Text = "Precio unitario:";
            lblCosto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(77, 525);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 54);
            btnGuardar.TabIndex = 26;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.Location = new Point(15, 243);
            label5.Name = "label5";
            label5.Size = new Size(212, 35);
            label5.TabIndex = 13;
            label5.Text = "Existencia Actual:";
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
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtCosto);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtExistencia);
            groupBox1.Controls.Add(lblCosto);
            groupBox1.Controls.Add(txtMedida);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtId);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(46, 119);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 400);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos del Ingrediente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(35, 34);
            label2.Name = "label2";
            label2.Size = new Size(442, 59);
            label2.TabIndex = 24;
            label2.Text = "Registrar ingrediente";
            // 
            // dgvIngredientes
            // 
            dgvIngredientes.AllowUserToOrderColumns = true;
            dgvIngredientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIngredientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngredientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvIngredientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvIngredientes.DefaultCellStyle = dataGridViewCellStyle1;
            dgvIngredientes.Location = new Point(46, 699);
            dgvIngredientes.Name = "dgvIngredientes";
            dgvIngredientes.ReadOnly = true;
            dgvIngredientes.RowHeadersWidth = 72;
            dgvIngredientes.Size = new Size(1261, 513);
            dgvIngredientes.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 627);
            label1.Name = "label1";
            label1.Size = new Size(488, 59);
            label1.TabIndex = 31;
            label1.Text = "Listado de ingredientes";
            // 
            // UCIngredientes
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvIngredientes);
            Controls.Add(label1);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Name = "UCIngredientes";
            Size = new Size(1411, 1250);
            Load += UCIngredientes_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngredientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private Label label6;
        private TextBox txtExistencia;
        private TextBox txtMedida;
        private TextBox txtNombre;
        private Button btnLimpiar;
        private TextBox txtCosto;
        private Label lblCosto;
        private Button btnGuardar;
        private Label label5;
        private TextBox txtId;
        private GroupBox groupBox1;
        private Label label2;
        private DataGridView dgvIngredientes;
        private Label label1;
    }
}
