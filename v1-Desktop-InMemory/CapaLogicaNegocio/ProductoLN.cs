/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;
using CapaAccesoDatos;
using CapaEntidades;

namespace CapaLogicaNegocio
{
    //Clase estática que valida productos según las reglas de negocio
    public static class ProductoLN
    {
        //Retorna mensaje de error si la validación falla, o string vacío si todo es OK.
        public static string ValidarProducto (Producto producto)
        {
            if (!Validaciones.EsNombreValido(producto.NombreProducto))
            {
                return "El nombre del producto no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }

            if (!Validaciones.EsStringValido(producto.Categoria))
            {
                return "La categoria no puede estar vacía.";
            } 

            if (!Validaciones.EsDecimalPositivo(producto.PrecioVenta))
            {
                return "El precio de venta debe ser mayor a cero.";
            }
            return "";
        }

    }//fin clase
}//fin capa
