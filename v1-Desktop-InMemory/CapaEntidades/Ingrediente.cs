/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */
using System; //Importa funcionalidades básicas

namespace CapaEntidades //Agrupa la clase en la capa
{
    public class Ingrediente
    {
        //Propiedades
        public int IdIngrediente { get; set; }
        public string NombreIngrediente {get; set;}
        public string UnidadDeMedida { get; set; }
        public decimal ExistenciaActual { get; set; }
        public decimal CostoUnitario { get; set; }

        //Constructor con parametros
        public Ingrediente(int id, string nombre, string medida, decimal existencia, decimal costo)
        {
            IdIngrediente = id;
            NombreIngrediente = nombre;
            UnidadDeMedida = medida;
            ExistenciaActual = existencia;
            CostoUnitario = costo;
        }

        //Constructor vacio
        public Ingrediente() { }

    } //llave clase final
} //llave namespace final
