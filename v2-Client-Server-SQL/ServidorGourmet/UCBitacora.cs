/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ServidorGourmet
{
    public partial class UCBitacora : UserControl
    {
        public UCBitacora()
        {
            InitializeComponent();
        }

        private void CargarBitacora()
        {
            if (!File.Exists("bitacora.txt"))
                return;

            var filas = File.ReadAllLines("bitacora.txt")
                .Select(l => l.Split(new[] { " | " }, StringSplitOptions.None))
                .Where(p => p.Length == 3)
                .Select(p => new { Fecha = p[0], Tipo = p[1], Detalle = p[2] })
                .ToList();

            dgvBitacora.DataSource = filas;

        }

        private void UCBitacora_Load(object sender, EventArgs e)
        {
            CargarBitacora();
        }

        private void ActualizarBitacora_Click(object sender, EventArgs e)
        {
            CargarBitacora();
        }
    }
}
