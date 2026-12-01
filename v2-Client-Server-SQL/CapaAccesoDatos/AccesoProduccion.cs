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
    public class AccesoProduccion
    {

        //Cuenta las filas de la tabla Produccion con ese Id. Devuelve true si ya existe.
        public bool ExisteProduccion(int id)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT COUNT (*) FROM Produccion WHERE IdProduccion = @Id";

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
                throw new Exception("Error al verificar la producción: " + ex.Message, ex);
            }
        }

        //Guarda la producción y descuenta lo consumido de cada ingrediente todo dentro de una sola transacción si algo falla en el medio, deshace todo.
        public void GuardaProduccion(Produccion nuevaProduccion, List<RecetaProducto> recetas)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string queryProduccion = "INSERT INTO Produccion (IdProduccion, IdProducto, CantidadProducida, FechaProduccion, CostoProduccion, CantidadDisponible) " +
                                         "VALUES (@Id, @IdProducto, @CantidadProducida, @FechaProduccion, @CostoProduccion, @CantidadDisponible)";          // <-- guarda la producción en la tabla Produccion

                string queryDescuento = "UPDATE Ingrediente SET ExistenciaActual = ExistenciaActual - @Cantidad WHERE IdIngrediente = @IdIngrediente";      // <-- resta lo consumido a la existencia de un ingrediente    

                using (SqlConnection conn = conexionBD.ObtenerConexion())                   //<-- al salir de aqui, la conexión se cierra sola
                {
                    conn.Open();                                                           //<-- abre la conexión con la base de datos

                    // Todos los comandos comparten la misma transacción
                    SqlTransaction tx = conn.BeginTransaction();                          //<-- inicia la transacción: nada se guarda de verdad hasta el Commit

                    try
                    {
                        using (SqlCommand comando = new SqlCommand(queryProduccion, conn, tx))
                        {
                            comando.Parameters.AddWithValue("@Id", nuevaProduccion.IdProduccion);
                            comando.Parameters.AddWithValue("@IdProducto", nuevaProduccion.Producto.IdProducto);
                            comando.Parameters.AddWithValue("@CantidadProducida", nuevaProduccion.CantidadProducida);
                            comando.Parameters.AddWithValue("@FechaProduccion", nuevaProduccion.FechaProduccion);
                            comando.Parameters.AddWithValue("@CostoProduccion", nuevaProduccion.CostoProduccion);
                            comando.Parameters.AddWithValue("@CantidadDisponible", nuevaProduccion.CantidadDisponible);
                            comando.ExecuteNonQuery();                                  //<-- ejecuta el INSERT, todavía sin guardar de forma definitiva
                        }

                        foreach (RecetaProducto r in recetas)
                        {
                            decimal cantidadConsumida = r.CantidadRequerida * nuevaProduccion.CantidadProducida;            //<-- cuánto del ingrediente se consume en total

                            using (SqlCommand comando = new SqlCommand(queryDescuento, conn, tx))
                            {
                                comando.Parameters.AddWithValue("@Cantidad", cantidadConsumida);
                                comando.Parameters.AddWithValue("@IdIngrediente", r.Ingrediente.IdIngrediente);
                                comando.ExecuteNonQuery();                          //<-- resta la cantidad consumida a ExistenciaActual
                            }
                        }


                        tx.Commit();                                 //<-- si todo sale bien, se guarda producción y descuentos juntos
                    }
                    catch
                    {
                        tx.Rollback();                              //<-- si algo falla, rollback lo que se haya hecho
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar la producción: " + ex.Message, ex);
            }

        }

        public List<Produccion> ObtenerProducciones()
        {
            List<Produccion> lista = new List<Produccion>();

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT p.IdProduccion, pr.IdProducto, pr.NombreProducto, pr.Categoria, pr.PrecioVenta, pr.Activo, p.CantidadProducida, p.FechaProduccion, p.CostoProduccion, p.CantidadDisponible " +
                "FROM Produccion p " +
                "INNER JOIN Producto pr ON p.IdProducto = pr.IdProducto";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Producto producto = new Producto();
                                producto.IdProducto = reader.GetInt32(1);
                                producto.NombreProducto = reader.GetString(2);
                                producto.Categoria = reader.GetString(3);
                                producto.PrecioVenta = reader.GetDecimal(4);
                                producto.Activo = reader.GetBoolean(5);

                                Produccion produccion = new Produccion();
                                produccion.IdProduccion = reader.GetInt32(0);
                                produccion.Producto = producto;
                                produccion.CantidadProducida = reader.GetInt32(6);
                                produccion.FechaProduccion = reader.GetDateTime(7);
                                produccion.CostoProduccion = reader.GetDecimal(8);
                                produccion.CantidadDisponible = reader.GetInt32(9);

                                lista.Add(produccion);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar las producciones: " + ex.Message, ex);
            }

            return lista;
        }

        public Produccion ObtenerProduccionPorId(int id)
        {
            Produccion produccion = null;

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT p.IdProduccion, pr.IdProducto, pr.NombreProducto, pr.Categoria, pr.PrecioVenta, pr.Activo, p.CantidadProducida, p.FechaProduccion, p.CostoProduccion, p.CantidadDisponible " +
                               "FROM Produccion p " +
                               "INNER JOIN Producto pr ON p.IdProducto = pr.IdProducto " +
                               "WHERE p.IdProduccion = @Id";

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
                                Producto producto = new Producto();
                                producto.IdProducto = reader.GetInt32(1);
                                producto.NombreProducto = reader.GetString(2);
                                producto.Categoria = reader.GetString(3);
                                producto.PrecioVenta = reader.GetDecimal(4);
                                producto.Activo = reader.GetBoolean(5);

                                produccion = new Produccion();
                                produccion.IdProduccion = reader.GetInt32(0);
                                produccion.Producto = producto;
                                produccion.CantidadProducida = reader.GetInt32(6);
                                produccion.FechaProduccion = reader.GetDateTime(7);
                                produccion.CostoProduccion = reader.GetDecimal(8);
                                produccion.CantidadDisponible = reader.GetInt32(9);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la producción: " + ex.Message, ex);
            }

            return produccion;

        }






    }
}
