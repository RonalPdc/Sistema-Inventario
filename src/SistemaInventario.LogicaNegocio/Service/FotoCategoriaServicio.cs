using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Service
{
    public class FotoCategoriaServicio
    {
        private FotoCategoriaRepositorio repositorio;

        public FotoCategoriaServicio()
        {
            this.repositorio = new FotoCategoriaRepositorio();
        }

        public FotoCategoriaServicio(FotoCategoriaRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public void Agregar(FotoCategoria foto)
        {
            int cantidad = repositorio.ContarFotos(foto.CategoriaId);

            if (cantidad >= 5)
            {
                throw new Exception("Una categoría no puede tener más de 5 fotos.");
            }

            repositorio.Agregar(foto);
        }

        public List<FotoCategoria> ObtenerPorCategoria(int categoriaId)
        {
            return repositorio.ObtenerPorCategoria(categoriaId);
        }

        public void EliminarPorCategoria(int categoriaId)
        {
            repositorio.EliminarPorCategoria(categoriaId);
        }

        public void EliminarPorRuta(int categoriaId, string rutaFoto)
        {
            repositorio.EliminarPorRuta(categoriaId, rutaFoto);
        }
    }
}