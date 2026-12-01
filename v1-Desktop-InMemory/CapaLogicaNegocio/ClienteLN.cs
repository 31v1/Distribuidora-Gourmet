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
    // Clase estática que valida clientes según las reglas de negocio
    public static class ClienteLN
    {
        // Retorna mensaje de error si la validación falla, o string vacío si todo esta bien
        public static string ValidarCliente (Cliente cliente)
        {
            if (!Validaciones.EsIdentificacionValida(cliente.Identificacion))
            {
                return "La identificacion del cliente no puede estar vacía o ser cero.";
            }

            if (ClienteDatos.ExisteIdentificacion(cliente.Identificacion))
            {
                return "La identificación ya está registrada en otro cliente.";
            }

            if (!Validaciones.EsNombreValido(cliente.Nombre))
            {
                return "El nombre del cliente no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }
            
            if (!Validaciones.EsNombreValido(cliente.Apellido))
            {
                return "El apellido del cliente no puede estar vacío o en blanco. Debe contener solo letras y espacios.";
            }

            if (!Validaciones.EsFechaValida(cliente.FechaNacimiento))
            {
                return "La fecha de nacimiento no debe ser mayor o igual al día actual.";
            }

            if (cliente.FechaRegistro > DateTime.Today)
            {
                return "La fecha de ingreso no puede ser en el futuro.";
            }
            return "";
        }

    }//llave clase
}//llave capa
