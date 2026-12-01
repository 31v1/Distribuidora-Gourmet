/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;

namespace CapaEntidades
{
    public class Cliente
    {
        //Propiedades
        public int IdCliente { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        //Constructores
        public Cliente(int id, string cedula, string nombre, string apellido, DateTime fechaNacimiento, DateTime fechaRegistro)
        {
            IdCliente = id;
            Identificacion = cedula;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            FechaRegistro = fechaRegistro;
            Activo = true;
        }

        public Cliente() { }

    }//fin clase
}// fin capa
