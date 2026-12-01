/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;
using CapaEntidades;

namespace CapaAccesoDatos
{
    public static class ClienteDatos
    {
        //Almacena los clientes registrados.
        private static Cliente[] clientes = new Cliente[50];

        //Contador clientes registrados
        private static int contadorClientes = 0;

        // Registro de nuevo clientes
        public static void Agregar(Cliente cliente)
        {
            if (contadorClientes >= clientes.Length)
                throw new Exception("No hay espacio para más clientes..");

            if (ExisteId(cliente.IdCliente))
                throw new Exception("El ID del cliente ya está en uso.");

            clientes[contadorClientes] = cliente;
            contadorClientes++;
        }

        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorClientes; i++)
            {
                if (clientes[i].IdCliente == id)
                    return true;
            }
            return false;
        }

        public static Cliente[] ObtenerTodos()
        {
            Cliente[] clientesRegistrados = new Cliente[contadorClientes];
            for (int i = 0; i < contadorClientes; i++)
            {
                clientesRegistrados[i] = clientes[i];
            }
            return clientesRegistrados;
        }

        public static int CantidadRegistrados()
        {
            return contadorClientes;
        }

        public static Cliente BuscarPorId (int id)
        {
            for (int i = 0; i < contadorClientes; i++)
            {
                if (clientes[i].IdCliente == id)
                {
                    return clientes[i];
                }
            }
            return null;
        }

        public static bool ExisteIdentificacion(string identificacion)
        {
            for (int i = 0; i < contadorClientes; i++)
            {
                if (clientes[i].Identificacion == identificacion)
                    return true;
            }
            return false;
        }
    }
}
