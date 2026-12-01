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
    public class AccesoProducto
    {
        public bool ExisteProducto(int id)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT COUNT (*) FROM Producto WHERE IdProducto = @Id";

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
                throw new Exception("Error al verificar el producto: " +ex.Message, ex);
            }
        }//llave metodo

        public void InsertarProducto(Producto nuevoProducto)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "INSERT INTO Producto (IdProducto, NombreProducto, Categoria, PrecioVenta, Activo) " + "VALUES (@Id, @Nombre, @Categoria, @Precio, @Activo)";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Id", nuevoProducto.IdProducto);
                        comando.Parameters.AddWithValue("@Nombre", nuevoProducto.NombreProducto);
                        comando.Parameters.AddWithValue("@Categoria", nuevoProducto.Categoria);
                        comando.Parameters.AddWithValue("@Precio", nuevoProducto.PrecioVenta);
                        comando.Parameters.AddWithValue("@Activo", nuevoProducto.Activo);

                        conn.Open();
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar el producto: " + ex.Message, ex);
            }
        }

        public List<Producto> ObtenerProductos()
        {
            List<Producto> lista = new List<Producto>();

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT IdProducto, NombreProducto, Categoria, PrecioVenta, Activo FROM Producto";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Producto productoLeido = new Producto();
                                productoLeido.IdProducto = reader.GetInt32(0);
                                productoLeido.NombreProducto = reader.GetString(1);
                                productoLeido.Categoria = reader.GetString(2);
                                productoLeido.PrecioVenta = reader.GetDecimal(3);
                                productoLeido.Activo = reader.GetBoolean(4);

                                lista.Add(productoLeido);
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar los productos: " + ex.Message, ex);
            }
            return lista;
        }


        public Producto ObtenerProductoPorId(int id)
        {
            Producto producto = null;

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT IdProducto, NombreProducto, Categoria, PrecioVenta, Activo FROM Producto WHERE IdProducto = @Id";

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
                                producto = new Producto();
                                producto.IdProducto = reader.GetInt32(0);
                                producto.NombreProducto = reader.GetString(1);
                                producto.Categoria = reader.GetString(2);
                                producto.PrecioVenta = reader.GetDecimal(3);
                                producto.Activo = reader.GetBoolean(4);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el producto: " + ex.Message, ex);
            }

            return producto;
        }
    
            


    }
}
