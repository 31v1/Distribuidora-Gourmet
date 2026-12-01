/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using CapaAccesoDatos;
using CapaEntidades;
using System;


namespace CapaLogicaNegocio
{
    public static class RecetaProductoLN
    {
        public static string ValidarRecetaProducto(RecetaProducto receta)
        {
            Producto productoEncontrado = ProductoDatos.BuscarPorId(receta.Producto.IdProducto);

            if (productoEncontrado == null) 
            {
                return "El producto no está registrado."; 
            } 
            if (!productoEncontrado.Activo)
            {
                return "El producto no está activo.";
            }
            
            Ingrediente ingredienteEncontrado = IngredienteDatos.BuscarPorId(receta.Ingrediente.IdIngrediente);

            if (ingredienteEncontrado == null)
            {
                return "El ingrediente no esta registrado";
            }

            if (!Validaciones.EsDecimalPositivo(receta.CantidadRequerida))
            {
                return "La cantidad debe ser mayor a cero.";
            }
            
            RecetaProducto[] todasLasRecetas = RecetaProductoDatos.ObtenerTodos();

            for (int i = 0; i < RecetaProductoDatos.CantidadRegistrados(); i++)
            {
                if (todasLasRecetas[i].Producto != null && todasLasRecetas[i].Ingrediente != null)
                {
                    if ((todasLasRecetas[i].Producto.IdProducto == receta.Producto.IdProducto) && (todasLasRecetas[i].Ingrediente.IdIngrediente == receta.Ingrediente.IdIngrediente))
                    {
                        return "La receta ya existe";
                    }
                }
            }
            return "";     
        }//llave metodo
    } // llave clase
} // llave capa
