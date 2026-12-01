using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ServidorGourmet.Red;


namespace ServidorGourmet
{
    public partial class InicioSistema : Form
    {
        private ServidorTCP servidor;
        public InicioSistema()
        {
            InitializeComponent();
        }

        private void btnIngredientes_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCIngredientes ingredientes = new UCIngredientes();
            ingredientes.Dock = DockStyle.Fill;
            pContenido.Controls.Add(ingredientes);
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCProducto productos = new UCProducto();
            productos.Dock = DockStyle.Fill;
            pContenido.Controls.Add(productos);
        }

        private void btnRecetas_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCRecetas recetas = new UCRecetas();
            recetas.Dock = DockStyle.Fill;
            pContenido.Controls.Add(recetas);
        }

        private void btnCajeros_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCCajero cajeros = new UCCajero();
            cajeros.Dock = DockStyle.Fill;
            pContenido.Controls.Add(cajeros);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCCliente clientes = new UCCliente();
            clientes.Dock = DockStyle.Fill;
            pContenido.Controls.Add(clientes);
        }

        private void btnProduccion_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCProduccion producciones = new UCProduccion();
            producciones.Dock = DockStyle.Fill;
            pContenido.Controls.Add(producciones);
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCVentas ventas = new UCVentas();
            ventas.Dock = DockStyle.Fill;
            pContenido.Controls.Add(ventas);
        }

        private void btnBitacora_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            UCBitacora bitacora = new UCBitacora();
            bitacora.Dock = DockStyle.Fill;
            pContenido.Controls.Add(bitacora);
        }

        private void InicioSistema_Load(object sender, EventArgs e)
        {
            servidor = new ServidorTCP();
            servidor.Iniciar();
            btnInicio.PerformClick();
        }

        private void InicioSistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            servidor.Detener();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            Inicio entrada = new Inicio();
            entrada.Dock = DockStyle.Fill;
            pContenido.Controls.Add(entrada);
        }
    }
}
