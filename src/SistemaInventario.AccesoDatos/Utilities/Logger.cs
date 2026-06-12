using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos.Utilities
{
    public static class Logger
    {
        private static string rutaArchivo = "errores.log";
        public static void RegistrarError(Exception ex)
        {
            using (StreamWriter writer = new StreamWriter(rutaArchivo, true))
            {
                writer.WriteLine("Fecha: " + DateTime.Now);
                writer.WriteLine("Mensaje: " + ex.Message);
                writer.WriteLine("Detalle: " + ex.StackTrace);
                writer.WriteLine("-----------------------------------");
            }
        }
    }
}

    
