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
    public static class ProduccionDatos
    {
        //Almacena los productos registrados.
        private static Produccion[] producciones = new Produccion[200];

        //Cuenta los productos registrados
        private static int contadorProduccion = 0;

        //Registra nuevo producto
        public static void Agregar(Produccion produccion)
        {
            if (contadorProduccion >= 200)
                throw new Exception("No hay espacio para más producción.");

            if (ExisteId(produccion.IdProduccion))
                throw new Exception("El ID de la producción ya existe.");

            producciones[contadorProduccion] = produccion;
            contadorProduccion++;
        }

        // Verifica si un ID ya existe
        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorProduccion; i++)
            {
                if (producciones[i].IdProduccion == id)
                    return true;
            }
            return false;
        }

        //Retorna solamente los productos registrados sin nulls
        public static Produccion[] ObtenerTodos()
        {
            Produccion[] produccionesRegistrada = new Produccion[contadorProduccion];
            for (int i = 0; i < contadorProduccion; i++)
            {
                produccionesRegistrada[i] = producciones[i];
            }
            return produccionesRegistrada;
        }

        //Devuelve la cantidad de productos registrados
        public static int CantidadRegistrados()
        {
            return contadorProduccion;
        }

        public static Produccion BuscarPorId (int id)
        {
            for (int i = 0; i < contadorProduccion;i++)
            {
                if (producciones[i].IdProduccion == id)
                {
                    return producciones[i];
                }
            }
            return null;
        }

        public static void ActualizarCantidadDisponible(int IdProduccion, int cantidadDisponible)
        {
            Produccion produccion = BuscarPorId(IdProduccion);

            if ((produccion != null) && (produccion.CantidadDisponible >= cantidadDisponible))
            {
                produccion.CantidadDisponible -= cantidadDisponible;
            }
        }
    }
}
