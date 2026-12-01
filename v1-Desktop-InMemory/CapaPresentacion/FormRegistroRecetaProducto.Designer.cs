namespace CapaPresentacion
{
    partial class FormRegistroRecetaProducto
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            lblProducto = new Label();
            lblIngrediente = new Label();
            lblCantReque = new Label();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            cmbProducto = new ComboBox();
            cmbIngrediente = new ComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtCantidad = new TextBox();
            label2 = new Label();
            txtId = new TextBox();
            btnRegresar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(286, 44);
            label1.Name = "label1";
            label1.Size = new Size(655, 82);
            label1.TabIndex = 0;
            label1.Text = "Registro nueva receta";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 20F);
            lblProducto.Location = new Point(131, 352);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(228, 62);
            lblProducto.TabIndex = 1;
            lblProducto.Text = "Producto:";
            // 
            // lblIngrediente
            // 
            lblIngrediente.AutoSize = true;
            lblIngrediente.Font = new Font("Segoe UI", 20F);
            lblIngrediente.Location = new Point(131, 498);
            lblIngrediente.Name = "lblIngrediente";
            lblIngrediente.Size = new Size(278, 62);
            lblIngrediente.TabIndex = 2;
            lblIngrediente.Text = "Ingrediente:";
            // 
            // lblCantReque
            // 
            lblCantReque.AutoSize = true;
            lblCantReque.Font = new Font("Segoe UI", 20F);
            lblCantReque.Location = new Point(131, 632);
            lblCantReque.Name = "lblCantReque";
            lblCantReque.Size = new Size(448, 62);
            lblCantReque.TabIndex = 0;
            lblCantReque.Text = "Cantidad Requerida:";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 20F);
            btnLimpiar.ForeColor = SystemColors.Highlight;
            btnLimpiar.Location = new Point(118, 851);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(194, 72);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Blue;
            btnRegistrar.Location = new Point(446, 848);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(242, 75);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cmbProducto
            // 
            cmbProducto.Font = new Font("Segoe UI", 20F);
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(610, 344);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(312, 70);
            cmbProducto.TabIndex = 6;
            // 
            // cmbIngrediente
            // 
            cmbIngrediente.Font = new Font("Segoe UI", 20F);
            cmbIngrediente.FormattingEnabled = true;
            cmbIngrediente.Location = new Point(610, 490);
            cmbIngrediente.Name = "cmbIngrediente";
            cmbIngrediente.Size = new Size(312, 70);
            cmbIngrediente.TabIndex = 7;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(28, 28);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtCantidad
            // 
            txtCantidad.Font = new Font("Segoe UI", 20F);
            txtCantidad.Location = new Point(610, 624);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(312, 70);
            txtCantidad.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(131, 210);
            label2.Name = "label2";
            label2.Size = new Size(78, 62);
            label2.TabIndex = 10;
            label2.Text = "Id:";
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 20F);
            txtId.Location = new Point(619, 202);
            txtId.Name = "txtId";
            txtId.Size = new Size(297, 70);
            txtId.TabIndex = 11;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegresar.ForeColor = Color.Red;
            btnRegresar.Location = new Point(776, 848);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(263, 69);
            btnRegresar.TabIndex = 12;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormRegistroRecetaProducto
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(btnRegresar);
            Controls.Add(txtId);
            Controls.Add(label2);
            Controls.Add(txtCantidad);
            Controls.Add(cmbIngrediente);
            Controls.Add(cmbProducto);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblCantReque);
            Controls.Add(lblIngrediente);
            Controls.Add(lblProducto);
            Controls.Add(label1);
            Name = "FormRegistroRecetaProducto";
            Text = "FormRegistroRecetaProducto";
            Load += FormRegistroRecetaProducto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblProducto;
        private Label lblIngrediente;
        private Label lblCantReque;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private ComboBox cmbProducto;
        private ComboBox cmbIngrediente;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtCantidad;
        private Label label2;
        private TextBox txtId;
        private Button btnRegresar;
    }
}