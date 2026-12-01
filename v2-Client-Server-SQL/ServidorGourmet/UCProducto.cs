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
    public partial class UCProducto : UserControl
    {
        public UCProducto()
        {
            InitializeComponent();
        }

        private void CargarProductos()
        {
            try
            {
                AccesoProducto acceso = new AccesoProducto();
                List<Producto> productos = acceso.ObtenerProductos();
                dgvProductos.DataSource = productos;

                dgvProductos.Columns["IdProducto"].HeaderText = "Id";
                dgvProductos.Columns["NombreProducto"].HeaderText = "Nombre";
                dgvProductos.Columns["Categoria"].HeaderText = "Categoria";
                dgvProductos.Columns["PrecioVenta"].HeaderText = "Precio de venta";
                dgvProductos.Columns["Activo"].HeaderText = "Activo";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                //Obteniendo los valores del formulario, espacio por espacio, se usa parseo para los valores numericos
                int id = int.Parse(txtId.Text);
                string nombre = txtNombre.Text;
                string categoria = txtCategoria.Text;
                decimal precio = decimal.Parse(txtPrecio.Text);

                Producto producto = new Producto(id, nombre, categoria, precio);

                LogicaProducto logica = new LogicaProducto();
                logica.RegistrarProducto(producto);
                MessageBox.Show("Producto registrado correctamente", "Éxito");

                CargarProductos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que los números sean válidos", "Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            UtilidadesFormulario.LimpiarTextBox(this);
        }

        private void UCProducto_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }
    }
}
