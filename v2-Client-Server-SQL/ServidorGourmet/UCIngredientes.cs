/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using CapaLogicaNegocio;
using ServidorGourmet.Utilidades;

namespace ServidorGourmet
{
    public partial class UCIngredientes : UserControl
    {
        public UCIngredientes()
        {
            InitializeComponent();
        }

        private void UCIngredientes_Load(object sender, EventArgs e)
        {
            CargarIngredientes();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                //Obteniendo los valores del formulario, espacio por espacio, se usa parseo para los valores numericos
                int id = int.Parse(txtId.Text);
                string nombre = txtNombre.Text;
                string unidad = txtMedida.Text;
                decimal existencia = decimal.Parse(txtExistencia.Text);
                decimal costo = decimal.Parse(txtCosto.Text);

                //Se crea el objeto ingrediente con los valores del formulario
                Ingrediente ingrediente = new Ingrediente(id, nombre, unidad, existencia, costo);

                //Validar informacion con la capa logica
                LogicaIngrediente logica = new LogicaIngrediente();
                logica.RegistrarIngrediente(ingrediente);
                MessageBox.Show("Ingrediente registrado correctamente", "Éxito");

                CargarIngredientes();

            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que los números sean válidos", "Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }


        }//llave metodo

        private void dgvIngredientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void btnMostrarTabla_Click(object sender, EventArgs e)
        {
            CargarIngredientes();
        }

        /* private void btnModificar_Click(object sender, EventArgs e)
         {
             try
             {
                 AccesoIngrediente acceso = new AccesoIngrediente();
                 List<Ingrediente> ingredientes =
             }
         }
        */

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            UtilidadesFormulario.LimpiarTextBox(this);
        }
        private void CargarIngredientes()
        {
            try
            {
                AccesoIngrediente acceso = new AccesoIngrediente();
                List<Ingrediente> ingredientes = acceso.ObtenerIngredientes();
                dgvIngredientes.DataSource = ingredientes;

                dgvIngredientes.Columns["IdIngrediente"].HeaderText = "Id";
                dgvIngredientes.Columns["NombreIngrediente"].HeaderText = "Nombre";
                dgvIngredientes.Columns["UnidadMedida"].HeaderText = "Unidad de medida";
                dgvIngredientes.Columns["ExistenciaActual"].HeaderText = "Existencia Actual";
                dgvIngredientes.Columns["CostoUnitario"].HeaderText = "Costo Unitario";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}




            
    

