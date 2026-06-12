using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Validation
{
    public static class SuplidorValidacion
    {
        public static void ValidarSuplidor(Suplidor suplidor)
        {
            if (string.IsNullOrWhiteSpace(suplidor.NombreEmpresa))
            {
                throw new Exception("El nombre de la empresa es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(suplidor.NombreContacto))
            {
                throw new Exception("El nombre del contacto es obligatorio.");
            }

            if (!Regex.IsMatch(suplidor.Telefono,@"^(809|829|849)-\d{3}-\d{4}$"))
            {
                throw new Exception("El teléfono debe tener formato 809-000-0000.");
            }

            if (!Regex.IsMatch(suplidor.Email,@"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new Exception("El correo electrónico no es válido.");
            }

            if (!string.IsNullOrWhiteSpace(suplidor.SitioWeb))
            {
                Uri uri;

                bool urlValida = Uri.TryCreate(suplidor.SitioWeb,UriKind.Absolute,out uri);

                if (!urlValida)
                {
                    throw new Exception("El sitio web no es válido.");
                }
            }
        }
    }
}
