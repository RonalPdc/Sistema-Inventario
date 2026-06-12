using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Service
{
    public class ProductoServicio
    {
        private ProductoRepositorio repositorio;

        public ProductoServicio()
        {
            this.repositorio = new ProductoRepositorio();
        }

        public ProductoServicio(ProductoRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public List<Producto> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Producto ObtenerPorId(int id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public void Agregar(Producto producto)
        {
            ProductoValidacion.ValidarProductos(producto);

            repositorio.Agregar(producto);
        }

        public void Actualizar(Producto producto)
        {
            ProductoValidacion.ValidarProductos(producto);
            repositorio.Actualizar(producto);
        }

        public void Eliminar(int id)
        {
            repositorio.Eliminar(id);
        }

        public void Restaurar(int id)
        {
            repositorio.Restaurar(id);
        }

        public List<Producto> ObtenerEliminados()
        {
            return repositorio.ObtenerEliminados();
        }
    }
}

