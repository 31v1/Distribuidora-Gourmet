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
    public partial class FormRegistroProduccion : Form
    {
        public FormRegistroProduccion()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                //Validar comboBox
                if (cmbProducto.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un producto", "Error");
                    return;
                }

                int id = int.Parse(txtId.Text);
                Producto productoSeleccionado = (Producto)cmbProducto.SelectedItem;
                int cantidad = int.Parse(txtCantProd.Text);
                DateTime fechaProduccion = DateTime.Parse(txtFechaProd.Text);

                //Se crea el objeto produccion
                Produccion produccion = new Produccion(id, productoSeleccionado, cantidad, fechaProduccion, 0);

                //Se valida
                string resultado = ProduccionLN.ValidarProduccion(produccion);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                //Guardar el objeto
                ProduccionDatos.Agregar(produccion);
                MessageBox.Show("Producción registrada correctamente.", "Exito");
                LimpiarCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que los valores sean válidos.", "Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void FormRegistroProduccion_Load(object sender, EventArgs e)
        {
            // Llenar ComboBox de Productos
            Producto[] productos = ProductoDatos.ObtenerTodos();
            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "NombreProducto";
            cmbProducto.ValueMember = "IdProducto";
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            cmbProducto.SelectedIndex = -1;
            txtCantProd.Clear();
            txtFechaProd.Clear();
            txtId.Focus();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
