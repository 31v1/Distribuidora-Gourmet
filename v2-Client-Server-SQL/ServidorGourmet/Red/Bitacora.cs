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


namespace ServidorGourmet.Red
{
    public static class Bitacora                            // Basado siguiendo videos: LearnWtutorials. (2015, 27 de mayo). Tutorial 17 de C# - Agregar texto a un archivo [Video]. YouTube. https://www.youtube.com/watch?v=YVaikE0814E
    {                                                       // hdeleon.net. (2019, 21 de enero). ¿Cómo crear una clase para logs (bitácora) en C# .Net? [Video]. YouTube. https://www.youtube.com/watch?v=0UVHIcc67vE
        // Nombre del archivo donde se guarda la bitácora
        private static readonly string ruta = "bitacora.txt";

        // Lock para que dos hilos no escriban al mismo tiempo en el archivo
        private static readonly object candado = new object();

        // Agrega una línea con la fecha, el tipo de evento y el detalle
        public static void RegistrarEvento(string tipo, string detalle)
        {
            string linea = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " | " + tipo + " | " + detalle + Environment.NewLine;

            lock (candado)
            {
                File.AppendAllText(ruta, linea);
            }
        }

       

    }
}
