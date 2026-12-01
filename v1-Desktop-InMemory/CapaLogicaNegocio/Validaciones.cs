/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;
using System.Text.RegularExpressions;

namespace CapaLogicaNegocio
{
    // Clase estática que centraliza métodos de validación reutilizables. Utilizados por CapaLogicaNegocio para validar datos de todas las entidades
    public static class Validaciones
    {
        // Valida que un string no sea nulo ni vacío
        public static bool EsStringValido(string valor)
        {
            return !string.IsNullOrWhiteSpace(valor);
        }

        // Valida que se usen letras y espacios.
        public static bool EsNombreValido (string nombre)
        {
            return (!string.IsNullOrWhiteSpace(nombre)) && (Regex.IsMatch(nombre, @"^[\p{L} ]+$"));
        }
        
         // Valida que un decimal sea mayor o igual a cero
        public static bool EsDecimalNoNegativo (decimal numero)
        {
            return (numero >= 0);
        }

        // Valida que un decimal sea mayor a cero
        public static bool EsDecimalPositivo (decimal numero)
        {
            return (numero > 0);
        }

        //Valida que un int sea mayor a cero
        public static bool EsIntPositivo(int numero)
        {
            return numero > 0;
        }

        // Valida que una fecha sea anterior a hoy
        public static bool EsFechaValida(DateTime fecha)
        {
            return (fecha < DateTime.Today);
        }

        // Valida que una persona sea mayor o igual a 18 años
        public static bool EsMayorDeEdad(DateTime fechaNacimiento)
        {
            DateTime hoy = DateTime.Today;
            int edad = hoy.Year - fechaNacimiento.Year;
            return edad >= 18;
        }

        // Segun la informacion de https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/strings/ y https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions el uso de System.Text.RegularExpressions es el método estándar de la industria para validar formatos de texto numérico sin alterar su tipo de dato original.
        public static bool EsIdentificacionValida(string identificacion)
        {
            // 1. Que no quede vacía
            if (string.IsNullOrWhiteSpace(identificacion))
                return false;

            // 2. Que contenga solo números (esto asegura que al evaluarlo sea mayor o igual a cero)
            // Regex ^[0-9]+$ para permitir solo dígitos
            if (!System.Text.RegularExpressions.Regex.IsMatch(identificacion, @"^[0-9]+$"))
                return false;

            // 3. Que sea mayor a cero (evita que envíen "0", "000", etc. Si se quitan los ceros a la izquierda y el string queda vacío, significa que era solo ceros.
            if (identificacion.TrimStart('0') == "")
                return false;

            return true;
        }

        public static bool EsFechaNoFutura (DateTime fecha)
        {
            return fecha <= DateTime.Today;
        }  

    } // fin clase
}//fin capa
