namespace ServidorGourmet
{
    partial class UCCliente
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
            dgvClientes = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtIdCliente = new TextBox();
            btnGuardar = new Button();
            label2 = new Label();
            btnLimpiar = new Button();
            groupBox1 = new GroupBox();
            dtpRegistro = new DateTimePicker();
            dtpNacimiento = new DateTimePicker();
            textNombre = new TextBox();
            textApellido = new TextBox();
            textCedula = new TextBox();
            label7 = new Label();
            label1 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToOrderColumns = true;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(38, 767);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 72;
            dgvClientes.Size = new Size(1261, 460);
            dgvClientes.TabIndex = 0;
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
            // txtIdCliente
            // 
            txtIdCliente.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdCliente.Location = new Point(279, 49);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(359, 42);
            txtIdCliente.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(53, 617);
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
            label2.Location = new Point(27, 12);
            label2.Name = "label2";
            label2.Size = new Size(347, 59);
            label2.TabIndex = 48;
            label2.Text = "Registrar cliente";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(229, 617);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(145, 54);
            btnLimpiar.TabIndex = 51;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpRegistro);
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
            groupBox1.Controls.Add(txtIdCliente);
            groupBox1.Font = new Font("Calibri", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(38, 97);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 468);
            groupBox1.TabIndex = 49;
            groupBox1.TabStop = false;
            groupBox1.Text = "🌿Datos del cliente";
            // 
            // dtpRegistro
            // 
            dtpRegistro.Location = new Point(279, 383);
            dtpRegistro.Name = "dtpRegistro";
            dtpRegistro.Size = new Size(361, 39);
            dtpRegistro.TabIndex = 20;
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
            label7.Size = new Size(208, 33);
            label7.TabIndex = 15;
            label7.Text = "Fecha de registro:";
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
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(38, 705);
            label8.Name = "label8";
            label8.Size = new Size(625, 59);
            label8.TabIndex = 52;
            label8.Text = "Listado de clientes registrados";
            // 
            // UCCliente
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label8);
            Controls.Add(dgvClientes);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(groupBox1);
            Name = "UCCliente";
            Size = new Size(1411, 1250);
            Load += UCCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox txtIdCliente;
        private Button btnGuardar;
        private Label label2;
        private Button btnLimpiar;
        private GroupBox groupBox1;
        private DateTimePicker dtpRegistro;
        private DateTimePicker dtpNacimiento;
        private TextBox textNombre;
        private TextBox textApellido;
        private TextBox textCedula;
        private Label label7;
        private Label label1;
        private Label label8;
    }
}
