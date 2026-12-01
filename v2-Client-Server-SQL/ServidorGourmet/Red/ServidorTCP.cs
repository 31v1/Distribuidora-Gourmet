/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using CapaLogicaNegocio;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;
using System.Globalization;

namespace ServidorGourmet.Red
{

    // Basado en el explicacion de: Proud, N. (2023, 22 de junio). Mastering TCPListener in C#: Building network applications from scratch [Video]. YouTube. https://www.youtube.com/watch?v=TAGoid4u6PY y Maitland Codes. (2020, 25 de marzo). How to use TcpClient and TcpListener, reading and writing to streams C# Visual Studio .NET [Video]. YouTube. https://www.youtube.com/watch?v=DdJpKd03r5s
    public class ServidorTCP
    {
        // Número del canal por donde se conectan los clientes
        private readonly int puerto = 14502;                    // <--- Lo dieron en el enunciado....

        // El objeto que escucha las conexiones entrantes
        private TcpListener listener;

        // Hilo aparte donde corre el servidor, para no congelar la ventana
        private Thread hiloServidor;

        //El lock es como una llave: solo un hilo a la vez puede entrar al bloque protegido.
        private static readonly object candado = new object();

        // Arranca el servidor: abre el puerto y lanza el hilo que espera clientes
        public void Iniciar()
        {
            listener = new TcpListener(IPAddress.Loopback, puerto);             // <-- LIT: crea un escuchador que atienda en esta computadora, en el puerto 14502
            listener.Start();                                                   // <-- abre el puerto, la computadora ya acepta conexiones, pero todavía no las atiende

            hiloServidor = new Thread(EsperarClientes);                         // <-- Hilo creado con tarea de esperar cliente pero en el fondo
            hiloServidor.IsBackground = true;
            hiloServidor.Start();
        }

        // Cierra el listener para liberar el puerto
        public void Detener()
        {
            if (listener != null)
                listener.Stop();
        }

        // Espera clientes en un ciclo infinito. Cada cliente que llega se atiende en su propio hilo.
        private void EsperarClientes()
        {
            try
            {
                while (true)
                {
                    TcpClient cliente = listener.AcceptTcpClient();

                    Thread hiloCliente = new Thread(() => AtenderCliente(cliente));
                    hiloCliente.IsBackground = true;
                    hiloCliente.Start();
                }
            }
            catch (SocketException)
            {
                // Se lanza cuando Detener() cierra el listener. Es lo esperado al apagar el servidor.
            }
        }

        // Lee cada línea que manda el cliente y le responde. Termina cuando el cliente se desconecta.
        private void AtenderCliente(TcpClient cliente)
        {
            string origen = cliente.Client.RemoteEndPoint.ToString();
            Bitacora.RegistrarEvento("CONEXION", "Cliente conectado desde " +origen);

            try
            {
                using (cliente)
                using (NetworkStream flujo = cliente.GetStream())
                using (StreamReader lector = new StreamReader(flujo))
                using (StreamWriter escritor = new StreamWriter(flujo) { AutoFlush = true })
                {
                    string linea;

                    while ((linea = lector.ReadLine()) != null)
                    {
                        Bitacora.RegistrarEvento("COMANDO", origen + " envió: " + linea);

                        string respuesta = ProcesarComando(linea);
                        escritor.WriteLine(respuesta);
                    }
                }
            }
            finally
            {
                Bitacora.RegistrarEvento("DESCONEXION", "Cliente desconectado desde " + origen);
            }

        }

        // Decide que hacer según el comando que llego. El comando y sus datos van separados por "|".
        private string ProcesarComando(string linea)
        {
            string[] partes = linea.Split('|');
            string comando = partes[0];

            switch (comando)
            {
                case "VALIDAR_CLIENTE":
                    try
                    {
                        int id = int.Parse(partes[1]);

                        LogicaCliente logica = new LogicaCliente();
                        Cliente cliente = logica.ValidarClienteActivo(id);

                        return "OK|" + cliente.NombreCompleto;
                    }
                    catch (FormatException)
                    {
                        return "ERROR|El Id del cliente debe ser un número.";
                    }
                    catch (Exception ex)
                    {
                        Bitacora.RegistrarEvento("ERROR", ex.Message);
                        return "ERROR|" + ex.Message;
                    }

                case "REGISTRAR_PEDIDO":
                    try
                    {
                        int idCliente = int.Parse(partes[1]);
                        int idProduccion = int.Parse(partes[2]);
                        int cantidad = int.Parse(partes[3]);

                        Venta pedido = new Venta();
                        pedido.Cliente = new Cliente { Id = idCliente };
                        pedido.Produccion = new Produccion { IdProduccion = idProduccion };
                        pedido.Cantidad = cantidad;
                        pedido.FechaVenta = DateTime.Today;

                        // Solo un hilo a la vez puede validar y descontar disponibilidad
                        lock (candado)
                        {
                            LogicaVenta logica = new LogicaVenta();
                            logica.RegistrarPedido(pedido);
                            Bitacora.RegistrarEvento("PEDIDO", "Cliente " + idCliente + " pidió " + cantidad + " unidades de la producción " + idProduccion);
                        }

                        return "OK|Pedido registrado correctamente";
                    }
                    catch (FormatException)
                    {
                        return "ERROR|Los datos del pedido deben ser números.";
                    }
                    catch (Exception ex)
                    {
                        Bitacora.RegistrarEvento("ERROR", ex.Message);
                        return "ERROR|" + ex.Message;
                    }

                case "CONSULTAR_COMPRAS":
                    try
                    {
                        int idCliente = int.Parse(partes[1]);

                        List<Venta> compras = new AccesoVenta().ObtenerComprasCliente(idCliente);
                        Bitacora.RegistrarEvento("CONSULTA", "Cliente " + idCliente + " consultó sus compras");
                        List<string> filas = new List<string>();

                        foreach (Venta v in compras)
                        {
                            string cajero = v.Cajero != null ? v.Cajero.Nombre : "Sin cajero";

                            filas.Add(v.Produccion.Producto.NombreProducto + "," +
                                      v.Produccion.Producto.Categoria + "," +
                                      v.Cantidad + "," +
                                      v.FechaVenta.ToString("dd/MM/yyyy") + "," +
                                      v.TotalVenta.ToString(CultureInfo.InvariantCulture) + ","+
                                      //v.TotalVenta + "," +
                                      v.TipoVenta + "," +
                                      cajero); 
                        }

                        // Cada compra va separada por ";" y los campos por ","
                        return "OK|" + string.Join(";", filas);
                    }
                    catch (FormatException)
                    {
                        return "ERROR|El Id del cliente debe ser un número.";
                    }
                    catch (Exception ex)
                    {
                        Bitacora.RegistrarEvento("ERROR", ex.Message);
                        return "ERROR|" + ex.Message;
                    }

                case "LISTAR_PRODUCCIONES":
                    try
                    {
                        List<Produccion> producciones = new AccesoProduccion().ObtenerProducciones();
                        List<string> filas = new List<string>();

                        foreach (Produccion p in producciones)
                        {
                            if (p.CantidadDisponible > 0 && p.Producto.Activo)
                            {
                                filas.Add(p.IdProduccion + "," + p.Producto.NombreProducto + "," + p.Producto.Categoria + "," + p.CantidadDisponible + "," + p.Producto.PrecioVenta.ToString(CultureInfo.InvariantCulture));
                            }
                        }

                        return "OK|" + string.Join(";", filas);
                    }
                    catch (Exception ex)
                    {
                        Bitacora.RegistrarEvento("ERROR", ex.Message);
                        return "ERROR|" + ex.Message;
                    }

                default:
                    return "ERROR|Comando no reconocido";
            }
        }
    

    }
}
