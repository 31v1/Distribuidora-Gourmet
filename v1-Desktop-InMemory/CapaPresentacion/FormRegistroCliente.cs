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
    public partial class FormRegistroCliente : Form
    {
        public FormRegistroCliente()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                //Obtener datos del formulario
                int id = int.Parse(txtId.Text);
                string cedula = txtCedula.Text;
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                DateTime fNacimiento = DateTime.Parse(txtfNacimiento.Text);
                DateTime fRegistro = DateTime.Parse(txtfRegistro.Text);

                //Se crea el objeto
                Cliente cliente = new Cliente(id, cedula, nombre, apellido, fNacimiento, fRegistro);

                //Validar informacion
                string resultado = ClienteLN.ValidarCliente(cliente);
                if (resultado != "")
                {
                    MessageBox.Show(resultado, "Error de validación");
                    return;
                }

                //Guardar objeto si pasa la  validacion
                ClienteDatos.Agregar(cliente);
                MessageBox.Show("Cliente registrado correctamente", "Éxito");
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

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtfNacimiento.Clear();
            txtfRegistro.Focus();
        }

        private void FormRegistroCliente_Load(object sender, EventArgs e)
        {

        }
    }
}
