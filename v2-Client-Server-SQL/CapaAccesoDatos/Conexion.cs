/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace CapaAccesoDatos
{
    public class Conexion
    {
        // La cadena se lee del App.config del servidor, por el nombre GourmetBD
        private readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["GourmetBD"].ConnectionString;

        // Este método entrega la conexión lista para usar
        public SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            return conexion;
        }
    }

}