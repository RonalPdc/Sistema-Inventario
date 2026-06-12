using SistemaInventario.LogicaNegocio.Validation;
using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Service
{
    public class SuplidorServicio
    {
        private SuplidorRepositorio repositorio;

        public SuplidorServicio()
        {
            this.repositorio = new SuplidorRepositorio();
        }

        public SuplidorServicio(SuplidorRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        public List<Suplidor> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Suplidor ObtenerPorId(int id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public void Agregar(Suplidor suplidor)
        {
            SuplidorValidacion.ValidarSuplidor(suplidor);

            repositorio.Agregar(suplidor);
        }

        public void Actualizar(Suplidor suplidor)
        {
            SuplidorValidacion.ValidarSuplidor(suplidor);

            repositorio.Actualizar(suplidor);
        }

        public void Eliminar(int id)
        {
            if (repositorio.TieneProductosActivos(id))
            {
                throw new Exception("No se puede eliminar el suplidor porque tiene productos asociados.");
            }

            repositorio.Eliminar(id);
        }
        public void Restaurar(int id)
        {
            repositorio.Restaurar(id);
        }

        public List<Suplidor> ObtenerEliminados()
        {
            return repositorio.ObtenerEliminados();
        }
    }
}
