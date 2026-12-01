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
    public partial class UCCliente : UserControl
    {
        public UCCliente()
        {
            InitializeComponent();
        }

        private void CargarClientes()
        {
            try
            {
                AccesoCliente acceso = new AccesoCliente();
                List<Cliente> clientes = acceso.ObtenerClientes();
                dgvClientes.DataSource = clientes;

                dgvClientes.Columns["Id"].HeaderText = "Id";
                dgvClientes.Columns["Identificacion"].HeaderText = "Identificación";
                dgvClientes.Columns["Nombre"].HeaderText = "Nombre";
                dgvClientes.Columns["Apellido"].HeaderText = "Apellido";
                dgvClientes.Columns["FechaNacimiento"].HeaderText = "Fecha de nacimiento";
                dgvClientes.Columns["FechaRegistro"].HeaderText = "Fecha de registro";
                dgvClientes.Columns["Activo"].HeaderText = "Activo";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UCCliente_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtIdCliente.Text);
                string identificacion = textCedula.Text;
                string nombre = textNombre.Text;
                string apellido = textApellido.Text;
                DateTime fechaNacimiento = dtpNacimiento.Value.Date;
                DateTime fechaRegistro = dtpRegistro.Value.Date;

                Cliente cliente = new Cliente(id, identificacion, nombre, apellido, fechaNacimiento, fechaRegistro);

                LogicaCliente logica = new LogicaCliente();
                logica.RegistrarCliente(cliente);

                MessageBox.Show("Cliente registrado correctamente", "Éxito");
                CargarClientes();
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
            dtpNacimiento.Value = DateTime.Today;
            dtpRegistro.Value = DateTime.Today;
        }
    }
}
