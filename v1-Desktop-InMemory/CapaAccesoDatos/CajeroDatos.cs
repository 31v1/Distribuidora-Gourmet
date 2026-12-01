/*
 * UNED III Cuatrimestre
 * Proyecto 1: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 10 Octubre 2026
 */

using System;
using CapaEntidades;

namespace CapaAccesoDatos
{
    public static class CajeroDatos
    {
       //Almacena los productos registrados.
        private static Cajero[] cajeros = new Cajero[15];

        //Contador cajeros registrados
        private static int contadorCajeros = 0;

        // Registro de nuevo cajeros
        public static void Agregar(Cajero cajero)
        {
            if (contadorCajeros >= 15)
                throw new Exception("No hay espacio para más cajeros.");
           
            if (ExisteId(cajero.IdCajero))
                throw new Exception("El ID del cajero ya esta en uso.");

            cajeros[contadorCajeros] = cajero;
            contadorCajeros++;
        }

        public static bool ExisteId(int id)
        {
            for (int i = 0; i < contadorCajeros; i++)
            {
                if (cajeros[i].IdCajero == id)
                    return true;
            }
            return false;
        }

        public static Cajero[] ObtenerTodos()
        {
            Cajero[] cajerosRegistrados = new Cajero[contadorCajeros];
            for (int i = 0; i < contadorCajeros; i++)
            {
                cajerosRegistrados[i] = cajeros[i];
            }
            return cajerosRegistrados;
        }

        public static int CantidadRegistrados()
        {
            return contadorCajeros;
        }

        public static Cajero BuscarPorId (int id)
        {
            for (int i = 0; i < contadorCajeros;i++)
            {
                if (cajeros[i].IdCajero == id)
                {
                    return cajeros[i];
                }
            }
            return null;
        }

        public static bool ExisteIdentificacion(string identificacion)
        {
            for (int i = 0; i < contadorCajeros; i++)
            {
                if (cajeros[i].Identificacion == identificacion)
                    return true;
            }
            return false;
        }



    }
}
