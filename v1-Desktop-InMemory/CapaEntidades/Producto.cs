/*
 *UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;

namespace CapaEntidades
{
    public class Producto
    {
        //Propiedades
        public int IdProducto  { get; set; }
        public string NombreProducto  { get; set; }
        public string Categoria  { get; set; }
        public decimal PrecioVenta  { get; set; }
        public bool Activo  { get; set; }

        //Constructores
        public Producto (int id, string nombre, string categoria, decimal precio)
        {
            IdProducto = id;
            NombreProducto = nombre;
            Categoria = categoria;
            PrecioVenta = precio;
            Activo = true;
        }

        public Producto() { }

    }//final clase
}//final namespace