/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using System;

namespace CapaEntidades
{
    public class Persona
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }

        //Constructores
        public Persona (int id, string cedula, string nombre, string apellido, DateTime fechaNacimiento)
        {
            Id = id;
            Identificacion = cedula;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;            
        }

        public Persona() { }

        public virtual string ObtenerNombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }

        public string NombreCompleto
        {
            get { return ObtenerNombreCompleto(); }
        }


    }
}
