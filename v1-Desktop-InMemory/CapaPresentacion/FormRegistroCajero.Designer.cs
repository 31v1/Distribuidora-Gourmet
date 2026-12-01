namespace CapaPresentacion
{
    partial class FormRegistroCajero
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
            lbl = new Label();
            lblIdentificacion = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            lblfn = new Label();
            lblRegistroCajero = new Label();
            lblFechaIngreso = new Label();
            txtId = new TextBox();
            txtCedula = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtFN = new TextBox();
            txtFI = new TextBox();
            btnLimpiar = new Button();
            btnRegistrarCajero = new Button();
            btnRegresar = new Button();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl.Location = new Point(116, 183);
            lbl.Name = "lbl";
            lbl.Size = new Size(79, 65);
            lbl.TabIndex = 1;
            lbl.Text = "Id:";
            // 
            // lblIdentificacion
            // 
            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdentificacion.Location = new Point(116, 313);
            lblIdentificacion.Name = "lblIdentificacion";
            lblIdentificacion.Size = new Size(321, 65);
            lblIdentificacion.TabIndex = 2;
            lblIdentificacion.Text = "Identificacion:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(116, 417);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(213, 65);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApellido.Location = new Point(116, 523);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(214, 65);
            lblApellido.TabIndex = 4;
            lblApellido.Text = "Apellido:";
            // 
            // lblfn
            // 
            lblfn.AutoSize = true;
            lblfn.Font = new Font("Segoe UI", 20F);
            lblfn.Location = new Point(116, 659);
            lblfn.Name = "lblfn";
            lblfn.Size = new Size(468, 62);
            lblfn.TabIndex = 5;
            lblfn.Text = "Fecha de nacimiento:";
            // 
            // lblRegistroCajero
            // 
            lblRegistroCajero.AutoSize = true;
            lblRegistroCajero.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegistroCajero.Location = new Point(334, 62);
            lblRegistroCajero.Name = "lblRegistroCajero";
            lblRegistroCajero.Size = new Size(518, 65);
            lblRegistroCajero.TabIndex = 6;
            lblRegistroCajero.Text = "Registro nuevo cajero";
            // 
            // lblFechaIngreso
            // 
            lblFechaIngreso.AutoSize = true;
            lblFechaIngreso.Font = new Font("Segoe UI", 20F);
            lblFechaIngreso.Location = new Point(116, 786);
            lblFechaIngreso.Name = "lblFechaIngreso";
            lblFechaIngreso.Size = new Size(392, 62);
            lblFechaIngreso.TabIndex = 7;
            lblFechaIngreso.Text = "Fecha de ingreso:";
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 20F);
            txtId.Location = new Point(615, 178);
            txtId.Name = "txtId";
            txtId.Size = new Size(395, 70);
            txtId.TabIndex = 8;
            // 
            // txtCedula
            // 
            txtCedula.Font = new Font("Segoe UI", 20F);
            txtCedula.Location = new Point(615, 295);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(395, 70);
            txtCedula.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 20F);
            txtNombre.Location = new Point(615, 402);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(395, 70);
            txtNombre.TabIndex = 10;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Segoe UI", 20F);
            txtApellido.Location = new Point(615, 509);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(395, 70);
            txtApellido.TabIndex = 11;
            // 
            // txtFN
            // 
            txtFN.Font = new Font("Segoe UI", 20F);
            txtFN.Location = new Point(615, 656);
            txtFN.Name = "txtFN";
            txtFN.Size = new Size(395, 70);
            txtFN.TabIndex = 12;
            // 
            // txtFI
            // 
            txtFI.Font = new Font("Segoe UI", 20F);
            txtFI.Location = new Point(615, 786);
            txtFI.Name = "txtFI";
            txtFI.Size = new Size(395, 70);
            txtFI.TabIndex = 13;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 20F);
            btnLimpiar.ForeColor = SystemColors.Highlight;
            btnLimpiar.Location = new Point(151, 944);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(201, 85);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrarCajero
            // 
            btnRegistrarCajero.Font = new Font("Segoe UI", 20F);
            btnRegistrarCajero.ForeColor = Color.Blue;
            btnRegistrarCajero.Location = new Point(477, 944);
            btnRegistrarCajero.Name = "btnRegistrarCajero";
            btnRegistrarCajero.Size = new Size(236, 85);
            btnRegistrarCajero.TabIndex = 15;
            btnRegistrarCajero.Text = "Registrar";
            btnRegistrarCajero.UseVisualStyleBackColor = true;
            btnRegistrarCajero.Click += btnRegistrarCajero_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI", 20F);
            btnRegresar.ForeColor = Color.Red;
            btnRegresar.Location = new Point(830, 944);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(216, 76);
            btnRegresar.TabIndex = 16;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 5F);
            label2.Location = new Point(135, 721);
            label2.Name = "label2";
            label2.Size = new Size(218, 15);
            label2.TabIndex = 17;
            label2.Text = "Formato: MM-DD-YYYY (ej: 12/24/2026)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 5F);
            label3.Location = new Point(138, 857);
            label3.Name = "label3";
            label3.Size = new Size(218, 15);
            label3.TabIndex = 18;
            label3.Text = "Formato: MM-DD-YYYY (ej: 12/24/2026)";
            // 
            // FormRegistroCajero
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnRegresar);
            Controls.Add(btnRegistrarCajero);
            Controls.Add(btnLimpiar);
            Controls.Add(txtFI);
            Controls.Add(txtFN);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCedula);
            Controls.Add(txtId);
            Controls.Add(lblFechaIngreso);
            Controls.Add(lblRegistroCajero);
            Controls.Add(lblfn);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(lblIdentificacion);
            Controls.Add(lbl);
            Name = "FormRegistroCajero";
            Text = "FormRegistroCajero";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lbl;
        private Label lblIdentificacion;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblfn;
        private Label lblRegistroCajero;
        private Label lblFechaIngreso;
        private TextBox txtId;
        private TextBox txtCedula;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtFN;
        private TextBox txtFI;
        private Button btnLimpiar;
        private Button btnRegistrarCajero;
        private Button btnRegresar;
        private Label label2;
        private Label label3;
    }
}