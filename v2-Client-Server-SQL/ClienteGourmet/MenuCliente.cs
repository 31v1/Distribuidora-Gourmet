using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClienteGourmet
{
    public partial class MenuCliente : Form
    {
        private int idCliente;
        private string nombreCliente;
        public MenuCliente(int id, string nombre)
        {
            InitializeComponent();
            idCliente = id;
            nombreCliente = nombre;
        }

        private void btnNuevoPedido_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            PedidoCliente pedidos = new PedidoCliente(idCliente);
            pedidos.Dock = DockStyle.Fill;
            pContenido.Controls.Add(pedidos);
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            pContenido.Controls.Clear();
            HistorialCliente compras = new HistorialCliente(idCliente);
            compras.Dock = DockStyle.Fill;
            pContenido.Controls.Add(compras);
        }
    }
}
