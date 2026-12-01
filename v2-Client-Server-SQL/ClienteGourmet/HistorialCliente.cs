using CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClienteGourmet
{
    public partial class HistorialCliente : UserControl
    {
        private int idCliente;
        public HistorialCliente()
        {
            InitializeComponent();
        }

        public HistorialCliente(int id) : this()
        {
            idCliente = id;
        }

        private void CargarCompras()
        {
            try
            {
                ClienteTCP tcp = new ClienteTCP();
                tcp.Conectar();
                string respuesta = tcp.Enviar("CONSULTAR_COMPRAS|" + idCliente);
                tcp.Desconectar();

                if (!respuesta.StartsWith("OK|"))
                {
                    MessageBox.Show(respuesta.Substring(6));
                    return;
                }

                string datos = respuesta.Substring(3);
                List<CompraCliente> lista = new List<CompraCliente>();

                if (datos != "")
                {
                    foreach (string fila in datos.Split(';'))
                    {
                        string[] c = fila.Split(',');
                        lista.Add(new CompraCliente
                        {
                            Producto = c[0],
                            Categoria = c[1],
                            Cantidad = int.Parse(c[2]),
                            Fecha = c[3],
                            Total = c[4],
                            TipoVenta = c[5],
                            Cajero = c[6]
                        });
                    }
                }

                dgvCompras.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las compras: " + ex.Message);
            }
        }

        private void HistorialCliente_Load(object sender, EventArgs e)
        {
            CargarCompras();

        }
    }

}
