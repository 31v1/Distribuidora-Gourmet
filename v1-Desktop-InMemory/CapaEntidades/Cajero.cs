/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;

namespace CapaEntidades
{
    public class Cajero
    {
        //Propiedades
        public int IdCajero { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }

        //Constructores
        public Cajero (int id, string cedula, string nombre, string apellido, DateTime fechaNacimiento, DateTime fechaIngreso)
        {
            IdCajero = id;
            Identificacion = cedula;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            FechaIngreso = fechaIngreso;
        }

        public Cajero() { }

    }//fin clase
}//fin capa
