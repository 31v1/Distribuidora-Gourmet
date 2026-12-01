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
    public static class ProduccionLN
    {
        public static string ValidarProduccion(Produccion produccion)
        {
            Producto productoEncontrado = ProductoDatos.BuscarPorId(produccion.Producto.IdProducto);

            if (productoEncontrado == null)
            {
                return "El producto no está registrado.";
            }
            if (!productoEncontrado.Activo)
            {
                return "El producto no está activo.";
            }

            if (!Validaciones.EsIntPositivo(produccion.CantidadProducida))
            {
                return "La cantidad debe ser mayor a cero.";
            }

            if (!Validaciones.EsFechaNoFutura(produccion.FechaProduccion))
            {
                return "La fecha de producción no debe ser mayor al día actual.";
            }

            RecetaProducto[] recetasDelProducto = RecetaProductoDatos.ObtenerRecetasPorProducto(produccion.Producto.IdProducto);

            // Validar que existen recetas para el producto
            if (recetasDelProducto.Length == 0)
            {
                return "El producto debe tener al menos una receta registrada.";
            }

            // Validar que hay ingredientes suficientes para todas las recetas
            decimal costoTotal = 0;

            for (int i = 0; i < recetasDelProducto.Length; i++)
            {
                // Calcular la cantidad de ingrediente necesaria
                decimal cantidadNecesaria = (recetasDelProducto[i].CantidadRequerida) * (produccion.CantidadProducida);

                // Buscar el ingrediente en el inventario
                Ingrediente ingredienteEncontrado = IngredienteDatos.BuscarPorId(recetasDelProducto[i].Ingrediente.IdIngrediente);

                // Validar que el ingrediente existe
                if (ingredienteEncontrado == null)
                {
                    return "El ingrediente no está registrado en el sistema.";
                }

                //Verificar si hay suficiente en stock
                if (ingredienteEncontrado.ExistenciaActual < cantidadNecesaria)
                {
                    return "No hay suficiente ingrediente para la preparación.";
                }

                decimal costoIngrediente = (recetasDelProducto[i].CantidadRequerida) * (ingredienteEncontrado.CostoUnitario) * (produccion.CantidadProducida);
                costoTotal += costoIngrediente;

                IngredienteDatos.ActualizarExistencia(ingredienteEncontrado.IdIngrediente, cantidadNecesaria);
            }
            produccion.CostoProduccion = costoTotal;

            return "";

        }//llave metodo
    }// llave clase
}//llave capa
