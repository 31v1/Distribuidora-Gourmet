using CapaEntidades;
using System.Collections.Generic; 
using System.Globalization; 
using System.Windows.Forms;

namespace ClienteGourmet
{
    public partial class PedidoCliente : UserControl
    {
        private int idCliente;
        public PedidoCliente()
        {
            InitializeComponent();
        }

        public PedidoCliente(int id) : this()
        {
            idCliente = id;
        }

        private void PedidoCliente_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                ClienteTCP tcp = new ClienteTCP();
                tcp.Conectar();
                string respuesta = tcp.Enviar("LISTAR_PRODUCCIONES");
                tcp.Desconectar();

                if (!respuesta.StartsWith("OK|"))
                {
                    MessageBox.Show(respuesta.Substring(6));
                    return;
                }

                string datos = respuesta.Substring(3);
                List<ProductoDisponible> lista = new List<ProductoDisponible>();

                if (datos != "")
                {
                    foreach (string fila in datos.Split(';'))
                    {
                        string[] campos = fila.Split(',');
                        lista.Add(new ProductoDisponible
                        {
                            Id = int.Parse(campos[0]),
                            Nombre = campos[1],
                            Categoria = campos[2],
                            Disponibles = int.Parse(campos[3]),
                            Precio = decimal.Parse(campos[4], CultureInfo.InvariantCulture)
                        });
                    }
                }

                cmbProducto.DataSource = lista;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los productos: " + ex.Message);
            }
        }

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            ProductoDisponible seleccionado = cmbProducto.SelectedItem as ProductoDisponible;
            if (seleccionado == null) return;

            txtCategoria.Text = seleccionado.Categoria;
            txtDisponibles.Text = seleccionado.Disponibles.ToString();
            txtPrecio.Text = seleccionado.Precio.ToString("N0");

            nudCantidad.Maximum = seleccionado.Disponibles > 0 ? seleccionado.Disponibles : 1;
            nudCantidad.Value = 1;
            MostrarTotales();
        }

        private void MostrarTotales()
        {
            ProductoDisponible seleccionado = cmbProducto.SelectedItem as ProductoDisponible;
            if (seleccionado == null) return;

            decimal subtotal = seleccionado.Precio * nudCantidad.Value;
            decimal iva = subtotal * 0.13m;

            lblSubTotal.Text = subtotal.ToString("N0");
            lblIVA.Text = iva.ToString("N0");
            lblTotal.Text = (subtotal + iva).ToString("N0");
        }

        private void btnRealizarPedido_Click(object sender, EventArgs e)
        {
            ProductoDisponible seleccionado = cmbProducto.SelectedItem as ProductoDisponible;
            if (seleccionado == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            try
            {
                ClienteTCP tcp = new ClienteTCP();
                tcp.Conectar();
                string respuesta = tcp.Enviar("REGISTRAR_PEDIDO|" + idCliente + "|" + seleccionado.Id + "|" + (int)nudCantidad.Value);
                tcp.Desconectar();

                if (respuesta.StartsWith("OK|"))
                {
                    MessageBox.Show("Pedido registrado correctamente.");
                    CargarProductos();
                }
                else
                {
                    MessageBox.Show(respuesta.Substring(6));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo realizar el pedido: " + ex.Message);
            }
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            MostrarTotales();
        }
    }
}
