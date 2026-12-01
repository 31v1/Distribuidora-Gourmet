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
    public static class RecetaProductoDatos
    {
        //Almacena las recetas registrados.
        private static RecetaProducto[] recetas = new RecetaProducto[200];

        //Contador recetas registradas
        private static int contadorRecetas = 0;

        // Registro de nuevo receta
        public static void Agregar(RecetaProducto receta)
        {
            if (contadorRecetas >= recetas.Length)
                throw new Exception("No hay espacio para más recetas.");

            if (ExisteId(receta.IdRecetaProducto))
                throw new Exception("El ID de la receta ya esta en uso.");

            recetas[contadorRecetas] = receta;
            contadorRecetas++;
        }

        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorRecetas; i++)
            {
                if (recetas[i].IdRecetaProducto == id)
                    return true;
            }
            return false;
        }

        public static RecetaProducto[] ObtenerTodos()
        {
            RecetaProducto[] recetasRegistradas = new RecetaProducto[contadorRecetas];
            for (int i = 0; i < contadorRecetas; i++)
            {
                recetasRegistradas[i] = recetas[i];
            }
            return recetasRegistradas;
        }

        public static int CantidadRegistrados()
        {
            return contadorRecetas;
        }

        public static RecetaProducto BuscarPorId (int id)
        {
            for(int i = 0; i < contadorRecetas; i++)
            {
                if (recetas[i].IdRecetaProducto == id)
                {
                    return recetas[i];
                }
            } 
            return null;
        }

        // Filtra las recetas que pertenecen a un producto específico
        public static RecetaProducto[] ObtenerRecetasPorProducto(int idProducto)
        {
            // Primer recorrido: contar cuántas recetas son del producto
            int cantidad = 0;
            RecetaProducto[] todasLasRecetas = ObtenerTodos();
            
            for (int i = 0; i < todasLasRecetas.Length; i++)
            {
                if (todasLasRecetas[i].Producto.IdProducto == idProducto)
                {
                    cantidad++;                   
                }    
            }

            // Crear arreglo con el tamaño exacto
            RecetaProducto[] recetasPorProducto = new RecetaProducto[cantidad];

            // Segundo recorrido: copiar solo las recetas del producto
            int indice = 0;
            for (int i = 0; i < todasLasRecetas.Length; i++)
            {
                if (todasLasRecetas[i].Producto.IdProducto == idProducto)
                {
                    recetasPorProducto[indice] = todasLasRecetas[i];
                    indice++;
                }
            }
            return recetasPorProducto;
        }



    }
}
