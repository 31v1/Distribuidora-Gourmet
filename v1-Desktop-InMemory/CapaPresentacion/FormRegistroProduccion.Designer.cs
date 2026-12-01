namespace CapaPresentacion
{
    partial class FormRegistroProduccion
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
            lblProduccion = new Label();
            lblId = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            btnRegresar = new Button();
            txtId = new TextBox();
            cmbProducto = new ComboBox();
            txtCantProd = new TextBox();
            txtFechaProd = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblProduccion
            // 
            lblProduccion.AutoSize = true;
            lblProduccion.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProduccion.Location = new Point(295, 24);
            lblProduccion.Name = "lblProduccion";
            lblProduccion.Size = new Size(632, 65);
            lblProduccion.TabIndex = 0;
            lblProduccion.Text = "Registro nueva producción";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 20F);
            lblId.Location = new Point(63, 206);
            lblId.Name = "lblId";
            lblId.Size = new Size(78, 62);
            lblId.TabIndex = 1;
            lblId.Text = "Id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(69, 344);
            label2.Name = "label2";
            label2.Size = new Size(231, 65);
            label2.TabIndex = 2;
            label2.Text = "Producto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(69, 474);
            label3.Name = "label3";
            label3.Size = new Size(447, 62);
            label3.TabIndex = 3;
            label3.Text = "Cantidad Producida:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(69, 614);
            label4.Name = "label4";
            label4.Size = new Size(474, 62);
            label4.TabIndex = 4;
            label4.Text = "Fecha de producción:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = SystemColors.MenuHighlight;
            btnLimpiar.Location = new Point(143, 896);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(228, 80);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Blue;
            btnRegistrar.Location = new Point(455, 904);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(250, 72);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegresar.ForeColor = Color.Red;
            btnRegresar.Location = new Point(813, 904);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(239, 72);
            btnRegresar.TabIndex = 9;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 20F);
            txtId.Location = new Point(587, 188);
            txtId.Name = "txtId";
            txtId.Size = new Size(414, 70);
            txtId.TabIndex = 10;
            // 
            // cmbProducto
            // 
            cmbProducto.Font = new Font("Segoe UI", 20F);
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(587, 329);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(414, 70);
            cmbProducto.TabIndex = 11;
            // 
            // txtCantProd
            // 
            txtCantProd.Font = new Font("Segoe UI", 20F);
            txtCantProd.Location = new Point(587, 454);
            txtCantProd.Name = "txtCantProd";
            txtCantProd.Size = new Size(414, 70);
            txtCantProd.TabIndex = 12;
            // 
            // txtFechaProd
            // 
            txtFechaProd.Font = new Font("Segoe UI", 20F);
            txtFechaProd.Location = new Point(587, 597);
            txtFechaProd.Name = "txtFechaProd";
            txtFechaProd.Size = new Size(414, 70);
            txtFechaProd.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 5F);
            label1.Location = new Point(82, 685);
            label1.Name = "label1";
            label1.Size = new Size(218, 15);
            label1.TabIndex = 14;
            label1.Text = "Formato: MM-DD-YYYY (ej: 12/24/2026)";
            // 
            // FormRegistroProduccion
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(label1);
            Controls.Add(txtFechaProd);
            Controls.Add(txtCantProd);
            Controls.Add(cmbProducto);
            Controls.Add(txtId);
            Controls.Add(btnRegresar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblId);
            Controls.Add(lblProduccion);
            Name = "FormRegistroProduccion";
            Text = "FormRegistroProduccion";
            Load += FormRegistroProduccion_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProduccion;
        private Label lblId;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private Button btnRegresar;
        private TextBox txtId;
        private ComboBox cmbProducto;
        private TextBox txtCantProd;
        private TextBox txtFechaProd;
        private Label label1;
    }
}