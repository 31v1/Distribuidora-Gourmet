/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using System;
using System.IO;
using System.Net.Sockets;

namespace ClienteGourmet
{
    // Maneja la conexión TCP del cliente con el servidor Gourmet.
    // Envía comandos en texto y recibe la respuesta, sin tocar la base de datos. Basado en video Pérez, D. [David Pérez]. (2020, 24 de agosto). Envio de mensajes TCP/IP con C# [Video]. YouTube. https://www.youtube.com/watch?v=s3GKc4YLSgo
    public class ClienteTCP
    {
        // Mismo puerto que usa el servidor
        private const int Puerto = 14502;

        // Conexión abierta con el servidor
        private TcpClient cliente;

        // Lector y escritor de texto sobre esa conexión
        private StreamReader lector;
        private StreamWriter escritor;

        // Se conecta al servidor en esta misma computadora
        public void Conectar()
        {
            cliente = new TcpClient("127.0.0.1", Puerto);

            NetworkStream flujo = cliente.GetStream();
            lector = new StreamReader(flujo);
            escritor = new StreamWriter(flujo) { AutoFlush = true };
        }

        // Manda un comando al servidor y devuelve la respuesta que llega
        public string Enviar(string comando)
        {
            escritor.WriteLine(comando);
            return lector.ReadLine();
        }

        // Cierra la conexión con el servidor
        public void Desconectar()
        {
            if (cliente != null)
                cliente.Close();
        }


}
}
