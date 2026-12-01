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
using System.Text;

namespace CapaLogicaNegocio
{
    public class LogicaCajero
    {
        private AccesoCajero acceso = new AccesoCajero();

        public void RegistrarCajero(Cajero nuevoCajero)
        {
            if (nuevoCajero == null)
                throw new Exception("El cajero no puede estar vacío.");

            if (!Validaciones.EsIntPositivo(nuevoCajero.Id))
                throw new Exception("El Id del cajero debe ser mayor a cero.");

            if (!Validaciones.EsIdentificacionValida(nuevoCajero.Identificacion))
                throw new Exception("La identificación debe contener solo números y ser mayor a cero.");

            if (!Validaciones.EsNombreValido(nuevoCajero.Nombre))
                throw new Exception("El nombre no puede estar vacío y solo puede contener letras y espacios.");

            if (!Validaciones.EsNombreValido(nuevoCajero.Apellido))
                throw new Exception("El apellido no puede estar vacío y solo puede contener letras y espacios.");

            if (!Validaciones.EsFechaValida(nuevoCajero.FechaNacimiento))
                throw new Exception("La fecha de nacimiento debe ser anterior a hoy.");

            if (!Validaciones.EsMayorDeEdad(nuevoCajero.FechaNacimiento))
                throw new Exception("El cajero debe ser mayor de edad.");

            if (!Validaciones.EsFechaNoFutura(nuevoCajero.FechaIngreso))
                throw new Exception("La fecha de ingreso no puede ser mayor al día actual.");

            if (nuevoCajero.FechaIngreso <= nuevoCajero.FechaNacimiento)
                throw new Exception("La fecha de ingreso debe ser posterior a la fecha de nacimiento.");

            if (acceso.ExisteCajero(nuevoCajero.Id))
                throw new Exception("Ya existe un cajero con ese Id.");

            if (acceso.ExisteIdentificacion(nuevoCajero.Identificacion))
                throw new Exception("Ya existe un cajero con esa identificación.");

            acceso.InsertarCajero(nuevoCajero);
        }
    }
}
