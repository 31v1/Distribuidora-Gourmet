/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */

using System;
namespace CapaEntidades
{
    public class Ingrediente
    {
        //Propiedades
        public int IdIngrediente { get; set; }
        public string NombreIngrediente { get; set; }
        public string UnidadMedida { get; set; }
        public decimal ExistenciaActual { get; set; }
        public decimal CostoUnitario { get; set; }

        //Constructor con parametros
        public Ingrediente(int id, string nombre, string medida, decimal existencia, decimal costo)
        {
            IdIngrediente = id;
            NombreIngrediente = nombre;
            UnidadMedida = medida;
            ExistenciaActual = existencia;
            CostoUnitario = costo;
        }

        //Constructor vacio
        public Ingrediente() { }
    }
}
