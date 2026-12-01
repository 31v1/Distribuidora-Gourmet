/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;
using CapaEntidades; //Ingrediente esta aqui, y hay que importarla para usarla.

namespace CapaAccesoDatos
{
    // Clase estática para garantizar que haya una única instancia del almacenamiento de ingredientes compartido en toda la aplicación, evita inconsistencias de datos. Permite compartir el estado entre toda la aplicación sin crear instancias
    public static class IngredienteDatos
    {
        // Almacena los ingredientes registrados
        private static Ingrediente[] ingredientes = new Ingrediente[50];

        // Cuenta cuántos ingredientes hay registrados
        private static int contadorIngredientes = 0;

        // Registra un nuevo ingrediente en el arreglo
        public static void Agregar(Ingrediente ingrediente)
        {
            if (contadorIngredientes >= ingredientes.Length)
                throw new Exception("No hay espacio para más ingredientes.");

            if (ExisteId(ingrediente.IdIngrediente))
                throw new Exception("El ID del ingrediente ya existe.");

            ingredientes[contadorIngredientes] = ingrediente;
            contadorIngredientes++;
        }

        // Verifica si un ID ya existe
        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorIngredientes; i++)
            {
                if (ingredientes[i].IdIngrediente == id)
                    return true;
            }
            return false;
        }

        //Retorna solo los ingredientes registrados (sin espacios vacíos)
        public static Ingrediente[] ObtenerTodos()
        {
            Ingrediente[] ingredientesRegistrados = new Ingrediente[contadorIngredientes];
            for (int i = 0; i < contadorIngredientes; i++)
            {
                ingredientesRegistrados[i] = ingredientes[i];
            }
            return ingredientesRegistrados;
        }

        // Retorna la cantidad de ingredientes registrados
        public static int CantidadRegistrados()
        {
            return contadorIngredientes;
        }

        //
        public static Ingrediente BuscarPorId(int id)
        {
            for (int i = 0; i < contadorIngredientes; i++)
            {
                if (ingredientes[i].IdIngrediente == id)
                {
                    return ingredientes[i];
                }
            }
            return null;
        }

        public static void ActualizarExistencia(int IdIngrediente, decimal CantidadRebajar)
        {
            Ingrediente ingrediente = BuscarPorId(IdIngrediente);
            if ((ingrediente != null) && (ingrediente.ExistenciaActual >= CantidadRebajar))
            {
                ingrediente.ExistenciaActual -= CantidadRebajar;
            }
        }

    }//fin clase
} // fin capa
