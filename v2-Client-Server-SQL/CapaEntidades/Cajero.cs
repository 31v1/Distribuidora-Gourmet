/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using System;

namespace CapaEntidades
{
    public class Cajero : Persona
    {
        //Propiedades
        public DateTime FechaIngreso { get; set; }

        //Constructores
        public Cajero(int id, string cedula, string nombre, string apellido, DateTime fechaNacimiento, DateTime fechaIngreso) 
            : base(id, cedula, nombre, apellido, fechaNacimiento) //  <-- Solo los datos de Persona
        {
            FechaIngreso = fechaIngreso;                           //  <-- Solo los datos de Cajero
        }

        public Cajero() { }

        public override string ObtenerNombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }
    }
}
