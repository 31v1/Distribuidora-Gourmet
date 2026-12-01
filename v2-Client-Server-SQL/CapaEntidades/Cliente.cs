/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using System;

namespace CapaEntidades
{
    public class Cliente : Persona
    {
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }

        //Constructores
        public Cliente(int id, string cedula, string nombre, string apellido, DateTime fechaNacimiento, DateTime fechaRegistro, bool activo = true) // Si en el futuro se ocupara crear un cliente inactivo, se puede enviar false
            : base(id, cedula, nombre, apellido,fechaNacimiento)
        {
            FechaRegistro = fechaRegistro;
            Activo = activo;
        }

        public Cliente() { }

        public override string ObtenerNombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }
    }
}
