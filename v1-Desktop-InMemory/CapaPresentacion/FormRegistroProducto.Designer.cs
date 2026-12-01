namespace CapaPresentacion
{
    partial class FormRegistroProducto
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
            lblProductos = new Label();
            lblId = new Label();
            lblNombre = new Label();
            lblCategoria = new Label();
            lblPrecioVenta = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtIdProducto = new TextBox();
            txtNombreProducto = new TextBox();
            txtCategoria = new TextBox();
            txtPrecioVenta = new TextBox();
            btnLimpiar = new Button();
            btnRegistrarProducto = new Button();
            btnRegresarProductos = new Button();
            SuspendLayout();
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductos.Location = new Point(303, 61);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(565, 65);
            lblProductos.TabIndex = 0;
            lblProductos.Text = "Registrar nuevo producto";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 20F);
            lblId.Location = new Point(168, 237);
            lblId.Name = "lblId";
            lblId.Size = new Size(78, 62);
            lblId.TabIndex = 1;
            lblId.Text = "Id:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 20F);
            lblNombre.Location = new Point(168, 400);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(209, 62);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 20F);
            lblCategoria.Location = new Point(168, 561);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(238, 62);
            lblCategoria.TabIndex = 3;
            lblCategoria.Text = "Categoria:";
            // 
            // lblPrecioVenta
            // 
            lblPrecioVenta.AutoSize = true;
            lblPrecioVenta.Font = new Font("Segoe UI", 20F);
            lblPrecioVenta.Location = new Point(168, 741);
            lblPrecioVenta.Name = "lblPrecioVenta";
            lblPrecioVenta.Size = new Size(359, 62);
            lblPrecioVenta.TabIndex = 4;
            lblPrecioVenta.Text = "Precio de venta:";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(28, 28);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtIdProducto
            // 
            txtIdProducto.Font = new Font("Segoe UI", 20F);
            txtIdProducto.Location = new Point(573, 229);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.Size = new Size(317, 70);
            txtIdProducto.TabIndex = 6;
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.Font = new Font("Segoe UI", 20F);
            txtNombreProducto.Location = new Point(573, 392);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.Size = new Size(317, 70);
            txtNombreProducto.TabIndex = 7;
            // 
            // txtCategoria
            // 
            txtCategoria.Font = new Font("Segoe UI", 20F);
            txtCategoria.Location = new Point(573, 561);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(317, 70);
            txtCategoria.TabIndex = 8;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Font = new Font("Segoe UI", 20F);
            txtPrecioVenta.Location = new Point(573, 733);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new Size(317, 70);
            txtPrecioVenta.TabIndex = 9;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 20F);
            btnLimpiar.ForeColor = SystemColors.Highlight;
            btnLimpiar.Location = new Point(186, 954);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(191, 84);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrarProducto
            // 
            btnRegistrarProducto.Font = new Font("Segoe UI", 20F);
            btnRegistrarProducto.ForeColor = Color.Blue;
            btnRegistrarProducto.Location = new Point(472, 954);
            btnRegistrarProducto.Name = "btnRegistrarProducto";
            btnRegistrarProducto.Size = new Size(238, 84);
            btnRegistrarProducto.TabIndex = 11;
            btnRegistrarProducto.Text = "Registrar";
            btnRegistrarProducto.UseVisualStyleBackColor = true;
            btnRegistrarProducto.Click += btnRegistrarProducto_Click;
            // 
            // btnRegresarProductos
            // 
            btnRegresarProductos.Font = new Font("Segoe UI", 20F);
            btnRegresarProductos.ForeColor = Color.Red;
            btnRegresarProductos.Location = new Point(797, 964);
            btnRegresarProductos.Name = "btnRegresarProductos";
            btnRegresarProductos.Size = new Size(255, 74);
            btnRegresarProductos.TabIndex = 12;
            btnRegresarProductos.Text = "Regresar";
            btnRegresarProductos.UseVisualStyleBackColor = true;
            btnRegresarProductos.Click += btnRegresarProductos_Click;
            // 
            // FormRegistroProducto
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(btnRegresarProductos);
            Controls.Add(btnRegistrarProducto);
            Controls.Add(btnLimpiar);
            Controls.Add(txtPrecioVenta);
            Controls.Add(txtCategoria);
            Controls.Add(txtNombreProducto);
            Controls.Add(txtIdProducto);
            Controls.Add(lblPrecioVenta);
            Controls.Add(lblCategoria);
            Controls.Add(lblNombre);
            Controls.Add(lblId);
            Controls.Add(lblProductos);
            Name = "FormRegistroProducto";
            Text = "FormRegistroProducto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProductos;
        private Label lblId;
        private Label lblNombre;
        private Label lblCategoria;
        private Label lblPrecioVenta;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtIdProducto;
        private TextBox txtNombreProducto;
        private TextBox txtCategoria;
        private TextBox txtPrecioVenta;
        private Button btnLimpiar;
        private Button btnRegistrarProducto;
        private Button btnRegresarProductos;
    }
}