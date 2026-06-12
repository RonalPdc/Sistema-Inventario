using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Interface;
using SistemaInventario.AccesoDatos.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos.Repositories
{
    public class ProductoRepositorio : IRepositorio<Producto>
    {
        public void Actualizar(Producto entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Productos SET Nombre = @Nombre, PrecioUnitario = @PrecioUnitario, CategoriaId = @CategoriaId, SuplidorId = @SuplidorId, FechaModificacion = GETDATE() WHERE Id = @Id";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@Id", entidad.Id);
                    comando.Parameters.AddWithValue("@Nombre", entidad.Nombre);
                    comando.Parameters.AddWithValue("@PrecioUnitario", entidad.PrecioUnitario);
                    comando.Parameters.AddWithValue("@CategoriaId", entidad.CategoriaId);
                    comando.Parameters.AddWithValue("@SuplidorId", entidad.SuplidorId);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public void Agregar(Producto entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"INSERT INTO Productos (Nombre, PrecioUnitario, CategoriaId, SuplidorId, FechaCreacion, Activo) VALUES (@Nombre, @PrecioUnitario, @CategoriaId, @SuplidorId, GETDATE(), 1)";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Nombre", entidad.Nombre);
                    comando.Parameters.AddWithValue("@PrecioUnitario", entidad.PrecioUnitario);
                    comando.Parameters.AddWithValue("@CategoriaId", entidad.CategoriaId);
                    comando.Parameters.AddWithValue("@SuplidorId", entidad.SuplidorId);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Productos SET Activo = 0, FechaModificacion = GETDATE() WHERE Id = @Id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public Producto ObtenerPorId(int id)
        {
            Producto producto = null;

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Productos WHERE Id = @Id";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read())
                    {
                        producto = new Producto();

                        producto.Id = Convert.ToInt32(lector["Id"]);
                        producto.Nombre = lector["Nombre"].ToString();
                        producto.PrecioUnitario = Convert.ToDecimal(lector["PrecioUnitario"]);
                        producto.CategoriaId = Convert.ToInt32(lector["CategoriaId"]);
                        producto.SuplidorId = Convert.ToInt32(lector["SuplidorId"]);
                        producto.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        producto.Activo = Convert.ToBoolean(lector["Activo"]);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return producto;
        }

        public List<Producto> ObtenerTodos()
        {
            List<Producto> productos = new List<Producto>();

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Productos WHERE Activo = 1";
                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Producto producto = new Producto();

                        producto.Id = Convert.ToInt32(lector["Id"]);
                        producto.Nombre = lector["Nombre"].ToString();
                        producto.PrecioUnitario = Convert.ToDecimal(lector["PrecioUnitario"]);
                        producto.CategoriaId = Convert.ToInt32(lector["CategoriaId"]);
                        producto.SuplidorId = Convert.ToInt32(lector["SuplidorId"]);
                        producto.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        producto.Activo = Convert.ToBoolean(lector["Activo"]);

                        productos.Add(producto);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return productos;
        }

        public void Restaurar(int id)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Productos SET Activo = 1, FechaModificacion = GETDATE() WHERE Id = @Id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public List<Producto> ObtenerEliminados()
        {
            List<Producto> productos = new List<Producto>();

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Productos WHERE Activo = 0";
                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Producto producto = new Producto();

                        producto.Id = Convert.ToInt32(lector["Id"]);
                        producto.Nombre = lector["Nombre"].ToString();
                        producto.PrecioUnitario = Convert.ToDecimal(lector["PrecioUnitario"]);
                        producto.CategoriaId = Convert.ToInt32(lector["CategoriaId"]);
                        producto.SuplidorId = Convert.ToInt32(lector["SuplidorId"]);
                        producto.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        producto.Activo = Convert.ToBoolean(lector["Activo"]);
                        if (lector["FechaModificacion"] != DBNull.Value)
                        {
                            producto.FechaModificacion = Convert.ToDateTime(lector["FechaModificacion"]);
                        }

                        productos.Add(producto);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return productos;
        }
    }
}
