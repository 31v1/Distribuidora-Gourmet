/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;

namespace CapaEntidades
{
    public class Produccion
    {
        //Propiedades
        public int IdProduccion { get; set; }
        public Producto Producto  { get; set; }
        public int CantidadProducida  { get; set; }
        public DateTime FechaProduccion  { get; set; }
        public decimal  CostoProduccion  { get; set; }
        public int CantidadDisponible  { get; set; }

        //Constructores
        public Produccion (int id, Producto producto, int cantidadProducida, DateTime fechaProduccion, decimal costoProduccion)
        {
            IdProduccion = id;
            Producto = producto;
            CantidadProducida = cantidadProducida;
            FechaProduccion = fechaProduccion;
            CostoProduccion = costoProduccion;
            CantidadDisponible = CantidadProducida;

        }
        public Produccion() { }

    }//fin clase
}//fin capa
