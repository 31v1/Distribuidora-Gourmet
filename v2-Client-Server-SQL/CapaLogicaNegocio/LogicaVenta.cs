/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */

using CapaAccesoDatos;
using CapaEntidades;
using System;

namespace CapaLogicaNegocio
{
    public class LogicaVenta
    {
        private AccesoVenta acceso = new AccesoVenta();
        private AccesoCliente accesoCliente = new AccesoCliente();
        private AccesoProduccion accesoProduccion = new AccesoProduccion();

        // Orquesta el registro de una venta interna: valida datos, cliente y producción, calcula montos y guarda.
        public void RegistrarVenta(Venta nuevaVenta)
        {
            ValidarDatosVenta(nuevaVenta);
            ValidarCliente(nuevaVenta);
            Produccion produccion = ValidarProduccion(nuevaVenta);
            CalcularMontos(nuevaVenta, produccion);
            nuevaVenta.TipoVenta = "Interna";
            acceso.GuardaVenta(nuevaVenta);
        }

        // Revisa que la venta tenga datos válidos: no nula, cantidad positiva, fecha no futura y cajero asignado.
        private void ValidarDatosVenta(Venta nuevaVenta)
        {
            if (nuevaVenta == null)
                throw new Exception("La venta no puede estar vacía.");

            if (!Validaciones.EsIntPositivo(nuevaVenta.Cantidad))
                throw new Exception("La cantidad debe ser mayor a cero.");

            if (!Validaciones.EsFechaNoFutura(nuevaVenta.FechaVenta))
                throw new Exception("La fecha de venta no debe ser mayor al día actual.");

            if (nuevaVenta.Cajero == null)
                throw new Exception("Debe seleccionar un cajero para una venta interna.");
        }

        // Revisa que el cliente exista y esté activo.
        private void ValidarCliente(Venta nuevaVenta)
        {
            if (nuevaVenta.Cliente == null)
                throw new Exception("Debe seleccionar un cliente.");

            Cliente cliente = accesoCliente.ObtenerClientePorId(nuevaVenta.Cliente.Id);

            if (cliente == null)
                throw new Exception("El cliente seleccionado no existe.");

            if (!cliente.Activo)
                throw new Exception("El cliente seleccionado está inactivo.");
        }

        // Revisa que la producción exista, que su producto esté activo y que haya disponibilidad suficiente.
        private Produccion ValidarProduccion(Venta nuevaVenta)
        {
            if (nuevaVenta.Produccion == null)
                throw new Exception("Debe seleccionar una producción.");

            Produccion produccion = accesoProduccion.ObtenerProduccionPorId(nuevaVenta.Produccion.IdProduccion);

            if (produccion == null)
                throw new Exception("La producción seleccionada no existe.");

            if (!produccion.Producto.Activo)
                throw new Exception("El producto de esta producción está inactivo.");

            if (nuevaVenta.Cantidad > produccion.CantidadDisponible)
                throw new Exception("No hay suficiente disponibilidad. Disponible: " + produccion.CantidadDisponible);

            return produccion;
        }

        // Calcula SubTotal (cantidad por precio), Impuesto (13% del SubTotal) y TotalVenta (SubTotal más Impuesto).
        private void CalcularMontos(Venta nuevaVenta, Produccion produccion)
        {
            nuevaVenta.SubTotal = nuevaVenta.Cantidad * produccion.Producto.PrecioVenta;
            nuevaVenta.Impuesto = nuevaVenta.SubTotal * 0.13m;
            nuevaVenta.TotalVenta = nuevaVenta.SubTotal + nuevaVenta.Impuesto;
        }

        public void RegistrarPedido(Venta nuevoPedido)
        {
            if (nuevoPedido == null)
                throw new Exception("El pedido no puede estar vacío.");

            if (!Validaciones.EsIntPositivo(nuevoPedido.Cantidad))
                throw new Exception("La cantidad debe ser mayor a cero.");

            if (!Validaciones.EsFechaNoFutura(nuevoPedido.FechaVenta))
                throw new Exception("La fecha de venta no debe ser mayor al día actual.");

            ValidarCliente(nuevoPedido);
            Produccion produccion = ValidarProduccion(nuevoPedido);
            CalcularMontos(nuevoPedido, produccion);

            nuevoPedido.Cajero = null;
            nuevoPedido.TipoVenta = "En Línea";
            acceso.GuardaVenta(nuevoPedido);


        }











    }


}
