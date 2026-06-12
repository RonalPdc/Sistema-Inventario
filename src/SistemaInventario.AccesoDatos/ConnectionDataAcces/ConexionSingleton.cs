using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos
{
    public sealed class ConexionSingleton
    {

        private static ConexionSingleton instancia;
        private string cadenaConexion;

        private ConexionSingleton()
        {
            cadenaConexion = "Data Source=DellRond;Initial Catalog=SistemaInventarioDB;Integrated Security=True";
        }

        public static ConexionSingleton Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ConexionSingleton();
                }
                return instancia;
            }
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }

    }
}
