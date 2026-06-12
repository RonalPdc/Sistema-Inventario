using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio
{
    public static class ProductoValidacion
    {
        public static void ValidarProductos(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                throw new Exception("El nombre del producto es obligatorio.");
            }

            if (producto.PrecioUnitario <= 0)
            {
                throw new Exception("El precio debe ser mayor que cero.");
            }

            if (decimal.Round(producto.PrecioUnitario, 2) != producto.PrecioUnitario)
            {
                throw new Exception("El precio solo puede tener 2 decimales.");
            }

            if (producto.CategoriaId <= 0)
            {
                throw new Exception("Debe seleccionar una categoría.");
            }

            if (producto.SuplidorId <= 0)
            {
                throw new Exception("Debe seleccionar un suplidor.");
            }
        }
    }
}

