namespace ServidorGourmet
{
    partial class UCCajero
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textCedula = new TextBox();
            label7 = new Label();
            dgvCajero = new DataGridView();
            dtpNacimiento = new DateTimePicker();
            textNombre = new TextBox();
            textApellido = new TextBox();
            btnGuardar = new Button();
            label2 = new Label();
            dtpIngreso = new DateTimePicker();
            btnLimpiar = new Button();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtIdCajero = new TextBox();
            groupBox1 = new GroupBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCajero).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(28, 28);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textCedula
            // 
            textCedula.Location = new Point(279, 123);
            textCedula.Name = "textCedula";
            textCedula.Size = new Size(361, 39);
            textCedula.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 389);
            label7.Name = "label7";
            label7.Size = new Size(204, 33);
            label7.TabIndex = 15;
            label7.Text = "Fecha de ingreso:";
            // 
            // dgvCajero
            // 
            dgvCajero.AllowUserToOrderColumns = true;
            dgvCajero.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCajero.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCajero.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Calibri", 14.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCajero.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCajero.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCajero.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCajero.Location = new Point(30, 767);
            dgvCajero.Name = "dgvCajero";
            dgvCajero.ReadOnly = true;
            dgvCajero.RowHeadersWidth = 72;
            dgvCajero.Size = new Size(1331, 460);
            dgvCajero.TabIndex = 0;
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Location = new Point(279, 315);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(361, 39);
            dtpNacimiento.TabIndex = 19;
            // 
            // textNombre
            // 
            textNombre.Location = new Point(279, 182);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(361, 39);
            textNombre.TabIndex = 18;
            // 
            // textApellido
            // 
            textApellido.Location = new Point(279, 243);
            textApellido.Name = "textApellido";
            textApellido.Size = new Size(361, 39);
            textApellido.TabIndex = 17;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(29, 627);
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
            label2.Location = new Point(3, 22);
            label2.Name = "label2";
            label2.Size = new Size(335, 59);
            label2.TabIndex = 53;
            label2.Text = "Registrar cajero";
            // 
            // dtpIngreso
            // 
            dtpIngreso.Location = new Point(279, 383);
            dtpIngreso.Name = "dtpIngreso";
            dtpIngreso.Size = new Size(361, 39);
            dtpIngreso.TabIndex = 20;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(205, 627);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 56;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 321);
            label1.Name = "label1";
            label1.Size = new Size(246, 33);
            label1.TabIndex = 14;
            label1.Text = "Fecha de nacimiento:";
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
            label4.Size = new Size(101, 35);
            label4.TabIndex = 4;
            label4.Text = "Cédula:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 183);
            label6.Name = "label6";
            label6.Size = new Size(117, 35);
            label6.TabIndex = 6;
            label6.Text = "Nombre:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.Location = new Point(16, 247);
            label5.Name = "label5";
            label5.Size = new Size(116, 35);
            label5.TabIndex = 13;
            label5.Text = "Apellido:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtIdCajero
            // 
            txtIdCajero.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdCajero.Location = new Point(279, 49);
            txtIdCajero.Name = "txtIdCajero";
            txtIdCajero.Size = new Size(359, 42);
            txtIdCajero.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpIngreso);
            groupBox1.Controls.Add(dtpNacimiento);
            groupBox1.Controls.Add(textNombre);
            groupBox1.Controls.Add(textApellido);
            groupBox1.Controls.Add(textCedula);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtIdCajero);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 107);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 468);
            groupBox1.TabIndex = 54;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos del cajero";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(30, 711);
            label8.Name = "label8";
            label8.Size = new Size(613, 59);
            label8.TabIndex = 58;
            label8.Text = "Listado de cajeros registrados";
            // 
            // UCCajero
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label8);
            Controls.Add(dgvCajero);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(groupBox1);
            Name = "UCCajero";
            Size = new Size(1411, 1250);
            Load += UCCajero_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCajero).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox textCedula;
        private Label label7;
        private DataGridView dgvCajero;
        private DateTimePicker dtpNacimiento;
        private TextBox textNombre;
        private TextBox textApellido;
        private Button btnGuardar;
        private Label label2;
        private DateTimePicker dtpIngreso;
        private Button btnLimpiar;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox txtIdCajero;
        private GroupBox groupBox1;
        private Label label8;
    }
}
