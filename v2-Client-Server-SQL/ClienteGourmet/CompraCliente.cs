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
    // Representa una compra del cliente que se muestra en la pantalla Mis compras.
    // Cada objeto corresponde a una fila que el servidor devuelve para CONSULTAR_COMPRAS.
    public class CompraCliente
    {
        public string Producto { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public string Fecha { get; set; }
        public string Total { get; set; }
        public string TipoVenta { get; set; }
        public string Cajero { get; set; }
    }
}
