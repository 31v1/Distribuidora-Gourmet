/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using System;
using System.Collections.Generic;
using System.Text;

namespace ClienteGourmet
{
    // Representa un producto de la lista que se carga en el combo de Nuevo pedido.
    // Guarda el Id de producción, el nombre, la categoría, las unidades disponibles y el precio.
    public class ProductoDisponible
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public int Disponibles { get; set; }
        public decimal Precio { get; set; }
    }
}
