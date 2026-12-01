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
    public partial class FormRegistroIngrediente : Form
    {
        public FormRegistroIngrediente()
        {
            InitializeComponent();
        }

        private void FormRegistroIngrediente_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnRegistrarRegistro_Click(object sender, EventArgs e)
        {
            try
            {
                //Obteniendo los valores del formulario, espacio por espacio, se usa parseo para los valores numericos
                int id = int.Parse(txtIdIngrediente.Text);
                string nombre = txtNombreIngrediente.Text;
                string unidad = txtUnidadMedida.Text;
                decimal existencia = decimal.Parse(txtExistencia.Text);
                decimal costo = decimal.Parse(txtCosto.Text);

                //Se crea el objeto ingrediente con los valores del formulario
                Ingrediente ingrediente = new Ingrediente(id, nombre, unidad, existencia, costo);

                //Validar informacion con la capa logica negocio
                string resultado = IngredienteLN.ValidarIngrediente(ingrediente);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                //Guardar el objeto si pasa la validacion usando la capa Acceso Datos
                IngredienteDatos.Agregar(ingrediente);
                MessageBox.Show("Ingrediente registrado correctamente", "Éxito");
                LimpiarCampos();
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

        private void btnRegresarRegistro_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiarRegistro_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdIngrediente.Clear();
            txtNombreIngrediente.Clear();
            txtUnidadMedida.Clear();
            txtExistencia.Clear();
            txtCosto.Clear();
            txtIdIngrediente.Focus();
        }
    }
}
