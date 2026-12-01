/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using CapaEntidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace CapaAccesoDatos
{
    public class AccesoCajero
    {
        // Inserta un cajero nuevo en la tabla Cajero.
        public void InsertarCajero(Cajero nuevoCajero)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "INSERT INTO Cajero (IdCajero, Identificacion, Nombre, Apellido, FechaNacimiento, FechaIngreso) " +
                               "VALUES (@Id, @Identificacion, @Nombre, @Apellido, @FechaNacimiento, @FechaIngreso)";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))    // <-- // Une la consulta con la conexión.
                    {
                        comando.Parameters.AddWithValue("@Id", nuevoCajero.Id);     // <-- Llena cada hueco con el valor del objeto.
                        comando.Parameters.AddWithValue("@Identificacion", nuevoCajero.Identificacion);
                        comando.Parameters.AddWithValue("@Nombre", nuevoCajero.Nombre);
                        comando.Parameters.AddWithValue("@Apellido", nuevoCajero.Apellido);
                        comando.Parameters.AddWithValue("@FechaNacimiento", nuevoCajero.FechaNacimiento);
                        comando.Parameters.AddWithValue("@FechaIngreso", nuevoCajero.FechaIngreso);

                        conn.Open();                // <-- Abre la conexión real y ejecuta el INSERT. No devuelve filas.
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar el cajero: " + ex.Message, ex);
            }
        }

        // Indica si ya existe un cajero con esa identificación. Devuelve true si existe.
        public bool ExisteIdentificacion(string identificacion)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                // Cuenta las filas que tienen esa identificación.
                string query = "SELECT COUNT(*) FROM Cajero WHERE Identificacion = @Identificacion";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Identificacion", identificacion);
                        conn.Open();
                        int cantidad = Convert.ToInt32(comando.ExecuteScalar());    // ExecuteScalar devuelve una sola valor: el conteo.
                        return cantidad > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar la identificación: " + ex.Message, ex);
            }
        }

        // Indica si ya existe un cajero con ese Id. Devuelve true si existe.
        public bool ExisteCajero(int id)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                // Cuenta las filas con ese IdCajero. Como es llave primaria, el resultado es 0 o 1.
                string query = "SELECT COUNT(*) FROM Cajero WHERE IdCajero = @Id";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Id", id);
                        conn.Open();
                        int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                        return cantidad > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar el cajero: " + ex.Message, ex);
            }
        }

        // Trae todos los cajeros de la tabla y los devuelve en una lista.
        public List<Cajero> ObtenerCajeros()
        {
            List<Cajero> lista = new List<Cajero>();

            try
            {
                Conexion conexionBD = new Conexion();

                // Columnas en el mismo orden que se leen abajo: 0 a 5.
                string query = "SELECT IdCajero, Identificacion, Nombre, Apellido, FechaNacimiento, FechaIngreso FROM Cajero";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        // El lector recorre las filas una por una.
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())               // <-- Read() avanza a la siguiente fila y devuelve false cuando ya no hay más.
                            {
                                Cajero cajeroLeido = new Cajero();          // <-- Crea un cajero vacío y lo llena con los valores de la fila actual.
                                cajeroLeido.Id = reader.GetInt32(0);
                                cajeroLeido.Identificacion = reader.GetString(1);
                                cajeroLeido.Nombre = reader.GetString(2);
                                cajeroLeido.Apellido = reader.GetString(3);
                                cajeroLeido.FechaNacimiento = reader.GetDateTime(4);
                                cajeroLeido.FechaIngreso = reader.GetDateTime(5);

                                lista.Add(cajeroLeido);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar los cajeros: " + ex.Message, ex);
            }

            return lista;
        }

    }//cierre clase
}
        



