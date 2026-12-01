using CapaAccesoDatos;
using CapaEntidades;
using CapaLogicaNegocio;
using ServidorGourmet.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace ServidorGourmet
{
    public partial class UCProduccion : UserControl
    {
        public UCProduccion()
        {
            InitializeComponent();
        }

        private void UCProduccion_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarProducciones();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Convierte los datos del formulario a los tipos que necesita la lógica
                int id = int.Parse(txtId.Text);
                int cantidadProducida = int.Parse(txtCantidadProducida.Text);
                DateTime fecha = dtpFechaProduccion.Value.Date;
                Producto producto = cmbProducto.SelectedItem as Producto;

                // El costo se pasa en 0 porque la lógica lo calcula
                Produccion nuevaProduccion = new Produccion(id, producto, cantidadProducida, fecha, 0);

                LogicaProduccion logica = new LogicaProduccion();
                logica.RegistrarProduccion(nuevaProduccion);

                // Muestra el costo calculado en el campo de solo lectura
                txtCosto.Text = nuevaProduccion.CostoProduccion.ToString("N0");

                MessageBox.Show("Producción registrada correctamente");
                CargarProducciones();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifique que los números sean válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            try
            {
                // Llena el combo de productos. Muestra el nombre y guarda el Id.
                cmbProducto.DataSource = new AccesoProducto().ObtenerProductos();
                cmbProducto.DisplayMember = "NombreProducto";
                cmbProducto.ValueMember = "IdProducto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: “ +ex.Message");
            }
        }
        private void CargarCombos()
        {
            try
            {
                // Llena el combo de productos. Muestra el nombre y guarda el Id.
                cmbProducto.DataSource = new AccesoProducto().ObtenerProductos();
                cmbProducto.DisplayMember = "NombreProducto";
                cmbProducto.ValueMember = "IdProducto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message);
            }
        }

        private void CargarProducciones()
        {
            try
            {
                // Aplana la lista para que el nombre del producto se muestre como texto
                var lista = new AccesoProduccion().ObtenerProducciones()
                .Select(p => new
                {
                    p.IdProduccion,
                    Producto = p.Producto.NombreProducto,
                    p.CantidadProducida,
                    p.FechaProduccion,
                    Costo = p.CostoProduccion.ToString("N0"),
                    p.CantidadDisponible
                })
                .ToList();

                dgvProduccion.DataSource = lista;

                dgvProduccion.Columns["IdProduccion"].HeaderText = "Id";
                dgvProduccion.Columns["Producto"].HeaderText = "Producto";
                dgvProduccion.Columns["CantidadProducida"].HeaderText = "Cantidad producida";
                dgvProduccion.Columns["FechaProduccion"].HeaderText = "Fecha de producción";
                dgvProduccion.Columns["FechaProduccion"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvProduccion.Columns["Costo"].HeaderText = "Costo de producción";
                dgvProduccion.Columns["CantidadDisponible"].HeaderText = "Cantidad disponible";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            UtilidadesFormulario.LimpiarTextBox(this);
            dtpFechaProduccion.Value = DateTime.Today;
            cmbProducto.SelectedIndex = -1;
        }

    }
}
