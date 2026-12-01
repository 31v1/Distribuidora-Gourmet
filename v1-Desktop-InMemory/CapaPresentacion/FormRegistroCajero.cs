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
    public partial class FormRegistroCajero : Form
    {
        public FormRegistroCajero()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrarCajero_Click(object sender, EventArgs e)
        {
            try
            {
                //Obteniendo los valores del formulario y parseando
                int id = int.Parse(txtId.Text);
                string cedula = txtCedula.Text;
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                DateTime fNacimiento = DateTime.Parse(txtFN.Text);
                DateTime fIngreso = DateTime.Parse(txtFI.Text);

                //Se crea el objeto
                Cajero cajero = new Cajero(id, cedula, nombre, apellido, fNacimiento, fIngreso);

                // Valida informacion
                string resultado = CajeroLN.ValidarCajero(cajero);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                //Guardar el objeto
                CajeroDatos.Agregar(cajero);
                MessageBox.Show("Cajero registrado correctamente", "Éxito");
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
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtFN.Clear();
            txtFI.Clear();
        }
    }
}
