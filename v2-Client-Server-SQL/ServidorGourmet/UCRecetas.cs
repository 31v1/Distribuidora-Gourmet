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
    public partial class UCRecetas : UserControl
    {
        public UCRecetas()
        {
            InitializeComponent();
        }

        private void UCRecetas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarRecetas();

        }

        private void CargarRecetas()
        {
            try
            {
                AccesoRecetaProducto acceso = new AccesoRecetaProducto();
                List<RecetaProducto> recetas = acceso.ObtenerRecetas();

                dgvRecetas.DataSource = recetas.Select(r => new
                {
                    Id = r.IdRecetaProducto,
                    Producto = r.Producto.NombreProducto,
                    Categoria = r.Producto.Categoria,
                    Ingrediente = r.Ingrediente.NombreIngrediente,
                    Unidad = r.Ingrediente.UnidadMedida,
                    Cantidad = r.CantidadRequerida,
                    CostoUnitario = r.Ingrediente.CostoUnitario
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarCombos()
        {
            AccesoProducto accesoProducto = new AccesoProducto();
            cmbProducto.DataSource = accesoProducto.ObtenerProductos();
            cmbProducto.DisplayMember = "NombreProducto";
            cmbProducto.ValueMember = "IdProducto";
            cmbIngrediente.DataSource = new AccesoIngrediente().ObtenerIngredientes();
            cmbIngrediente.DisplayMember = "NombreIngrediente";
            cmbIngrediente.ValueMember = "IdIngrediente";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int idReceta = int.Parse(txtId.Text);
                Producto producto = cmbProducto.SelectedItem as Producto;
                Ingrediente ingrediente = cmbIngrediente.SelectedItem as Ingrediente;
                decimal cantidad = decimal.Parse(txtCantidad.Text);

                RecetaProducto receta = new RecetaProducto(idReceta, producto, ingrediente, cantidad);

                LogicaRecetaProducto logica = new LogicaRecetaProducto();
                logica.RegistrarReceta(receta);

                MessageBox.Show("Receta registrada correctamente", "Éxito");
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que los números sean válidos", "Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
            CargarRecetas();
        }

        private void cmbIngrediente_SelectedIndexChanged(object sender, EventArgs e)
        {
            Ingrediente ingrediente = cmbIngrediente.SelectedItem as Ingrediente;

            if (ingrediente != null)
                lblUnidad.Text = ingrediente.UnidadMedida;
            else
                lblUnidad.Text = "";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            UtilidadesFormulario.LimpiarTextBox(this);
            cmbProducto.SelectedIndex = -1;
            cmbIngrediente.SelectedIndex = -1;
        }
    }
}
        

