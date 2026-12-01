using CapaAccesoDatos;
using CapaEntidades;
using CapaLogicaNegocio;
using ServidorGourmet.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ServidorGourmet
{
    public partial class UCVentas : UserControl
    {
        public UCVentas()
        {
            InitializeComponent();
        }

        private void UCVentas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarVentas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Toma los datos seleccionados en los combos y en los campos
                Cliente cliente = cmbCliente.SelectedItem as Cliente;
                Cajero cajero = cmbCajero.SelectedItem as Cajero;
                Produccion produccion = cmbProduccion.SelectedItem as Produccion;
                int cantidad = int.Parse(txtCantidad.Text);
                DateTime fecha = dtpFechaVenta.Value.Date;

                // Arma la venta. Los montos y el tipo los calcula la lógica.
                Venta nuevaVenta = new Venta();
                nuevaVenta.Cliente = cliente;
                nuevaVenta.Cajero = cajero;
                nuevaVenta.Produccion = produccion;
                nuevaVenta.Cantidad = cantidad;
                nuevaVenta.FechaVenta = fecha;

                LogicaVenta logica = new LogicaVenta();
                logica.RegistrarVenta(nuevaVenta);

                MessageBox.Show("Venta registrada correctamente");

                // Actualiza el combo de producciones, porque la disponibilidad cambió
                CargarCombos();
                CargarVentas();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifique que los números sean válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarCombos()
        {
            try
            {
                // Clientes: muestra el nombre y guarda el Id
                cmbCliente.DataSource = new AccesoCliente().ObtenerClientes();
                cmbCliente.DisplayMember = "NombreCompleto";
                cmbCliente.ValueMember = "Id";

                // Cajeros: muestra el nombre y guarda el Id
                cmbCajero.DataSource = new AccesoCajero().ObtenerCajeros();
                cmbCajero.DisplayMember = "NombreCompleto";

                // Producciones: muestra el nombre del producto dentro de la producción
                cmbProduccion.DataSource = new AccesoProduccion().ObtenerProducciones();
                cmbProduccion.DisplayMember = "Producto.NombreProducto";
                cmbProduccion.ValueMember = "IdProduccion";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los combos: " + ex.Message);
            }
        }

        private void CargarVentas()
        {
            try
            {
                List<Venta> ventas = new AccesoVenta().ObtenerVentas();

                dgvVenta.DataSource = ventas.Select(v => new
                {
                    Id = v.IdVenta,
                    Cliente = v.Cliente.Nombre,
                    Cajero = v.Cajero != null ? v.Cajero.Nombre : "Sin cajero",
                    Producto = v.Produccion.Producto.NombreProducto,
                    Cantidad = v.Cantidad,
                    Fecha = v.FechaVenta,
                    SubTotal = v.SubTotal,
                    Impuesto = v.Impuesto,
                    Total = v.TotalVenta,
                    TipoVenta = v.TipoVenta
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las ventas: " + ex.Message);
            }



        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            UtilidadesFormulario.LimpiarTextBox(this);
            dtpFechaVenta.Value = DateTime.Today;
            cmbCliente.SelectedIndex = -1;
            cmbCajero.SelectedIndex = -1;
            cmbProduccion.SelectedIndex = -1;

        }
    }
}
