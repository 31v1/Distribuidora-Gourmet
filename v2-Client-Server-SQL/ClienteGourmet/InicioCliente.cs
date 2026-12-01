using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClienteGourmet
{
    public partial class InicioCliente : Form
    {
        public InicioCliente()
        {
            InitializeComponent();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                // Convierte el Id escrito a entero
                int id = int.Parse(txtId.Text);

                // Se conecta al servidor, pide la validación y se desconecta
                ClienteTCP tcp = new ClienteTCP();
                tcp.Conectar();
                string respuesta = tcp.Enviar("VALIDAR_CLIENTE|" +id);
                tcp.Desconectar();

                // La respuesta llega como “OK|nombre” o “ERROR|mensaje”
                if (respuesta.StartsWith("OK|"))
                {
                    string nombre = respuesta.Substring(3);
                    MenuCliente menu = new MenuCliente(id, nombre);
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    lblResultado.Text = respuesta.Substring(6);
                }
            }
            catch (FormatException)
            {
                lblResultado.Text = "El Id debe ser un número.";
            }
            catch (Exception ex)
            {
                lblResultado.Text = "No se pudo conectar con el servidor: " +ex.Message;
            }
        }
    }
}
