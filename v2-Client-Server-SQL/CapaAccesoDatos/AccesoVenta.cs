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
    public class AccesoVenta
    {
        // Guarda la venta y descuenta la cantidad de la producción, todo en una sola transacción.
        public void GuardaVenta(Venta nuevaVenta)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                string queryVenta = "INSERT INTO Venta (IdCliente, IdProduccion, IdCajero, Cantidad, FechaVenta, SubTotal, Impuesto, TotalVenta, TipoVenta) " +
                                    "VALUES (@IdCliente, @IdProduccion, @IdCajero, @Cantidad, @FechaVenta, @SubTotal, @Impuesto, @TotalVenta, @TipoVenta)";

                string queryDescuento = "UPDATE Produccion SET CantidadDisponible = CantidadDisponible - @Cantidad WHERE IdProduccion = @IdProduccion";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    conn.Open();

                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        using (SqlCommand comando = new SqlCommand(queryVenta, conn, tx))
                        {
                            comando.Parameters.AddWithValue("@IdCliente", nuevaVenta.Cliente.Id);
                            comando.Parameters.AddWithValue("@IdProduccion", nuevaVenta.Produccion.IdProduccion);
                            object idCajero = nuevaVenta.Cajero != null ? (object)nuevaVenta.Cajero.Id : DBNull.Value;      //si hay cajero, guarda su Id; si no, guarda DBNull.Value 
                            comando.Parameters.AddWithValue("@IdCajero", idCajero);                                         // que es el nulo que la base acepta en IdCajero                   
                            comando.Parameters.AddWithValue("@Cantidad", nuevaVenta.Cantidad);
                            comando.Parameters.AddWithValue("@FechaVenta", nuevaVenta.FechaVenta);
                            comando.Parameters.AddWithValue("@SubTotal", nuevaVenta.SubTotal);
                            comando.Parameters.AddWithValue("@Impuesto", nuevaVenta.Impuesto);
                            comando.Parameters.AddWithValue("@TotalVenta", nuevaVenta.TotalVenta);
                            comando.Parameters.AddWithValue("@TipoVenta", nuevaVenta.TipoVenta);
                            comando.ExecuteNonQuery();
                        }

                        using (SqlCommand comando = new SqlCommand(queryDescuento, conn, tx))
                        {
                            comando.Parameters.AddWithValue("@Cantidad", nuevaVenta.Cantidad);
                            comando.Parameters.AddWithValue("@IdProduccion", nuevaVenta.Produccion.IdProduccion);
                            comando.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar la venta: " + ex.Message, ex);
            }
        }

        public List<Venta> ObtenerVentas()
        {
            List<Venta> lista = new List<Venta>();

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT v.IdVenta, c.Nombre, ca.Nombre, pr.NombreProducto, v.Cantidad, v.FechaVenta, v.SubTotal, v.Impuesto, v.TotalVenta, v.TipoVenta " +
                               "FROM Venta v " +
                               "INNER JOIN Cliente c ON v.IdCliente = c.IdCliente " +
                               "INNER JOIN Produccion p ON v.IdProduccion = p.IdProduccion " +
                               "INNER JOIN Producto pr ON p.IdProducto = pr.IdProducto " +
                               "LEFT JOIN Cajero ca ON v.IdCajero = ca.IdCajero";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Cliente cliente = new Cliente();
                                cliente.Nombre = reader.GetString(1);

                                Cajero cajero = null;
                                if (!reader.IsDBNull(2))
                                {
                                    cajero = new Cajero();
                                    cajero.Nombre = reader.GetString(2);
                                }

                                Producto producto = new Producto();
                                producto.NombreProducto = reader.GetString(3);

                                Produccion produccion = new Produccion();
                                produccion.Producto = producto;

                                Venta venta = new Venta();
                                venta.IdVenta = reader.GetInt32(0);
                                venta.Cliente = cliente;
                                venta.Cajero = cajero;
                                venta.Produccion = produccion;
                                venta.Cantidad = reader.GetInt32(4);
                                venta.FechaVenta = reader.GetDateTime(5);
                                venta.SubTotal = reader.GetDecimal(6);
                                venta.Impuesto = reader.GetDecimal(7);
                                venta.TotalVenta = reader.GetDecimal(8);
                                venta.TipoVenta = reader.GetString(9);

                                lista.Add(venta);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar las ventas: " + ex.Message, ex);
            }

            return lista;
        }

        public List<Venta> ObtenerComprasCliente(int idCliente)
        {
            List<Venta> lista = new List<Venta>();

            try
            {
                Conexion conexionBD = new Conexion();

                string query = "SELECT v.IdVenta, pr.NombreProducto, pr.Categoria, v.Cantidad, v.FechaVenta, v.SubTotal, v.Impuesto, v.TotalVenta, v.TipoVenta, ca.Nombre " +
                               "FROM Venta v " +
                               "INNER JOIN Produccion p ON v.IdProduccion = p.IdProduccion " +
                               "INNER JOIN Producto pr ON p.IdProducto = pr.IdProducto " +
                               "LEFT JOIN Cajero ca ON v.IdCajero = ca.IdCajero " +
                               "WHERE v.IdCliente = @IdCliente";

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))
                    {
                        comando.Parameters.AddWithValue("@IdCliente", idCliente);
                        conn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Producto producto = new Producto();
                                producto.NombreProducto = reader.GetString(1);
                                producto.Categoria = reader.GetString(2);

                                Produccion produccion = new Produccion();
                                produccion.Producto = producto;

                                Cajero cajero = null;
                                if (!reader.IsDBNull(9))
                                {
                                    cajero = new Cajero();
                                    cajero.Nombre = reader.GetString(9);
                                }

                                Venta venta = new Venta();
                                venta.IdVenta = reader.GetInt32(0);
                                venta.Produccion = produccion;
                                venta.Cantidad = reader.GetInt32(3);
                                venta.FechaVenta = reader.GetDateTime(4);
                                venta.SubTotal = reader.GetDecimal(5);
                                venta.Impuesto = reader.GetDecimal(6);
                                venta.TotalVenta = reader.GetDecimal(7);
                                venta.TipoVenta = reader.GetString(8);
                                venta.Cajero = cajero;

                                lista.Add(venta);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar las compras: " + ex.Message, ex);
            }

            return lista;
        }




        }
    
}
