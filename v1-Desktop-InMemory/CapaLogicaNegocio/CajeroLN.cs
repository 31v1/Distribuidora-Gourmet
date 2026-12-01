/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;
using CapaAccesoDatos;
using CapaEntidades;


namespace CapaLogicaNegocio
{
    //Clase estática que valida cajeros según las reglas de negocio
    public static class CajeroLN
    {
        //Retorna mensaje de error si la validación falla, o string vacío si todo es OK.
        public static string ValidarCajero (Cajero cajero)
        {
            if (!Validaciones.EsIdentificacionValida(cajero.Identificacion)) 
            {
                return "La identificación no puede quedar vacía o ser cero.";
            }

            if (CajeroDatos.ExisteIdentificacion(cajero.Identificacion))
            {
                return "La identificación ya está registrada en otro cajero.";
            }

            if (!Validaciones.EsNombreValido(cajero.Nombre))
            {
                return "El nombre del cajero no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }

            if (!Validaciones.EsNombreValido(cajero.Nombre))
            {
                return "El nombre del cajero no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }

            if (!Validaciones.EsNombreValido(cajero.Apellido))
            {
                return "El apellido del cajero no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }

            if (!Validaciones.EsFechaValida(cajero.FechaNacimiento))
            {
                return "La fecha de nacimiento no debe ser mayor o igual al día actual.";
            }

            if (!Validaciones.EsMayorDeEdad(cajero.FechaNacimiento))
            {
                return "La persona debe ser mayor de edad (18 años o más).";
            }

            if (cajero.FechaIngreso < cajero.FechaNacimiento)
            {
                return "La fecha de ingreso no puede ser antes de la fecha de nacimiento.";
            }

            if (cajero.FechaIngreso > DateTime.Today)
            {
                return "La fecha de ingreso no puede ser en el futuro.";
            }
            return "";
        }

    }//llave clase
}//llave capa
