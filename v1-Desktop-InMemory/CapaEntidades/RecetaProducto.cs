/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;

namespace CapaEntidades
{
    public class RecetaProducto
    {
        //Propiedades
        public int IdRecetaProducto  { get; set; }
        public Producto Producto { get; set; }
        public Ingrediente Ingrediente { get; set; }
        public decimal CantidadRequerida { get; set; }

        //Constructores
        public RecetaProducto (int id, Producto producto, Ingrediente ingrediente, decimal cantidadRequerida)
        {
            IdRecetaProducto = id;
            Producto = producto;
            Ingrediente = ingrediente;
            CantidadRequerida = cantidadRequerida;
        }

        public RecetaProducto() { }

    }//fin clase
}//fin capa
