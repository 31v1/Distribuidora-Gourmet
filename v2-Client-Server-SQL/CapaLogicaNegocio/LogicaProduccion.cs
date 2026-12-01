/*
 * UNED III Cuatrimestre
 * Proyecto 2: Distribuidora Gourmet
 * Estudiante: Elvia Sanchez Leiva
 * Fecha: 21 de noviembre 2026
 */
using CapaAccesoDatos;
using CapaEntidades;
using System;
using System.Linq;

namespace CapaLogicaNegocio
{
    public class LogicaProduccion
    {
        private AccesoIngrediente accesoIngrediente = new AccesoIngrediente();
        private AccesoRecetaProducto accesoReceta = new AccesoRecetaProducto();
        private AccesoProducto accesoProducto = new AccesoProducto();
        private AccesoProduccion acceso = new AccesoProduccion();

        //Revisa que la producción tenga datos válidos: no nula, Id y cantidad positivos, fecha no futura y que el Id no exista en la base.
        private void ValidarDatosProduccion(Produccion nuevaProduccion)
        {
            if (nuevaProduccion == null)
                throw new Exception("La producción no puede estar vacía.");
            
            if (!Validaciones.EsIntPositivo(nuevaProduccion.IdProduccion))
                throw new Exception("El Id de la producción debe ser mayor a cero.");

            if (!Validaciones.EsIntPositivo(nuevaProduccion.CantidadProducida))
                throw new Exception("La cantidad producida debe ser mayor a cero.");

            if (!Validaciones.EsFechaNoFutura(nuevaProduccion.FechaProduccion))
                throw new Exception("La fecha de producción no debe ser mayor al día actual.");
            
            if (acceso.ExisteProduccion(nuevaProduccion.IdProduccion))
                throw new Exception("Ya existe una producción con ese ID.");

        }

        //Revisa que la producción tenga un producto asignado, que exista y que esté activo. Devuelve el producto para usarlo en los siguientes pasos.
        private Producto ValidarProducto(Produccion nuevaProduccion)
        {
            if (nuevaProduccion.Producto == null)
                throw new Exception("Debe seleccionar un producto.");

            Producto producto = accesoProducto.ObtenerProductoPorId(nuevaProduccion.Producto.IdProducto);       // <-- Lit.busca el producto de esta producción en la base de datos y guárdalo en producto.
            if (producto == null)
                throw new Exception("El producto seleccionado no existe.");

            if (!producto.Activo)
                throw new Exception("El producto seleccionado está inactivo.");
            return producto;
        }

        //Obtiene solo las recetas del producto indicado. Si el producto no tiene ninguna receta, lanza una excepción.
        private List<RecetaProducto> ObtenerRecetasDelProducto(Producto producto)
        {
            List<RecetaProducto> todas = accesoReceta.ObtenerRecetas();
            List<RecetaProducto> recetas = new List<RecetaProducto>();

            foreach (RecetaProducto r in todas)         // <-- Recorre todas las recetas (r es una RecetaProducto en cada vuelta) y agrega a ‘recetas’ solo las que pertenecen a este producto)
            {
                if (r.Producto.IdProducto == producto.IdProducto)
                    recetas.Add(r);
            }

            if (recetas.Count == 0)
                throw new Exception("El producto no tiene recetas registradas.");

            return recetas;
        }

        // Verifica que haya existencia suficiente de cada ingrediente para la cantidad a producir. Si falta alguno, lanza una excepción con su nombre.
        private void ValidarExistencias(List<RecetaProducto> recetas, int cantidadProducida)
        {
            foreach (RecetaProducto r in recetas)
            {
                decimal necesario = r.CantidadRequerida * cantidadProducida;
                if (r.Ingrediente.ExistenciaActual < necesario)
                    throw new Exception("No hay suficiente " + r.Ingrediente.NombreIngrediente + " para esta producción.");
            }
        }
        //Calcula el costo de producción sumando, para cada ingrediente, la cantidad consumida multiplicada por su costo unitario.
        private decimal CalcularCosto(List<RecetaProducto> recetas, int cantidadProducida)
        {
            decimal costo = 0;

            foreach (RecetaProducto r in recetas)
            {
                decimal necesario = r.CantidadRequerida * cantidadProducida;
                costo += necesario * r.Ingrediente.CostoUnitario;
            }

            return costo;
        }

        // Orquesta el registro de una producción: valida datos, producto y recetas, revisa existencias, calcula el costo y deja la producción lista para guardar.
        public void RegistrarProduccion(Produccion nuevaProduccion)
        {
            ValidarDatosProduccion(nuevaProduccion);
            Producto producto = ValidarProducto(nuevaProduccion);
            List<RecetaProducto> recetas = ObtenerRecetasDelProducto(producto);
            ValidarExistencias(recetas, nuevaProduccion.CantidadProducida);
            nuevaProduccion.CostoProduccion = CalcularCosto(recetas, nuevaProduccion.CantidadProducida);
            nuevaProduccion.CantidadDisponible = nuevaProduccion.CantidadProducida;
            acceso.GuardaProduccion(nuevaProduccion, recetas);
        }
    }
}
