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
    public class LogicaProducto
    {
        private AccesoProducto acceso = new AccesoProducto(); // <--- Sirve para que la clase de lógica pueda hablar con la base de datos sin tener que saber cómo se hace.

        public void RegistrarProducto(Producto nuevoProducto)
        {
            if (!Validaciones.EsIntPositivo(nuevoProducto.IdProducto))
                throw new Exception("El código del producto debe ser mayor a cero.");

            if (acceso.ExisteProducto(nuevoProducto.IdProducto))
                throw new Exception("Ya existe un producto con ese ID.");

            if (!Validaciones.EsNombreValido(nuevoProducto.NombreProducto))
                throw new Exception("El nombre del producto no puede estar vacío o en blanco. Debe contener solo letras y espacios.");

            if (!Validaciones.EsStringValido(nuevoProducto.Categoria))
                throw new Exception("La categoria no puede estar vacia.");

            if (!Validaciones.EsDecimalPositivo(nuevoProducto.PrecioVenta))
                throw new Exception("El Precio de venta debe ser mayor a cero.");

            acceso.InsertarProducto(nuevoProducto);
        }
    

    }
}
