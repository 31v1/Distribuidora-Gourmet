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
    public class LogicaRecetaProducto
    {
        private AccesoRecetaProducto acceso = new AccesoRecetaProducto();
        private AccesoProducto accesoProducto = new AccesoProducto();
        private AccesoIngrediente accesoIngrediente = new AccesoIngrediente();

        public void RegistrarReceta(RecetaProducto nuevaReceta)
        {
            
            if (nuevaReceta == null)
                throw new Exception("La receta no puede estar vacía.");

            if (!Validaciones.EsIntPositivo(nuevaReceta.IdRecetaProducto))
                throw new Exception("El Id de la receta debe ser mayor a cero.");

            if (nuevaReceta.Producto == null)
                throw new Exception("Debe seleccionar un producto.");

            if (nuevaReceta.Ingrediente == null)
                throw new Exception("Debe seleccionar un ingrediente.");

            if (!Validaciones.EsDecimalPositivo(nuevaReceta.CantidadRequerida))
                throw new Exception("La cantidad requerida debe ser mayor a cero.");

            // Valida que el ID no exista
            if (acceso.ExisteIdReceta(nuevaReceta.IdRecetaProducto))
                throw new Exception("Ya existe una receta con ese ID.");

            Producto producto = accesoProducto.ObtenerProductoPorId(nuevaReceta.Producto.IdProducto);
            if (producto == null)
                throw new Exception("El producto no está registrado.");

            if (!producto.Activo)
                throw new Exception("El producto está inactivo, no se puede definir una receta.");

            if (!accesoIngrediente.ExisteIngrediente(nuevaReceta.Ingrediente.IdIngrediente))
                throw new Exception("El ingrediente no está registrado.");

            if (acceso.ExisteReceta(nuevaReceta.Producto.IdProducto, nuevaReceta.Ingrediente.IdIngrediente))
                throw new Exception("Ese ingrediente ya está en la receta de este producto.");

            acceso.InsertarReceta(nuevaReceta);


        }




    }
}
