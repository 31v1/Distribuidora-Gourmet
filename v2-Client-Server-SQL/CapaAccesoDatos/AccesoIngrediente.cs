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
    public class AccesoIngrediente
    {

/*
 * Basado en las practicas de: El Profe Tech. (2025, 11 de agosto). Insertar datos en sql server desde c sharp con parametros | Insertar en C# usando parametros [Video]. YouTube. https://www.youtube.com/watch?v=IyxPbdWob_4
 */
        public void InsertarIngrediente(Ingrediente nuevoIngrediente)
        {
            try
            {
                //Llamando a la conexion
                Conexion conexionBD = new Conexion();

                //Haciendo el INSERT con parametros
                string query = "INSERT INTO Ingrediente (IdIngrediente, NombreIngrediente, UnidadMedida, ExistenciaActual, CostoUnitario) " + "VALUES (@Id, @Nombre, @Unidad, @Existencia, @Costo)";

                //Abriendo la conexion y ejecutando
                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    SqlCommand comando = new SqlCommand(query, conn);

                    //Pasando los datos del objeto a SQL
                    comando.Parameters.AddWithValue("@Id", nuevoIngrediente.IdIngrediente);
                    comando.Parameters.AddWithValue("@Nombre", nuevoIngrediente.NombreIngrediente);
                    comando.Parameters.AddWithValue("@Unidad", nuevoIngrediente.UnidadMedida);
                    comando.Parameters.AddWithValue("@Existencia", nuevoIngrediente.ExistenciaActual);
                    comando.Parameters.AddWithValue("@Costo", nuevoIngrediente.CostoUnitario);

                    conn.Open();
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar el ingrediente: " + ex.Message, ex);
            }
        }

        public List<Ingrediente> ObtenerIngredientes()
        {
            List<Ingrediente> lista = new List<Ingrediente>();  // <-- lista vacía de objetos Ingrediente, lista para recibir los datos de la base
            try
            {
                //Llamando la conexion
                Conexion conexionBD = new Conexion();

                //Haciendo el SELECT
                string query = "SELECT IdIngrediente, NombreIngrediente, UnidadMedida, ExistenciaActual, CostoUnitario FROM Ingrediente";

                //Abriendo la conexion y ejecutando
                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    using (SqlCommand comando = new SqlCommand(query, conn))    // <-- comando es como un sobre. Dentro del sobre van dos cosas: la carta, que es la consulta SQL, y la dirección, que es la conexión a la base.
                    {
                        conn.Open();                    // <-- abre la conexión real con la base.

                        //Ejecutando la lectura
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            //Lectura fila x fila
                            while (reader.Read())
                            {
                                //Creando un ingrediente vacio  
                                Ingrediente ingredienteLeido = new Ingrediente();

                                //Llenando el objeto ingrediente con datos
                                ingredienteLeido.IdIngrediente = reader.GetInt32(0); //0 es la primera columna
                                ingredienteLeido.NombreIngrediente = reader.GetString(1);
                                ingredienteLeido.UnidadMedida = reader.GetString(2);
                                ingredienteLeido.ExistenciaActual = reader.GetDecimal(3);
                                ingredienteLeido.CostoUnitario = reader.GetDecimal(4);

                                //Añadiendo el ingrediente a la lista
                                lista.Add(ingredienteLeido);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) //si algo falla, se agarra el error aqui
            {
                throw new Exception("Error al consultar los ingredientes: " + ex.Message, ex);
            }
            return lista;           
        }

        //Actualiza los datos de un ingrediente existente, buscándolo por su Id.
        public void ActualizarIngrediente(Ingrediente ingrediente)
        {
            try
            {
                Conexion conexionBD = new Conexion();

                //El UPDATE cambia los datos de la fila de cuyo Id coincida.
                string query = "UPDATE Ingrediente SET NombreIngrediente = @Nombre, UnidadMedida = @Unidad, ExistenciaActual = @Existencia, CostoUnitario = @Costo WHERE IdIngrediente = @Id;"; // <-- El Id indica qué fila cambiar.

                using (SqlConnection conn = conexionBD.ObtenerConexion())
                {
                    SqlCommand comando = new SqlCommand(query, conn);

                    comando.Parameters.AddWithValue("@Id", ingrediente.IdIngrediente);                  // <--- Cada línea AddWithValue llena los espacios de la informacion. Ej: la primera linea es el nombre del espacio, @Nombre, y el segundo es el valor real que sale del objeto
                    comando.Parameters.AddWithValue("@Nombre", ingrediente.NombreIngrediente);
                    comando.Parameters.AddWithValue("@Unidad", ingrediente.UnidadMedida);
                    comando.Parameters.AddWithValue("@Existencia", ingrediente.ExistenciaActual);
                    comando.Parameters.AddWithValue("@Costo", ingrediente.CostoUnitario);

                    conn.Open();
                    comando.ExecuteNonQuery();      // <-- Ejecuta el cambio. No revisa si hubo filas afectadas.
                }
            }
            catch (Exception ex)
            {  
                throw new Exception("Error al actualizar el ingrediente: " + ex.Message, ex); 
            }

        }

        //Indica si ya existe un ingrediente con ese Id en la tabla. Devuelve true si existe y false si no.
        public bool ExisteIngrediente(int id)
        {
            try
            {
                //Llamando la conexion
                Conexion conexionBD = new Conexion();

                //Haciendo el SELECT
                string query = "SELECT COUNT (*) FROM Ingrediente WHERE IdIngrediente = @Id";

                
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
                throw new Exception("Error al verificar el ingrediente: " +ex.Message, ex);
            }
        }//cierre metodo





    }//llave clase
}
