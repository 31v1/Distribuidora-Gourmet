/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using CapaAccesoDatos;
using CapaEntidades;
using System;

namespace CapaLogicaNegocio
{
    public static class VentaLN
    {
        public static string ValidarVenta(Venta venta)
        {
            Cliente clienteEncontrado = ClienteDatos.BuscarPorId(venta.Cliente.IdCliente);

            if (clienteEncontrado == null)
            {
                return "Error: El cliente debe estar previamente registrado.";
            }
            if (!clienteEncontrado.Activo)
            {
                return "Error: El cliente debe estar activo.";
            }

            Cajero cajeroEncontrado = CajeroDatos.BuscarPorId(venta.Cajero.IdCajero);

            if (cajeroEncontrado == null)
            {
                return "Error: El cajero debe estar previamente registrado.";
            }

            Produccion produccionEncontrada = ProduccionDatos.BuscarPorId(venta.Produccion.IdProduccion);
            if (produccionEncontrada == null)
            {
                return "Error: La producción debe estar previamente registrada";
            }

            if (produccionEncontrada.Producto == null)
            {
                return "Error: El producto asociado a la producción no existe.";
            }

            if (produccionEncontrada.CantidadDisponible <= 0)
            {
                return "Error: No hay cantidad disponible de esta producción para vender.";
            }

            if (!Validaciones.EsIntPositivo(venta.Cantidad))
            {
                return "Error: La cantidad de venta debe ser mayor a cero.";
            }

            if (venta.Cantidad > produccionEncontrada.CantidadDisponible)
            {
                return "Error: No hay suficiente cantidad disponible para esta venta.";
            }

            if (!Validaciones.EsFechaNoFutura(venta.FechaVenta))
            {
                return "Error: La fecha de venta no puede ser mayor al día actual.";
            }

            decimal subTotal = venta.Cantidad * produccionEncontrada.Producto.PrecioVenta;
            decimal impuesto = subTotal * 0.13m; // << agregar m para que el compilador entienda: "este número es tipo decimal, no double".
            decimal TotalVenta = subTotal + impuesto;

            //Guardando las variables locales EN EL objeto
            venta.SubTotal = subTotal;
            venta.Impuesto = impuesto;
            venta.TotalVenta = TotalVenta;

            ProduccionDatos.ActualizarCantidadDisponible(venta.Produccion.IdProduccion, venta.Cantidad);

            return "";
        }//llave metodo

    }//llave clase
}//llave capa
