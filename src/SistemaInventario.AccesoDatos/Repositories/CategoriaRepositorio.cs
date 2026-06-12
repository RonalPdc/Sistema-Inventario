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
    public class CategoriaRepositorio : IRepositorio<Categoria>
    {
    
        public void Agregar(Categoria entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"INSERT INTO Categorias (Nombre, Descripcion, FechaCreacion, Activo) VALUES (@Nombre, @Descripcion, GETDATE(), 1); SELECT SCOPE_IDENTITY();";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Nombre", entidad.Nombre);
                    comando.Parameters.AddWithValue("@Descripcion", entidad.Descripcion);

                    conexion.Open();
                    entidad.Id = Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public void Actualizar(Categoria entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Categorias SET Nombre = @Nombre, Descripcion = @Descripcion, FechaModificacion = GETDATE() WHERE Id = @Id";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@Id", entidad.Id);
                    comando.Parameters.AddWithValue("@Nombre", entidad.Nombre);
                    comando.Parameters.AddWithValue("@Descripcion", entidad.Descripcion);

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
                    string consulta = @"UPDATE Categorias SET Activo = 0, FechaModificacion = GETDATE() WHERE Id = @Id";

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

        public Categoria ObtenerPorId(int id)
        {
            Categoria categoria = null;

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Categorias WHERE Id = @Id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read())
                    {
                        categoria = new Categoria();
                        categoria.Id = Convert.ToInt32(lector["Id"]);
                        categoria.Nombre = lector["Nombre"].ToString();
                        categoria.Descripcion = lector["Descripcion"].ToString();
                        categoria.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        categoria.FechaModificacion = lector["FechaModificacion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(lector["FechaModificacion"]);
                        categoria.Activo = Convert.ToBoolean(lector["Activo"]);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return categoria;
        }

        public List<Categoria> ObtenerTodos()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Categorias WHERE Activo = 1";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Categoria categoria = new Categoria();
                        categoria.Id = Convert.ToInt32(lector["Id"]);
                        categoria.Nombre = lector["Nombre"].ToString();
                        categoria.Descripcion = lector["Descripcion"].ToString();
                        categoria.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        categoria.FechaModificacion = lector["FechaModificacion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(lector["FechaModificacion"]);
                        categoria.Activo = Convert.ToBoolean(lector["Activo"]);
                        categorias.Add(categoria);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return categorias;
        }

        public void Restaurar(int id)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Categorias SET Activo = 1, FechaModificacion = GETDATE() WHERE Id = @Id";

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

        public List<Categoria> ObtenerEliminadas()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Categorias WHERE Activo = 0";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Categoria categoria = new Categoria();
                        categoria.Id = Convert.ToInt32(lector["Id"]);
                        categoria.Nombre = lector["Nombre"].ToString();
                        categoria.Descripcion = lector["Descripcion"].ToString();
                        categoria.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        categoria.FechaModificacion = lector["FechaModificacion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(lector["FechaModificacion"]);
                        categoria.Activo = Convert.ToBoolean(lector["Activo"]);
                        categorias.Add(categoria);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return categorias;
        }

        public bool TieneProductosActivos(int categoriaId)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"SELECT COUNT(*) FROM Productos WHERE CategoriaId = @CategoriaId AND Activo = 1";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@CategoriaId", categoriaId);

                    conexion.Open();

                    int cantidad = Convert.ToInt32(comando.ExecuteScalar());

                    return cantidad > 0;
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }
    }
}