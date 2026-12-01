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
using System.Text;

namespace CapaAccesoDatos
{
    public class AccesoCliente
    {
        public void InsertarCliente(Cliente nuevoCliente)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "INSERT INTO Cliente (IdCliente, Identificacion, Nombre, Apellido, FechaNacimiento, FechaRegistro, Activo) " +
                               "VALUES (@Id, @Identificacion, @Nombre, @Apellido, @FechaNacimiento, @FechaRegistro, @Activo)";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Id", nuevoCliente.Id);
                        comando.Parameters.AddWithValue("@Identificacion", nuevoCliente.Identificacion);
                        comando.Parameters.AddWithValue("@Nombre", nuevoCliente.Nombre);
                        comando.Parameters.AddWithValue("@Apellido", nuevoCliente.Apellido);
                        comando.Parameters.AddWithValue("@FechaNacimiento", nuevoCliente.FechaNacimiento);
                        comando.Parameters.AddWithValue("@FechaRegistro", nuevoCliente.FechaRegistro);
                        comando.Parameters.AddWithValue("@Activo", nuevoCliente.Activo);

                        conn.Open();
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar el cliente: " + ex.Message, ex);
            }
        }

        public bool ExisteCliente(int id)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT COUNT(*) FROM Cliente WHERE IdCliente = @Id";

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
                throw new Exception("Error al verificar el cliente: " + ex.Message, ex);
            }
        }

        public bool ExisteIdentificacion(string identificacion)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT COUNT(*) FROM Cliente WHERE Identificacion = @Identificacion";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Identificacion", identificacion);
                        conn.Open();
                        int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                        return cantidad > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar la identificación del cliente: " + ex.Message, ex);
            }
        }

        public List<Cliente> ObtenerClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT IdCliente, Identificacion, Nombre, Apellido, FechaNacimiento, FechaRegistro, Activo FROM Cliente";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Cliente clienteLeido = new Cliente();
                                clienteLeido.Id = reader.GetInt32(0);
                                clienteLeido.Identificacion = reader.GetString(1);
                                clienteLeido.Nombre = reader.GetString(2);
                                clienteLeido.Apellido = reader.GetString(3);
                                clienteLeido.FechaNacimiento = reader.GetDateTime(4);
                                clienteLeido.FechaRegistro = reader.GetDateTime(5);
                                clienteLeido.Activo = reader.GetBoolean(6);

                                lista.Add(clienteLeido);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar los clientes: " + ex.Message, ex);
            }

            return lista;
        }

        public Cliente ObtenerClientePorId(int id)
        {
            Cliente cliente = null;

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT IdCliente, Identificacion, Nombre, Apellido, FechaNacimiento, FechaRegistro, Activo FROM Cliente WHERE IdCliente = @Id";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Id", id);
                        conn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cliente = new Cliente();
                                cliente.Id = reader.GetInt32(0);
                                cliente.Identificacion = reader.GetString(1);
                                cliente.Nombre = reader.GetString(2);
                                cliente.Apellido = reader.GetString(3);
                                cliente.FechaNacimiento = reader.GetDateTime(4);
                                cliente.FechaRegistro = reader.GetDateTime(5);
                                cliente.Activo = reader.GetBoolean(6);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el cliente: " + ex.Message, ex);
            }

            return cliente;
        }




        }
}
