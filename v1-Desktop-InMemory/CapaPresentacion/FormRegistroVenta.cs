/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 11 Octubre 2026
 */
using System;
using CapaEntidades;
using CapaAccesoDatos;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FormRegistroVenta : Form
    {
        public FormRegistroVenta()
        {
            InitializeComponent();
        }

        private void FormRegistroVenta_Load(object sender, EventArgs e)
        {
            // Llenar ComboBox Cliente
            Cliente[] clientes = ClienteDatos.ObtenerTodos();
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
            cmbCliente.SelectedIndex = 0;

            // Llenar ComboBox Cajero
            Cajero[] cajeros = CajeroDatos.ObtenerTodos();
            cmbCajero.DataSource = cajeros;
            cmbCajero.DisplayMember = "Nombre";
            cmbCajero.ValueMember = "IdCajero";
            cmbCajero.SelectedIndex = 0;

            // Llenar ComboBox Produccion
            Produccion[] producciones = ProduccionDatos.ObtenerTodos();
            cmbProduccion.DataSource = producciones;
            cmbProduccion.DisplayMember = "IdProduccion";
            cmbProduccion.ValueMember = "IdProduccion";
            cmbProduccion.SelectedIndex = 0;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                //Validar comboBoxes
                if (cmbProduccion.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una producción", "Error");
                    return;
                }
                
                if (cmbCajero.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un cajero", "Error");
                    return;
                }
                
                if (cmbCliente.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente", "Error");
                    return;
                }
                int id = int.Parse(txtId.Text);
                Cliente clienteSeleccionado = (Cliente)cmbCliente.SelectedItem;
                Cajero cajeroSeleccionado = (Cajero)cmbCajero.SelectedItem;
                Produccion produccionSeleccionada = (Produccion)cmbProduccion.SelectedItem;
                int cantidad = int.Parse(txtCantidad.Text);
                DateTime fechaVenta = DateTime.Parse(txtFecha.Text);

                // Crear objeto Venta
                Venta venta = new Venta(id, clienteSeleccionado, cajeroSeleccionado, produccionSeleccionada, cantidad, fechaVenta, 0, 0, 0);

                // Validar
                string resultado = VentaLN.ValidarVenta(venta);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                // Guardar
                VentaDatos.Agregar(venta);
                MessageBox.Show("Venta registrada correctamente", "Éxito");
                LimpiarCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que los valores sean válidos", "Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            cmbCliente.SelectedIndex = -1;
            cmbCajero.SelectedIndex = -1;
            cmbProduccion.SelectedIndex = -1;
            txtCantidad.Clear();
            txtFecha.Clear();
            txtId.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }//fin clase
}//fin capa
