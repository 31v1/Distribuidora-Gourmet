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
    // Clase estática que gestiona el acceso a datos de productos
    // Asegura consistencia manteniendo un único arreglo compartido
    public static class ProductoDatos
    {
        //Almacena los productos registrados.
        private static Producto[] productos = new Producto[50];

        //Cuenta los productos registrados
        private static int contadorProductos = 0;

        //Registra nuevo producto
        public static void Agregar(Producto producto)
        {
            if (contadorProductos >= 50)
                throw new Exception("No hay espacio para más productos.");

            if (ExisteId(producto.IdProducto))
                throw new Exception("El ID del producto ya existe.");

            productos[contadorProductos] = producto;
            contadorProductos++;
        }

        // Verifica si un ID ya existe
        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorProductos; i++)
            {
                if (productos[i].IdProducto == id)
                    return true;
            }
            return false;
        }

        //Retorna solamente los productos registrados sin nulls
        public static Producto[] ObtenerTodos()
        {
            Producto[] productosRegistrados = new Producto[contadorProductos];
            for (int i = 0; i < contadorProductos; i++)
            {
                productosRegistrados[i] = productos[i];
            }
            return productosRegistrados;
        }

        //Devuelve la cantidad de productos registrados
        public static int CantidadRegistrados()
        {
            return contadorProductos;
        }

        public static Producto BuscarPorId (int id)
        {
            for (int i = 0; i < contadorProductos; i++)
            {
                if (productos[i].IdProducto == id)
                {
                    return productos[i];
                }
            }
            return null;
        }




    } // fin clase
} // fin capá
