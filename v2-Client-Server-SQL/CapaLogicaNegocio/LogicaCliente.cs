/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace CapaLogicaNegocio
{
    public class LogicaCliente
    {
        private AccesoCliente acceso = new AccesoCliente();

        public void RegistrarCliente(Cliente nuevoCliente)
        {
            if (nuevoCliente == null)
                throw new Exception("El cliente no puede estar vacío.");

            if (!Validaciones.EsIntPositivo(nuevoCliente.Id))
                throw new Exception("El Id del cliente debe ser mayor a cero.");

            if (!Validaciones.EsIdentificacionValida(nuevoCliente.Identificacion))
                throw new Exception("La identificación debe contener solo números y ser mayor a cero.");

            if (!Validaciones.EsNombreValido(nuevoCliente.Nombre))
                throw new Exception("El nombre no puede estar vacío y solo puede contener letras y espacios.");

            if (!Validaciones.EsNombreValido(nuevoCliente.Apellido))
                throw new Exception("El apellido no puede estar vacío y solo puede contener letras y espacios.");

            if (!Validaciones.EsFechaValida(nuevoCliente.FechaNacimiento))
                throw new Exception("La fecha de nacimiento debe ser anterior a hoy.");

            if (!Validaciones.EsFechaNoFutura(nuevoCliente.FechaRegistro))
                throw new Exception("La fecha de registro no puede ser mayor al día actual.");

            if (acceso.ExisteCliente(nuevoCliente.Id))
                throw new Exception("Ya existe un cliente con ese Id.");

            if (acceso.ExisteIdentificacion(nuevoCliente.Identificacion))
                throw new Exception("Ya existe un cliente con esa identificación.");

            acceso.InsertarCliente(nuevoCliente);
        }

        public Cliente ValidarClienteActivo(int id)
        {
            if (!Validaciones.EsIntPositivo(id))
                throw new Exception("El Id del cliente debe ser mayor a cero.");

            Cliente cliente = acceso.ObtenerClientePorId(id);

            if (cliente == null)
                throw new Exception("El cliente no existe.");

            if (!cliente.Activo)
                throw new Exception("El cliente está inactivo.");

            return cliente;

        }






    }
}
