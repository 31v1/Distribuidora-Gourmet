/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */

namespace CapaEntidades
{
    public class Producto
    {
        //Propiedades
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string Categoria { get; set; }
        public decimal PrecioVenta { get; set; }
        public bool Activo { get; set; }

        //Constructores
        public Producto(int id, string nombre, string categoria, decimal precio)
        {
            IdProducto = id;
            NombreProducto = nombre;
            Categoria = categoria;
            PrecioVenta = precio;
            Activo = true;
        }

        public Producto() { }
    }
}
