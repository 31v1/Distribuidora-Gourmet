/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FormRegistroRecetaProducto : Form
    {
        public FormRegistroRecetaProducto()
        {
            InitializeComponent();
        }

        private void FormRegistroRecetaProducto_Load(object sender, EventArgs e)
        {
            // Llenar ComboBox de Productos
            Producto[] productos = ProductoDatos.ObtenerTodos();
            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "NombreProducto";
            cmbProducto.ValueMember = "IdProducto";

            // Llenar ComboBox de Ingredientes
            Ingrediente[] ingredientes = IngredienteDatos.ObtenerTodos();
            cmbIngrediente.DataSource = ingredientes;
            cmbIngrediente.DisplayMember = "NombreIngrediente";
            cmbIngrediente.ValueMember = "IdIngrediente";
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

                if (cmbIngrediente.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un ingrediente", "Error");
                    return;
                }

                // Obtener los objetos seleccionados del ComboBox
                int id = int.Parse(txtId.Text);
                Producto productoSeleccionado = (Producto)cmbProducto.SelectedItem;
                Ingrediente ingredienteSeleccionado = (Ingrediente)cmbIngrediente.SelectedItem;
                decimal cantidadRequerida = decimal.Parse(txtCantidad.Text);

                // Crear objeto RecetaProducto
                RecetaProducto receta = new RecetaProducto(id, productoSeleccionado, ingredienteSeleccionado, cantidadRequerida);

                // Validar
                string resultado = RecetaProductoLN.ValidarRecetaProducto(receta);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                // Guardar
                RecetaProductoDatos.Agregar(receta);
                MessageBox.Show("Receta registrada correctamente", "Éxito");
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
            cmbProducto.SelectedIndex = -1;
            cmbIngrediente.SelectedIndex = -1;
            txtCantidad.Clear();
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
    }
}
