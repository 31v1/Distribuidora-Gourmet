/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using System;

namespace CapaLogicaNegocio
{
    public class LogicaIngrediente
    {
        private AccesoIngrediente acceso = new AccesoIngrediente();

        public void RegistrarIngrediente(Ingrediente nuevoIngrediente)
        {
            // Usando la clase estática de validaciones
            if (!Validaciones.EsStringValido(nuevoIngrediente.NombreIngrediente))
                throw new Exception("El nombre del ingrediente no puede estar vacío.");

            if (!Validaciones.EsStringValido(nuevoIngrediente.UnidadMedida))
                throw new Exception("La unidad de medida no puede estar vacía.");

            if (!Validaciones.EsDecimalNoNegativo(nuevoIngrediente.ExistenciaActual))
                throw new Exception("La existencia no puede ser negativa.");

            if (!Validaciones.EsDecimalPositivo(nuevoIngrediente.CostoUnitario))
                throw new Exception("El costo unitario debe ser mayor a cero.");

            if (!Validaciones.EsIntPositivo(nuevoIngrediente.IdIngrediente))
                throw new Exception("El código del ingrediente debe ser mayor a cero.");

            // Validamos que el ID no exista
            if (acceso.ExisteIngrediente(nuevoIngrediente.IdIngrediente))
                throw new Exception("Ya existe un ingrediente con ese ID.");

            // Guarda si pasa las validaciones
            acceso.InsertarIngrediente(nuevoIngrediente);
        }
    }
}
