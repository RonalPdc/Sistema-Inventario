using SistemaInventario.LogicaNegocio;
using SistemaInventario.LogicaNegocio.Service.DTOs;
using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Service
{
    public class ReporteServicio
    {
        private ProductoRepositorio productoRepositorio;
        private CategoriaRepositorio categoriaRepositorio;
        private SuplidorRepositorio suplidorRepositorio;

        public ReporteServicio()
        {
            this.productoRepositorio = new ProductoRepositorio();
            this.categoriaRepositorio = new CategoriaRepositorio();
            this.suplidorRepositorio = new SuplidorRepositorio();
        }

        public ReporteServicio(ProductoRepositorio productoRepositorio,CategoriaRepositorio categoriaRepositorio,SuplidorRepositorio suplidorRepositorio)
        {
            this.productoRepositorio = productoRepositorio;
            this.categoriaRepositorio = categoriaRepositorio;
            this.suplidorRepositorio = suplidorRepositorio;
        }

        public List<CategoriaConteoDTO> ProductosPorCategoria()
        {
            var productos = productoRepositorio.ObtenerTodos();

            return productos
                .GroupBy(p => p.CategoriaId).Select(g => new CategoriaConteoDTO
                {
                    CategoriaId = g.Key,
                    Cantidad = g.Count()
                })
                .ToList();
        }

        public List<SuplidorConteoDTO> Top5Suplidores()
        {
            var productos = productoRepositorio.ObtenerTodos();

                return productos.GroupBy(p => p.SuplidorId).Select(g => new SuplidorConteoDTO
                {
                    SuplidorId = g.Key,
                    CantidadProductos = g.Count()
                })
                .OrderByDescending(x => x.CantidadProductos).Take(5).ToList();
        }
        public List<Producto> ProductosPorPrecio(decimal precioMinimo,decimal precioMaximo, int categoriaId)
        {
             return productoRepositorio.ObtenerTodos().Where(p => p.PrecioUnitario >= precioMinimo && p.PrecioUnitario <= precioMaximo && p.CategoriaId == categoriaId).ToList();
        }
        public List<Producto> BuscarProductos(string texto)
        {
            return productoRepositorio.ObtenerTodos().Where(p => p.Nombre.ToLower().Contains(texto.ToLower())).ToList();
        }
        public List<PromedioCategoriaDTO> PromedioPreciosPorCategoria()
        {
            var productos = productoRepositorio.ObtenerTodos();

                return productos.GroupBy(p => p.CategoriaId).Select(g => new PromedioCategoriaDTO
                {
                    CategoriaId = g.Key,
                    Promedio = g.Average(x => x.PrecioUnitario)
                })
                .ToList();
        }
    }

}

