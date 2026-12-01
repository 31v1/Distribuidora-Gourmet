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
    public static class VentaDatos
    {
        //Almacena las ventas registradas.
        private static Venta[] ventas = new Venta[200];

        //Contador ventas registradas
        private static int contadorVentas = 0;

        // Registro de nueva venta
        public static void Agregar(Venta venta)
        {
            if (contadorVentas >= ventas.Length)
                throw new Exception("No hay espacio para más ventas.");

            if (ExisteId(venta.IdVenta))
                throw new Exception("El ID de venta ya está en uso.");

            ventas[contadorVentas] = venta;
            contadorVentas++;
        }

        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorVentas; i++)
            {
                if (ventas[i].IdVenta == id)
                    return true;
            }
            return false;
        }

        public static Venta[] ObtenerTodos()
        {
            Venta[] ventasRegistradas = new Venta[contadorVentas];
            for (int i = 0; i < contadorVentas; i++)
            {
                ventasRegistradas[i] = ventas[i];
            }
            return ventasRegistradas;
        }

        public static int CantidadRegistrados()
        {
            return contadorVentas;
        }

        public static Venta BuscarPorId(int id)
        {
            for (int i = 0; i < contadorVentas; i++)
            {
                if (ventas[i].IdVenta == id)
                {
                    return ventas[i];
                }
            }
            return null;
        }
    }
}
