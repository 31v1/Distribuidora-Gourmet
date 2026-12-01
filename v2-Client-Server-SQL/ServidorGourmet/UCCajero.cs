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
    public partial class UCCajero : UserControl
    {
        public UCCajero()
        {
            InitializeComponent();
        }

        private void CargarCajeros()
        {
            try
            {
                AccesoCajero acceso = new AccesoCajero();
                List<Cajero> cajeros = acceso.ObtenerCajeros();
                dgvCajero.DataSource = cajeros;

                dgvCajero.Columns["Id"].HeaderText = "Id";
                dgvCajero.Columns["Identificacion"].HeaderText = "Identificación";
                dgvCajero.Columns["Nombre"].HeaderText = "Nombre";
                dgvCajero.Columns["Apellido"].HeaderText = "Apellido";
                dgvCajero.Columns["FechaNacimiento"].HeaderText = "Fecha de nacimiento";
                dgvCajero.Columns["FechaIngreso"].HeaderText = "Fecha de ingreso";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UCCajero_Load(object sender, EventArgs e)
        {
            CargarCajeros();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Convierte el Id del TextBox a entero
                int id = int.Parse(txtIdCajero.Text);

                // Toma solo la parte de la fecha de cada calendario
                DateTime fechaNacimiento = dtpNacimiento.Value.Date;
                DateTime fechaIngreso = dtpIngreso.Value.Date;

                // Crea el objeto Cajero con los datos del formulario
                Cajero cajero = new Cajero(id, textCedula.Text, textNombre.Text, textApellido.Text, fechaNacimiento, fechaIngreso);

                // La capa de lógica valida y, si todo está bien, inserta en la base de datos
                LogicaCajero logica = new LogicaCajero();
                logica.RegistrarCajero(cajero);

                MessageBox.Show("Cajero registrado correctamente");
                CargarCajeros();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifique que los números sean válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            UtilidadesFormulario.LimpiarTextBox(this);
            dtpNacimiento.Value = DateTime.Today;
            dtpIngreso.Value = DateTime.Today;
        }
    }
}
