/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using System.Data;

namespace CapaPresentacion
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        //ObtenerTodos() trae todos los ingredientes del arreglo
        //dgvIngredientes.DataSource = ingredientes, llena la tabla automáticamente
        //try-catch atrapa excepciones (ej: no hay ingredientes)
        private void btnConsultarIngredientes_Click(object sender, EventArgs e)
        {
            try
            {
                Ingrediente[] ingredientes = IngredienteDatos.ObtenerTodos();
                dgvIngredientes.DataSource = ingredientes;

                dgvIngredientes.Columns["IdIngrediente"].HeaderText = "Id";
                dgvIngredientes.Columns["NombreIngrediente"].HeaderText = "Nombre";
                dgvIngredientes.Columns["UnidadDeMedida"].HeaderText = "Unidad de medida";
                dgvIngredientes.Columns["ExistenciaActual"].HeaderText = "Existencia Actual";
                dgvIngredientes.Columns["CostoUnitario"].HeaderText = "Costo Unitario";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnRegistrarNuevo_Click(object sender, EventArgs e)
        {
            FormRegistroIngrediente formRegistroIngrediente = new FormRegistroIngrediente();
            formRegistroIngrediente.ShowDialog();

            //Se refresca la consulta despues de cerrar el formulario
            btnConsultarIngredientes_Click(null, null);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            FormDistribuidoraGourmet formInicial = new FormDistribuidoraGourmet();
            formInicial.Show();
            this.Close();
        }


        //NO BORRAR
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarProducto_Click(object sender, EventArgs e)
        {
            FormRegistroProducto formRegistroProducto = new FormRegistroProducto();
            formRegistroProducto.ShowDialog();

            //Se refresca la ventana despues de cerrar el formulario
            btnConsultarProductos_Click(null, null);

        }

        private void btnConsultarProductos_Click(object sender, EventArgs e)
        {
            try
            {
                Producto[] productos = ProductoDatos.ObtenerTodos();
                dgvProductos.DataSource = productos;

                dgvProductos.Columns["IdProducto"].HeaderText = "Id";
                dgvProductos.Columns["NombreProducto"].HeaderText = "Nombre del producto";
                dgvProductos.Columns["PrecioVenta"].HeaderText = "Precio de venta";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnConsultaCajero_Click(object sender, EventArgs e)
        {
            try
            {
                Cajero[] cajeros = CajeroDatos.ObtenerTodos();
                dgvCajeros.DataSource = cajeros;

                dgvCajeros.Columns["IdCajero"].HeaderText = "Id";
                dgvCajeros.Columns["FechaNacimiento"].HeaderText = "Fecha de nacimiento";
                dgvCajeros.Columns["FechaIngreso"].HeaderText = "Fecha de ingreso";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRegistrarCajero_Click(object sender, EventArgs e)
        {
            FormRegistroCajero formRegistroCajero = new FormRegistroCajero();
            formRegistroCajero.ShowDialog();

            //Se refresca la ventana despues de cerrar el formulario
            btnConsultaCajero_Click(null, null);

        }

        private void btnConsultarClientes_Click_1(object sender, EventArgs e)
        {
            try
            {
                Cliente[] clientes = ClienteDatos.ObtenerTodos();
                dgvClientes.DataSource = clientes;

                dgvClientes.Columns["IdCliente"].HeaderText = "Id";
                dgvClientes.Columns["Identificacion"].HeaderText = "Cédula";
                dgvClientes.Columns["FechaNacimiento"].HeaderText = "Fecha de nacimiento";
                dgvClientes.Columns["FechaRegistro"].HeaderText = "Fecha de registro";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            FormRegistroCliente formRegistroCliente = new FormRegistroCliente();
            formRegistroCliente.ShowDialog();

            //Se refresca
            btnConsultarClientes_Click_1(null, null);
        }

        // REFERENCIA:
        // TecnoBinaria. (10 de julio de 2019). Cómo LLENAR un Datagridview con un DATATABLE Manualmente | Desarrollo en CSharp (C#) #68 [Video]. YouTube. https://www.youtube.com/watch?v=nWd53sDQYpc
        // Código adaptado de TecnoBinaria (2019) para la población manual de la tabla.
        private void btnConsultaRecetaP_Click(object sender, EventArgs e)
        {
            try
            {
                RecetaProducto[] recetas = RecetaProductoDatos.ObtenerTodos();

                //Creando la tabla manualmente
                DataTable tabla = new DataTable();
                tabla.Columns.Add("Id producto");
                tabla.Columns.Add("Nombre producto");
                tabla.Columns.Add("Categoria producto");
                tabla.Columns.Add("Id ingrediente");
                tabla.Columns.Add("Nombre ingrediente");
                tabla.Columns.Add("Unidad de medida del ingrediente");
                tabla.Columns.Add("Cantidad requerida");

                //Llenar fila x fila
                for (int i = 0; i < recetas.Length; i++)
                {
                    tabla.Rows.Add(
                        recetas[i].Producto.IdProducto,
                        recetas[i].Producto.NombreProducto,
                        recetas[i].Producto.Categoria,
                        recetas[i].Ingrediente.IdIngrediente,
                        recetas[i].Ingrediente.NombreIngrediente,
                        recetas[i].Ingrediente.UnidadDeMedida,
                        recetas[i].CantidadRequerida
                     );
                }

                //Asignar al datagrid
                dgvRecetaP.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnRecetaNueva_Click(object sender, EventArgs e)
        {
            if (ProductoDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar productos primero", "Error");
                return;
            }
            if (IngredienteDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar ingredientes primero", "Error");
                return;
            }

            FormRegistroRecetaProducto formRegistro = new FormRegistroRecetaProducto();
            formRegistro.ShowDialog();

            btnConsultaRecetaP_Click(null, null);
        }

        private void btnConsultarProducciones_Click(object sender, EventArgs e)
        {
            try
            {
                Produccion[] producciones = ProduccionDatos.ObtenerTodos();

                // Crear tabla manualmente
                DataTable tabla = new DataTable();
                tabla.Columns.Add("Id producción");
                tabla.Columns.Add("Nombre producto");
                tabla.Columns.Add("Precio venta");
                tabla.Columns.Add("Cantidad producida");
                tabla.Columns.Add("Fecha producción");
                tabla.Columns.Add("Costo producción");
                tabla.Columns.Add("Cantidad disponible");

                // Llenar fila x fila
                for (int i = 0; i < producciones.Length; i++)
                {
                    tabla.Rows.Add(
                        producciones[i].IdProduccion,
                        producciones[i].Producto.NombreProducto,
                        producciones[i].Producto.PrecioVenta,
                        producciones[i].CantidadProducida,
                        producciones[i].FechaProduccion,
                        producciones[i].CostoProduccion,
                        producciones[i].CantidadDisponible
                    );
                }

                // Asignar al DataGridView
                dgvProducciones.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnRegistrarProduccion_Click(object sender, EventArgs e)
        {
            if (ProductoDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar productos primero", "Error");
                return;
            }
            if (RecetaProductoDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar recetas primero", "Error");
                return;
            }

            FormRegistroProduccion formRegistro = new FormRegistroProduccion();
            formRegistro.ShowDialog();

            btnConsultarProducciones_Click(null, null);
        }

        private void btnConsultarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                Venta[] ventas = VentaDatos.ObtenerTodos();

                // Crear tabla manualmente
                DataTable tabla = new DataTable();
                tabla.Columns.Add("Id venta");
                tabla.Columns.Add("Cliente");
                tabla.Columns.Add("Cajero");
                tabla.Columns.Add("Producto");
                tabla.Columns.Add("Cantidad");
                tabla.Columns.Add("Fecha venta");
                tabla.Columns.Add("SubTotal");
                tabla.Columns.Add("Impuesto");
                tabla.Columns.Add("Total venta");

                // Llenar fila x fila
                for (int i = 0; i < ventas.Length; i++)
                {
                    tabla.Rows.Add(
                        ventas[i].IdVenta,
                        ventas[i].Cliente.Nombre,
                        ventas[i].Cajero.Nombre,
                        ventas[i].Produccion.Producto.NombreProducto,
                        ventas[i].Cantidad,
                        ventas[i].FechaVenta,
                        ventas[i].SubTotal,
                        ventas[i].Impuesto,
                        ventas[i].TotalVenta
                    );
                }

                // Asignar al DataGridView
                dgvVentas.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (ClienteDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar clientes primero", "Error");
                return;
            }
            if (CajeroDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar cajeros primero", "Error");
                return;
            }
            if (ProduccionDatos.CantidadRegistrados() == 0)
            {
                MessageBox.Show("Debe registrar producciones primero", "Error");
                return;
            }

            FormRegistroVenta formRegistro = new FormRegistroVenta();
            formRegistro.ShowDialog();

            btnConsultarVenta_Click(null, null);
        }
    }//fin form
}//fin capa
