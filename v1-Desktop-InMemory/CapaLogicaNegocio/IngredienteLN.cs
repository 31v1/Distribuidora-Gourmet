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
    //Clase estática que valida ingredientes según las reglas de negocio
    public static class IngredienteLN 
    {
        // Retorna mensaje de error si la validación falla, o string vacío si todo sale OK
        public static string ValidarIngrediente(Ingrediente ingrediente)
        {
            if (!Validaciones.EsNombreValido(ingrediente.NombreIngrediente))
            {
                return "El nombre del ingrediente no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }

            if (!Validaciones.EsStringValido(ingrediente.UnidadDeMedida))
            {
                return "La unidad de medida no puede estar vacía.";
            }

            if (!Validaciones.EsDecimalNoNegativo(ingrediente.ExistenciaActual))
            {
                return "La existencia no puede ser negativa.";
            }
            if (!Validaciones.EsDecimalPositivo(ingrediente.CostoUnitario))
            {
                return "El costo unitario debe ser mayor a cero.";
            }
            return "";
        }

    }//llave clase
}//llave capa
