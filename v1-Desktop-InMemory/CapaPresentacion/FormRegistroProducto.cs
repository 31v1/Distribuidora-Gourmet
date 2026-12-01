/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */
using System;
using CapaEntidades;
using CapaAccesoDatos;
using CapaLogicaNegocio;

namespace CapaPresentacion
{
    public partial class FormRegistroProducto : Form
    {
        public FormRegistroProducto()
        {
            InitializeComponent();
        }

        private void btnRegistrarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                //Obteniendo los datos del formulario, parseando valores numericos
                int id = int.Parse(txtIdProducto.Text);
                string nombre = txtNombreProducto.Text;
                string categoria = txtCategoria.Text;
                decimal precio = decimal.Parse(txtPrecioVenta.Text);

                //Se crea el objeto
                Producto producto = new Producto(id, nombre, categoria, precio);

                //Valida la informacion
                string resultado = ProductoLN.ValidarProducto(producto);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                //Guardar el objeto despues de pasar la validacion
                ProductoDatos.Agregar(producto);
                MessageBox.Show("Producto registrado correctamente", "Éxito");
                LimpiarCampos();
            }
            catch (FormatException ex)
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
            txtIdProducto.Clear();
            txtNombreProducto.Clear();
            txtCategoria.Clear();
            txtPrecioVenta.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnRegresarProductos_Click(object sender, EventArgs e)
        {
            this.Close();
        }
   
}//llave calse
}//llave capa
