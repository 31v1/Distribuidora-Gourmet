namespace CapaPresentacion
{
    partial class FormRegistroVenta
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            btnRegresar = new Button();
            cmbCliente = new ComboBox();
            cmbCajero = new ComboBox();
            cmbProduccion = new ComboBox();
            txtId = new TextBox();
            txtCantidad = new TextBox();
            txtFecha = new TextBox();
            label8 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(362, 54);
            label1.Name = "label1";
            label1.Size = new Size(503, 65);
            label1.TabIndex = 0;
            label1.Text = "Registro nueva venta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(134, 209);
            label2.Name = "label2";
            label2.Size = new Size(78, 62);
            label2.TabIndex = 1;
            label2.Text = "Id:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(134, 335);
            label3.Name = "label3";
            label3.Size = new Size(181, 62);
            label3.TabIndex = 2;
            label3.Text = "Cliente:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(145, 456);
            label4.Name = "label4";
            label4.Size = new Size(170, 62);
            label4.TabIndex = 3;
            label4.Text = "Cajero:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20F);
            label5.Location = new Point(145, 586);
            label5.Name = "label5";
            label5.Size = new Size(272, 62);
            label5.TabIndex = 4;
            label5.Text = "Producción:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20F);
            label6.Location = new Point(145, 702);
            label6.Name = "label6";
            label6.Size = new Size(224, 62);
            label6.TabIndex = 5;
            label6.Text = "Cantidad:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 20F);
            label7.Location = new Point(145, 835);
            label7.Name = "label7";
            label7.Size = new Size(352, 62);
            label7.TabIndex = 6;
            label7.Text = "Fecha de venta:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = SystemColors.Highlight;
            btnLimpiar.Location = new Point(176, 963);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(209, 78);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Blue;
            btnRegistrar.Location = new Point(491, 963);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(249, 75);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI", 20F);
            btnRegresar.ForeColor = Color.Red;
            btnRegresar.Location = new Point(820, 960);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(222, 78);
            btnRegresar.TabIndex = 9;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Segoe UI", 20F);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(531, 315);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(411, 70);
            cmbCliente.TabIndex = 10;
            // 
            // cmbCajero
            // 
            cmbCajero.Font = new Font("Segoe UI", 20F);
            cmbCajero.FormattingEnabled = true;
            cmbCajero.Location = new Point(531, 448);
            cmbCajero.Name = "cmbCajero";
            cmbCajero.Size = new Size(411, 70);
            cmbCajero.TabIndex = 11;
            // 
            // cmbProduccion
            // 
            cmbProduccion.Font = new Font("Segoe UI", 20F);
            cmbProduccion.FormattingEnabled = true;
            cmbProduccion.Location = new Point(531, 569);
            cmbProduccion.Name = "cmbProduccion";
            cmbProduccion.Size = new Size(411, 70);
            cmbProduccion.TabIndex = 12;
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 20F);
            txtId.Location = new Point(527, 201);
            txtId.Name = "txtId";
            txtId.Size = new Size(415, 70);
            txtId.TabIndex = 13;
            // 
            // txtCantidad
            // 
            txtCantidad.Font = new Font("Segoe UI", 20F);
            txtCantidad.Location = new Point(531, 684);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(411, 70);
            txtCantidad.TabIndex = 14;
            // 
            // txtFecha
            // 
            txtFecha.Font = new Font("Segoe UI", 20F);
            txtFecha.Location = new Point(527, 816);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(415, 70);
            txtFecha.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 5F);
            label8.Location = new Point(151, 897);
            label8.Name = "label8";
            label8.Size = new Size(218, 15);
            label8.TabIndex = 16;
            label8.Text = "Formato: MM-DD-YYYY (ej: 12/24/2026)";
            // 
            // FormRegistroVenta
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(label8);
            Controls.Add(txtFecha);
            Controls.Add(txtCantidad);
            Controls.Add(txtId);
            Controls.Add(cmbProduccion);
            Controls.Add(cmbCajero);
            Controls.Add(cmbCliente);
            Controls.Add(btnRegresar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormRegistroVenta";
            Text = "FormRegistroVenta";
            Load += FormRegistroVenta_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private Button btnRegresar;
        private ComboBox cmbCliente;
        private ComboBox cmbCajero;
        private ComboBox cmbProduccion;
        private TextBox txtId;
        private TextBox txtCantidad;
        private TextBox txtFecha;
        private Label label8;
    }
}