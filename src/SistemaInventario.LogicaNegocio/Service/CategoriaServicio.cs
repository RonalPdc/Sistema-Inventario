using SistemaInventario.LogicaNegocio.Utility;
using SistemaInventario.LogicaNegocio.Validation;
using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Service
{
    public class CategoriaServicio
    {
        private CategoriaRepositorio repositorio;

        public CategoriaServicio()
        {
            this.repositorio = new CategoriaRepositorio();
        }

        public CategoriaServicio(CategoriaRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }
        public void Restaurar(int id)
        {
            repositorio.Restaurar(id);
        }

        public List<Categoria> ObtenerTodas()
        {
            return repositorio.ObtenerTodos();
        }

        public Categoria ObtenerPorId(int id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public ResultadoOperacion<Categoria> Agregar(Categoria categoria)
        {
            ResultadoOperacion<Categoria> resultado = new ResultadoOperacion<Categoria>();

            try
            {
                CategoriaValidacion.ValidarCategoria(categoria);

                repositorio.Agregar(categoria);

                resultado.Exitoso = true;
                resultado.Mensaje = "Categoría guardada correctamente.";
                resultado.Datos = categoria;
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = ex.Message;
            }

            return resultado;
        }

        public void Actualizar(Categoria categoria)
        {
            CategoriaValidacion.ValidarCategoria(categoria);
            repositorio.Actualizar(categoria);
        }

        public void Eliminar(int id)
        {
            if (repositorio.TieneProductosActivos(id))
            {
                throw new Exception("No se puede eliminar la categoría porque tiene productos asociados.");
            }

            repositorio.Eliminar(id);
        }
        public List<Categoria> ObtenerEliminadas()
        {
            return repositorio.ObtenerEliminadas();
        }

    }
}
