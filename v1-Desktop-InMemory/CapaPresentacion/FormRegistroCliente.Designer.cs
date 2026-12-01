namespace CapaPresentacion
{
    partial class FormRegistroCliente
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
            lblId = new Label();
            lblCed = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            lblFechaNacimiento = new Label();
            lblFechaRegistro = new Label();
            lblTitulo = new Label();
            txtId = new TextBox();
            txtCedula = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtfNacimiento = new TextBox();
            txtfRegistro = new TextBox();
            btnLimpiar = new Button();
            btnRegistrarCliente = new Button();
            btnRegresar = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblId.Location = new Point(159, 203);
            lblId.Name = "lblId";
            lblId.Size = new Size(79, 65);
            lblId.TabIndex = 1;
            lblId.Text = "Id:";
            // 
            // lblCed
            // 
            lblCed.AutoSize = true;
            lblCed.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCed.Location = new Point(159, 331);
            lblCed.Name = "lblCed";
            lblCed.Size = new Size(184, 65);
            lblCed.TabIndex = 2;
            lblCed.Text = "Cédula:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = SystemColors.Control;
            lblNombre.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(159, 442);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(213, 65);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApellido.Location = new Point(159, 568);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(214, 65);
            lblApellido.TabIndex = 4;
            lblApellido.Text = "Apellido:";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Font = new Font("Segoe UI", 20F);
            lblFechaNacimiento.Location = new Point(159, 690);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(468, 62);
            lblFechaNacimiento.TabIndex = 5;
            lblFechaNacimiento.Text = "Fecha de nacimiento:";
            // 
            // lblFechaRegistro
            // 
            lblFechaRegistro.AutoSize = true;
            lblFechaRegistro.Font = new Font("Segoe UI", 20F);
            lblFechaRegistro.Location = new Point(159, 832);
            lblFechaRegistro.Name = "lblFechaRegistro";
            lblFechaRegistro.Size = new Size(397, 62);
            lblFechaRegistro.TabIndex = 6;
            lblFechaRegistro.Text = "Fecha de registro:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(346, 67);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(548, 65);
            lblTitulo.TabIndex = 7;
            lblTitulo.Text = "Registrar nuevo cliente";
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 20F);
            txtId.Location = new Point(658, 184);
            txtId.Name = "txtId";
            txtId.Size = new Size(368, 70);
            txtId.TabIndex = 8;
            // 
            // txtCedula
            // 
            txtCedula.Font = new Font("Segoe UI", 20F);
            txtCedula.Location = new Point(658, 315);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(368, 70);
            txtCedula.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 20F);
            txtNombre.Location = new Point(658, 442);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(368, 70);
            txtNombre.TabIndex = 10;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Segoe UI", 20F);
            txtApellido.Location = new Point(658, 563);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(368, 70);
            txtApellido.TabIndex = 11;
            // 
            // txtfNacimiento
            // 
            txtfNacimiento.Font = new Font("Segoe UI", 20F);
            txtfNacimiento.Location = new Point(658, 682);
            txtfNacimiento.Name = "txtfNacimiento";
            txtfNacimiento.Size = new Size(368, 70);
            txtfNacimiento.TabIndex = 12;
            // 
            // txtfRegistro
            // 
            txtfRegistro.Font = new Font("Segoe UI", 20F);
            txtfRegistro.Location = new Point(658, 824);
            txtfRegistro.Name = "txtfRegistro";
            txtfRegistro.Size = new Size(368, 70);
            txtfRegistro.TabIndex = 13;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 20F);
            btnLimpiar.ForeColor = SystemColors.MenuHighlight;
            btnLimpiar.Location = new Point(159, 965);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(213, 71);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrarCliente
            // 
            btnRegistrarCliente.Font = new Font("Segoe UI", 20F);
            btnRegistrarCliente.ForeColor = Color.Blue;
            btnRegistrarCliente.Location = new Point(500, 965);
            btnRegistrarCliente.Name = "btnRegistrarCliente";
            btnRegistrarCliente.Size = new Size(228, 71);
            btnRegistrarCliente.TabIndex = 15;
            btnRegistrarCliente.Text = "Registrar";
            btnRegistrarCliente.UseVisualStyleBackColor = true;
            btnRegistrarCliente.Click += btnRegistrarCliente_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI", 20F);
            btnRegresar.ForeColor = Color.Red;
            btnRegresar.Location = new Point(867, 955);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(241, 71);
            btnRegresar.TabIndex = 16;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 5F);
            label1.Location = new Point(171, 763);
            label1.Name = "label1";
            label1.Size = new Size(218, 15);
            label1.TabIndex = 17;
            label1.Text = "Formato: MM-DD-YYYY (ej: 12/24/2026)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 5F);
            label2.Location = new Point(171, 905);
            label2.Name = "label2";
            label2.Size = new Size(218, 15);
            label2.TabIndex = 18;
            label2.Text = "Formato: MM-DD-YYYY (ej: 12/24/2026)";
            // 
            // FormRegistroCliente
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRegresar);
            Controls.Add(btnRegistrarCliente);
            Controls.Add(btnLimpiar);
            Controls.Add(txtfRegistro);
            Controls.Add(txtfNacimiento);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCedula);
            Controls.Add(txtId);
            Controls.Add(lblTitulo);
            Controls.Add(lblFechaRegistro);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(lblCed);
            Controls.Add(lblId);
            Name = "FormRegistroCliente";
            Text = "FormRegistroCliente";
            Load += FormRegistroCliente_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblId;
        private Label lblCed;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblFechaNacimiento;
        private Label lblFechaRegistro;
        private Label lblTitulo;
        private TextBox txtId;
        private TextBox txtCedula;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtfNacimiento;
        private TextBox txtfRegistro;
        private Button btnLimpiar;
        private Button btnRegistrarCliente;
        private Button btnRegresar;
        private Label label1;
        private Label label2;
    }
}