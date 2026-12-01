/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */

using System;

namespace ServidorGourmet.Utilidades
{
    public class UtilidadesFormulario
    {
        public static void LimpiarTextBox(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                else if (control.HasChildren) // HasChildren hace que la búsqueda entre en los paneles y grupos.
                {
                    LimpiarTextBox(control);
                }
            }
        }
    }
}

