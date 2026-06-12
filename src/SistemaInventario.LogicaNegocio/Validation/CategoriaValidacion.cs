using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Validation
{
    public static class CategoriaValidacion
    {
        public static void ValidarCategoria(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre)) throw new Exception("El nombre es obligatorio.");

            if (categoria.Nombre.Length < 3 || categoria.Nombre.Length > 100) throw new Exception("El nombre debe tener entre 3 y 100 caracteres.");

            if (string.IsNullOrWhiteSpace(categoria.Descripcion)) throw new Exception("La descripción es obligatoria.");

            if (categoria.Descripcion.Length > 500) throw new Exception("La descripción no puede exceder 500 caracteres.");
        }

        public static void ValidarFoto(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new Exception("La ruta de la foto no puede estar vacía.");
            }

            string extension = System.IO.Path.GetExtension(rutaArchivo).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                throw new Exception("Formato de foto no válido. Solo se permiten archivos .jpg, .jpeg, y .png.");
            }

            if (System.IO.File.Exists(rutaArchivo))
            {
                System.IO.FileInfo info = new System.IO.FileInfo(rutaArchivo);
                if (info.Length > 2 * 1024 * 1024)
                {
                    throw new Exception("El tamaño de la foto no puede exceder los 2 MB.");
                }
            }
        }
    }
}
