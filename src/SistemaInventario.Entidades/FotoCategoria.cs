using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.Entidades
{
    public class FotoCategoria
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public string RutaFoto { get; set; }

    }
}
