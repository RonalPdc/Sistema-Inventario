using SistemaInventario.AccesoDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.LogicaNegocio.Service
{
    public class ConexionServicio
    {
        public string ProbarConexion()
        {
            try
            {
                SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion();

                conexion.Open();
                conexion.Close();

                return "Conexión exitosa.";


            }
            catch (Exception ex)
            {
                return $"Error al conectar a la base de datos: {ex.Message}";

            }
        }
    }
}

