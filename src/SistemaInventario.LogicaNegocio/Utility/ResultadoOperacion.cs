using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Utility
{
    public class ResultadoOperacion
    {
        public bool Exitoso { get; set; }

        public string Mensaje { get; set; }
    }

    public class ResultadoOperacion<T> : ResultadoOperacion
    {
        public T Datos { get; set; }
    }
}
