/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;

namespace CapaEntidades
{
    public class Venta
    {
        //Propiedades
        public int IdVenta { get; set; }
        public Cliente Cliente { get; set; }
        public Cajero Cajero { get; set; }
        public Produccion Produccion { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal TotalVenta { get; set; }
        public string TipoVenta { get; set; }

        //Constructores
        public Venta (int id, Cliente cliente, Cajero cajero, Produccion produccion, int cantidad, DateTime fechaVenta, decimal subTotal, decimal impuesto, decimal totalVenta)
        {
            IdVenta = id;
            Cliente = cliente;
            Cajero = cajero;
            Produccion = produccion;
            Cantidad = cantidad;
            FechaVenta = fechaVenta;
            SubTotal = subTotal;
            Impuesto = impuesto;
            TotalVenta = totalVenta;
            TipoVenta = "Interna";
        }

        public Venta() { }
       
    }//fin clase
}//fin capa
