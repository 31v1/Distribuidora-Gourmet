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
    public class AccesoRecetaProducto
    {
        public bool ExisteReceta(int idProducto, int idIngrediente)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT COUNT (*) FROM RecetaProducto WHERE IdProducto = @IdProducto AND IdIngrediente = @IdIngrediente";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@IdProducto", idProducto);
                        comando.Parameters.AddWithValue("@IdIngrediente", idIngrediente);
                        conn.Open();
                        int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                        return cantidad > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar la receta: " + ex.Message, ex);
            }
        }

        public void InsertarReceta (RecetaProducto nuevaReceta)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string query = "INSERT INTO RecetaProducto (IdRecetaProducto, IdProducto, IdIngrediente, CantidadRequerida) " + "VALUES (@Id, @IdProducto, @IdIngrediente, @Cantidad)";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@Id", nuevaReceta.IdRecetaProducto);
                        comando.Parameters.AddWithValue("@IdProducto", nuevaReceta.Producto.IdProducto);
                        comando.Parameters.AddWithValue("@IdIngrediente", nuevaReceta.Ingrediente.IdIngrediente);
                        comando.Parameters.AddWithValue("@Cantidad", nuevaReceta.CantidadRequerida);

                        conn.Open();
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar la receta: " + ex.Message, ex);
            }
        }

        public bool ExisteIdReceta(int id)
        {
            try
            {
                //Llamando la conexion
                Conexion conexionBD = new Conexion();

                //Haciendo el SELECT
                string query = "SELECT COUNT (*) FROM RecetaProducto WHERE IdRecetaProducto = @Id";


                using (SqlConnection conn = conexionBD.ObtenerConexion()) // <-- crea el objeto de conexión y se asegura de cerrarlo al final 
                {
                    SqlCommand comando = new SqlCommand(query, conn);    // <-- Empaquetando la consulta SQL y la conexion
                    comando.Parameters.AddWithValue("@Id", id);            // <-- AddWithValue guarda dentro del comando el valor de id para el hueco @Id
                    conn.Open();
                    int cantidad = Convert.ToInt32(comando.ExecuteScalar()); //Cuenta cuántas filas tienen ese Id. Como el Id es llave primaria, el resultado es 0 o 1.
                    return cantidad > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar la receta: " + ex.Message, ex);
            }
        }

        public List<RecetaProducto> ObtenerRecetas()
        {
            List<RecetaProducto> lista = new List<RecetaProducto>();

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT r.IdRecetaProducto, p.IdProducto, p.NombreProducto, p.Categoria, p.PrecioVenta, p.Activo, i.IdIngrediente, i.NombreIngrediente, i.UnidadMedida, i.ExistenciaActual, i.CostoUnitario, r.CantidadRequerida " +
                               "FROM RecetaProducto r " +
                               "INNER JOIN Producto p ON r.IdProducto = p.IdProducto " +
                               "INNER JOIN Ingrediente i ON r.IdIngrediente = i.IdIngrediente";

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

                                Ingrediente ingrediente = new Ingrediente();
                                ingrediente.IdIngrediente = reader.GetInt32(6);
                                ingrediente.NombreIngrediente = reader.GetString(7);
                                ingrediente.UnidadMedida = reader.GetString(8);
                                ingrediente.ExistenciaActual = reader.GetDecimal(9);
                                ingrediente.CostoUnitario = reader.GetDecimal(10);

                                RecetaProducto receta = new RecetaProducto();
                                receta.IdRecetaProducto = reader.GetInt32(0);
                                receta.Producto = producto;
                                receta.Ingrediente = ingrediente;
                                receta.CantidadRequerida = reader.GetDecimal(11);

                                lista.Add(receta);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar las recetas: " + ex.Message, ex);
            }

            return lista;
        }




    }//llave clase
}//llave espacio
