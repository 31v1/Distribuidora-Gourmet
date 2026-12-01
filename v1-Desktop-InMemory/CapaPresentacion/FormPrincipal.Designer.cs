namespace CapaPresentacion
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CuadroControlForm = new TabControl();
            Ingredientes = new TabPage();
            btnSalir = new Button();
            btnRegistrarNuevo = new Button();
            btnConsultarIngredientes = new Button();
            dgvIngredientes = new DataGridView();
            Productos = new TabPage();
            btnConsultarProductos = new Button();
            dgvProductos = new DataGridView();
            btnRegistrarProducto = new Button();
            Cajeros = new TabPage();
            btnRegistrarCajero = new Button();
            btnConsultaCajero = new Button();
            dgvCajeros = new DataGridView();
            Clientes = new TabPage();
            btnConsultarClientes = new Button();
            dgvClientes = new DataGridView();
            btnRegistrarCliente = new Button();
            RecetaProducto = new TabPage();
            btnRecetaNueva = new Button();
            dgvRecetaP = new DataGridView();
            btnConsultaRecetaP = new Button();
            Produccion = new TabPage();
            btnRegistrarProduccion = new Button();
            dgvProducciones = new DataGridView();
            btnConsultarProducciones = new Button();
            Venta = new TabPage();
            btnRegistrarVenta = new Button();
            btnConsultarVenta = new Button();
            dgvVentas = new DataGridView();
            CuadroControlForm.SuspendLayout();
            Ingredientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngredientes).BeginInit();
            Productos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            Cajeros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCajeros).BeginInit();
            Clientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            RecetaProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecetaP).BeginInit();
            Produccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducciones).BeginInit();
            Venta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // CuadroControlForm
            // 
            CuadroControlForm.Controls.Add(Ingredientes);
            CuadroControlForm.Controls.Add(Productos);
            CuadroControlForm.Controls.Add(Cajeros);
            CuadroControlForm.Controls.Add(Clientes);
            CuadroControlForm.Controls.Add(RecetaProducto);
            CuadroControlForm.Controls.Add(Produccion);
            CuadroControlForm.Controls.Add(Venta);
            CuadroControlForm.Location = new Point(3, 3);
            CuadroControlForm.Name = "CuadroControlForm";
            CuadroControlForm.SelectedIndex = 0;
            CuadroControlForm.Size = new Size(1239, 999);
            CuadroControlForm.TabIndex = 0;
            // 
            // Ingredientes
            // 
            Ingredientes.Controls.Add(btnSalir);
            Ingredientes.Controls.Add(btnRegistrarNuevo);
            Ingredientes.Controls.Add(btnConsultarIngredientes);
            Ingredientes.Controls.Add(dgvIngredientes);
            Ingredientes.Location = new Point(4, 39);
            Ingredientes.Name = "Ingredientes";
            Ingredientes.Padding = new Padding(3);
            Ingredientes.Size = new Size(1231, 956);
            Ingredientes.TabIndex = 0;
            Ingredientes.Text = "Ingredientes";
            Ingredientes.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 15.000001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.Red;
            btnSalir.Location = new Point(367, 813);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(486, 61);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Regresar al menú principal";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnRegistrarNuevo
            // 
            btnRegistrarNuevo.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarNuevo.Location = new Point(6, 585);
            btnRegistrarNuevo.Name = "btnRegistrarNuevo";
            btnRegistrarNuevo.Size = new Size(683, 71);
            btnRegistrarNuevo.TabIndex = 2;
            btnRegistrarNuevo.Text = "Registrar nuevo ingrediente";
            btnRegistrarNuevo.UseVisualStyleBackColor = true;
            btnRegistrarNuevo.Click += btnRegistrarNuevo_Click;
            // 
            // btnConsultarIngredientes
            // 
            btnConsultarIngredientes.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultarIngredientes.ForeColor = SystemColors.ControlText;
            btnConsultarIngredientes.Location = new Point(6, 17);
            btnConsultarIngredientes.Name = "btnConsultarIngredientes";
            btnConsultarIngredientes.Size = new Size(548, 78);
            btnConsultarIngredientes.TabIndex = 1;
            btnConsultarIngredientes.Text = "Consultar ingredientes registrados";
            btnConsultarIngredientes.UseVisualStyleBackColor = true;
            btnConsultarIngredientes.Click += btnConsultarIngredientes_Click;
            // 
            // dgvIngredientes
            // 
            dgvIngredientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngredientes.Location = new Point(6, 111);
            dgvIngredientes.Name = "dgvIngredientes";
            dgvIngredientes.RowHeadersWidth = 72;
            dgvIngredientes.Size = new Size(1214, 438);
            dgvIngredientes.TabIndex = 0;
            // 
            // Productos
            // 
            Productos.Controls.Add(btnConsultarProductos);
            Productos.Controls.Add(dgvProductos);
            Productos.Controls.Add(btnRegistrarProducto);
            Productos.Location = new Point(4, 39);
            Productos.Name = "Productos";
            Productos.Padding = new Padding(3);
            Productos.Size = new Size(1231, 956);
            Productos.TabIndex = 1;
            Productos.Text = "Productos";
            Productos.UseVisualStyleBackColor = true;
            // 
            // btnConsultarProductos
            // 
            btnConsultarProductos.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultarProductos.Location = new Point(19, 37);
            btnConsultarProductos.Name = "btnConsultarProductos";
            btnConsultarProductos.Size = new Size(501, 68);
            btnConsultarProductos.TabIndex = 3;
            btnConsultarProductos.Text = "Consultar productos";
            btnConsultarProductos.UseVisualStyleBackColor = true;
            btnConsultarProductos.Click += btnConsultarProductos_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(19, 133);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 72;
            dgvProductos.Size = new Size(1197, 427);
            dgvProductos.TabIndex = 2;
            // 
            // btnRegistrarProducto
            // 
            btnRegistrarProducto.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarProducto.Location = new Point(19, 626);
            btnRegistrarProducto.Name = "btnRegistrarProducto";
            btnRegistrarProducto.Size = new Size(631, 74);
            btnRegistrarProducto.TabIndex = 1;
            btnRegistrarProducto.Text = "Registrar nuevo producto";
            btnRegistrarProducto.UseVisualStyleBackColor = true;
            btnRegistrarProducto.Click += btnRegistrarProducto_Click;
            // 
            // Cajeros
            // 
            Cajeros.Controls.Add(btnRegistrarCajero);
            Cajeros.Controls.Add(btnConsultaCajero);
            Cajeros.Controls.Add(dgvCajeros);
            Cajeros.Location = new Point(4, 39);
            Cajeros.Name = "Cajeros";
            Cajeros.Padding = new Padding(3);
            Cajeros.Size = new Size(1231, 956);
            Cajeros.TabIndex = 2;
            Cajeros.Text = "Cajeros";
            Cajeros.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarCajero
            // 
            btnRegistrarCajero.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarCajero.Location = new Point(22, 571);
            btnRegistrarCajero.Name = "btnRegistrarCajero";
            btnRegistrarCajero.Size = new Size(542, 82);
            btnRegistrarCajero.TabIndex = 9;
            btnRegistrarCajero.Text = "Registrar nuevo cajero";
            btnRegistrarCajero.UseVisualStyleBackColor = true;
            btnRegistrarCajero.Click += btnRegistrarCajero_Click;
            // 
            // btnConsultaCajero
            // 
            btnConsultaCajero.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultaCajero.Location = new Point(22, 26);
            btnConsultaCajero.Name = "btnConsultaCajero";
            btnConsultaCajero.Size = new Size(408, 70);
            btnConsultaCajero.TabIndex = 8;
            btnConsultaCajero.Text = "Consulta cajeros";
            btnConsultaCajero.UseVisualStyleBackColor = true;
            btnConsultaCajero.Click += btnConsultaCajero_Click;
            // 
            // dgvCajeros
            // 
            dgvCajeros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCajeros.Location = new Point(22, 122);
            dgvCajeros.Name = "dgvCajeros";
            dgvCajeros.RowHeadersWidth = 72;
            dgvCajeros.Size = new Size(1186, 380);
            dgvCajeros.TabIndex = 7;
            // 
            // Clientes
            // 
            Clientes.Controls.Add(btnConsultarClientes);
            Clientes.Controls.Add(dgvClientes);
            Clientes.Controls.Add(btnRegistrarCliente);
            Clientes.Location = new Point(4, 39);
            Clientes.Name = "Clientes";
            Clientes.Padding = new Padding(3);
            Clientes.Size = new Size(1231, 956);
            Clientes.TabIndex = 3;
            Clientes.Text = "Clientes";
            Clientes.UseVisualStyleBackColor = true;
            // 
            // btnConsultarClientes
            // 
            btnConsultarClientes.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultarClientes.Location = new Point(36, 32);
            btnConsultarClientes.Name = "btnConsultarClientes";
            btnConsultarClientes.Size = new Size(447, 77);
            btnConsultarClientes.TabIndex = 3;
            btnConsultarClientes.Text = "Consultar clientes";
            btnConsultarClientes.UseVisualStyleBackColor = true;
            btnConsultarClientes.Click += btnConsultarClientes_Click_1;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(36, 149);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 72;
            dgvClientes.Size = new Size(1175, 353);
            dgvClientes.TabIndex = 2;
            // 
            // btnRegistrarCliente
            // 
            btnRegistrarCliente.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarCliente.Location = new Point(36, 663);
            btnRegistrarCliente.Name = "btnRegistrarCliente";
            btnRegistrarCliente.Size = new Size(557, 76);
            btnRegistrarCliente.TabIndex = 1;
            btnRegistrarCliente.Text = "Registrar nuevo cliente";
            btnRegistrarCliente.UseVisualStyleBackColor = true;
            btnRegistrarCliente.Click += btnRegistrarCliente_Click;
            // 
            // RecetaProducto
            // 
            RecetaProducto.Controls.Add(btnRecetaNueva);
            RecetaProducto.Controls.Add(dgvRecetaP);
            RecetaProducto.Controls.Add(btnConsultaRecetaP);
            RecetaProducto.Location = new Point(4, 39);
            RecetaProducto.Name = "RecetaProducto";
            RecetaProducto.Padding = new Padding(3);
            RecetaProducto.Size = new Size(1231, 956);
            RecetaProducto.TabIndex = 4;
            RecetaProducto.Text = "Recetas";
            RecetaProducto.UseVisualStyleBackColor = true;
            // 
            // btnRecetaNueva
            // 
            btnRecetaNueva.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecetaNueva.Location = new Point(27, 590);
            btnRecetaNueva.Name = "btnRecetaNueva";
            btnRecetaNueva.Size = new Size(766, 77);
            btnRecetaNueva.TabIndex = 5;
            btnRecetaNueva.Text = "Registrar nueva receta producto";
            btnRecetaNueva.UseVisualStyleBackColor = true;
            btnRecetaNueva.Click += btnRecetaNueva_Click;
            // 
            // dgvRecetaP
            // 
            dgvRecetaP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecetaP.Location = new Point(27, 128);
            dgvRecetaP.Name = "dgvRecetaP";
            dgvRecetaP.RowHeadersWidth = 72;
            dgvRecetaP.Size = new Size(1182, 394);
            dgvRecetaP.TabIndex = 2;
            // 
            // btnConsultaRecetaP
            // 
            btnConsultaRecetaP.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultaRecetaP.Location = new Point(27, 40);
            btnConsultaRecetaP.Name = "btnConsultaRecetaP";
            btnConsultaRecetaP.Size = new Size(717, 68);
            btnConsultaRecetaP.TabIndex = 1;
            btnConsultaRecetaP.Text = "Consultar Receta de Producto";
            btnConsultaRecetaP.UseVisualStyleBackColor = true;
            btnConsultaRecetaP.Click += btnConsultaRecetaP_Click;
            // 
            // Produccion
            // 
            Produccion.Controls.Add(btnRegistrarProduccion);
            Produccion.Controls.Add(dgvProducciones);
            Produccion.Controls.Add(btnConsultarProducciones);
            Produccion.Location = new Point(4, 39);
            Produccion.Name = "Produccion";
            Produccion.Padding = new Padding(3);
            Produccion.Size = new Size(1231, 956);
            Produccion.TabIndex = 5;
            Produccion.Text = "Producciones";
            Produccion.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarProduccion
            // 
            btnRegistrarProduccion.Font = new Font("Segoe UI Black", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarProduccion.Location = new Point(53, 682);
            btnRegistrarProduccion.Name = "btnRegistrarProduccion";
            btnRegistrarProduccion.Size = new Size(708, 90);
            btnRegistrarProduccion.TabIndex = 3;
            btnRegistrarProduccion.Text = "Registrar nueva producción";
            btnRegistrarProduccion.UseVisualStyleBackColor = true;
            btnRegistrarProduccion.Click += btnRegistrarProduccion_Click;
            // 
            // dgvProducciones
            // 
            dgvProducciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducciones.Location = new Point(53, 162);
            dgvProducciones.Name = "dgvProducciones";
            dgvProducciones.RowHeadersWidth = 72;
            dgvProducciones.Size = new Size(1147, 401);
            dgvProducciones.TabIndex = 2;
            // 
            // btnConsultarProducciones
            // 
            btnConsultarProducciones.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultarProducciones.Location = new Point(53, 53);
            btnConsultarProducciones.Name = "btnConsultarProducciones";
            btnConsultarProducciones.Size = new Size(570, 78);
            btnConsultarProducciones.TabIndex = 1;
            btnConsultarProducciones.Text = "Consultar producciones";
            btnConsultarProducciones.UseVisualStyleBackColor = true;
            btnConsultarProducciones.Click += btnConsultarProducciones_Click;
            // 
            // Venta
            // 
            Venta.Controls.Add(btnRegistrarVenta);
            Venta.Controls.Add(btnConsultarVenta);
            Venta.Controls.Add(dgvVentas);
            Venta.Location = new Point(4, 39);
            Venta.Name = "Venta";
            Venta.Padding = new Padding(3);
            Venta.Size = new Size(1231, 956);
            Venta.TabIndex = 6;
            Venta.Text = "Ventas";
            Venta.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarVenta
            // 
            btnRegistrarVenta.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarVenta.Location = new Point(17, 648);
            btnRegistrarVenta.Name = "btnRegistrarVenta";
            btnRegistrarVenta.Size = new Size(533, 68);
            btnRegistrarVenta.TabIndex = 2;
            btnRegistrarVenta.Text = "Registrar nueva venta";
            btnRegistrarVenta.UseVisualStyleBackColor = true;
            btnRegistrarVenta.Click += btnRegistrarVenta_Click;
            // 
            // btnConsultarVenta
            // 
            btnConsultarVenta.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultarVenta.Location = new Point(17, 42);
            btnConsultarVenta.Name = "btnConsultarVenta";
            btnConsultarVenta.Size = new Size(434, 65);
            btnConsultarVenta.TabIndex = 1;
            btnConsultarVenta.Text = "Consultar Ventas";
            btnConsultarVenta.UseVisualStyleBackColor = true;
            btnConsultarVenta.Click += btnConsultarVenta_Click;
            // 
            // dgvVentas
            // 
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(5, 137);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersWidth = 72;
            dgvVentas.Size = new Size(1220, 436);
            dgvVentas.TabIndex = 0;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1245, 1007);
            Controls.Add(CuadroControlForm);
            Name = "FormPrincipal";
            Text = "Sistema Distribuidora Gourmet";
            CuadroControlForm.ResumeLayout(false);
            Ingredientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIngredientes).EndInit();
            Productos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            Cajeros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCajeros).EndInit();
            Clientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            RecetaProducto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecetaP).EndInit();
            Produccion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducciones).EndInit();
            Venta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl CuadroControlForm;
        private TabPage Ingredientes;
        private DataGridView dgvIngredientes;
        private TabPage Productos;
        private Button btnConsultarIngredientes;
        private Button btnRegistrarNuevo;
        private Button btnSalir;
        private Button btnRegistrarProducto;
        private DataGridView dgvProductos;
        private TabPage Clientes;
        private TabPage RecetaProducto;
        private TabPage Produccion;
        private Button btnConsultarProductos;
        private TabPage Cajeros;
        private Button btnRegistrarCajero;
        private Button btnConsultaCajero;
        private DataGridView dgvCajeros;
        private Button btnRegistrarCliente;
        private DataGridView dgvClientes;
        private Button btnConsultarClientes;
        private Button btnRecetaNueva;
        private DataGridView dgvRecetaP;
        private Button btnConsultaRecetaP;
        private TabPage Venta;
        private DataGridView dgvProducciones;
        private Button btnConsultarProducciones;
        private Button btnRegistrarProduccion;
        private Button btnRegistrarVenta;
        private Button btnConsultarVenta;
        private DataGridView dgvVentas;
    }
}
