using SistemaInventario.Entidades;
using SistemaInventario.AccesoDatos.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInventario.AccesoDatos.Repositories
{
    public class FotoCategoriaRepositorio : IRepositorio<FotoCategoria>
    {
        public void Actualizar(FotoCategoria entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE FotosCategorias SET CategoriaId = @CategoriaId, RutaFoto = @RutaFoto WHERE Id = @Id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@CategoriaId", entidad.CategoriaId);
                    comando.Parameters.AddWithValue("@RutaFoto", entidad.RutaFoto);
                    comando.Parameters.AddWithValue("@Id", entidad.Id);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public void Agregar(FotoCategoria entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"INSERT INTO FotosCategorias (CategoriaId, RutaFoto) VALUES (@CategoriaId, @RutaFoto)";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@CategoriaId", entidad.CategoriaId);
                    comando.Parameters.AddWithValue("@RutaFoto", entidad.RutaFoto);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public int ContarFotos(int categoriaId)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"SELECT COUNT(*) FROM FotosCategorias WHERE CategoriaId = @CategoriaId";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@CategoriaId", categoriaId);
                    conexion.Open();
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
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
                    string consulta = @"DELETE FROM FotosCategorias WHERE Id = @Id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@Id", id);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public void EliminarPorCategoria(int categoriaId)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"DELETE FROM FotosCategorias WHERE CategoriaId = @CategoriaId";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@CategoriaId", categoriaId);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public void EliminarPorRuta(int categoriaId, string rutaFoto)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"DELETE FROM FotosCategorias WHERE CategoriaId = @CategoriaId AND RutaFoto = @RutaFoto";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@CategoriaId", categoriaId);
                    comando.Parameters.AddWithValue("@RutaFoto", rutaFoto);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public List<FotoCategoria> ObtenerPorCategoria(int categoriaId)
        {
            List<FotoCategoria> fotos = new List<FotoCategoria>();
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"SELECT * FROM FotosCategorias WHERE CategoriaId = @CategoriaId";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@CategoriaId", categoriaId);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            FotoCategoria foto = new FotoCategoria();
                            foto.Id = Convert.ToInt32(lector["Id"]);
                            foto.CategoriaId = Convert.ToInt32(lector["CategoriaId"]);
                            foto.RutaFoto = lector["RutaFoto"].ToString();
                            fotos.Add(foto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
            return fotos;
        }

        public FotoCategoria ObtenerPorId(int id)
        {
            FotoCategoria foto = null;
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"SELECT * FROM FotosCategorias WHERE Id = @Id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@Id", id);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            foto = new FotoCategoria();
                            foto.Id = Convert.ToInt32(lector["Id"]);
                            foto.CategoriaId = Convert.ToInt32(lector["CategoriaId"]);
                            foto.RutaFoto = lector["RutaFoto"].ToString();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
            return foto;
        }

        public List<FotoCategoria> ObtenerTodos()
        {
            List<FotoCategoria> fotos = new List<FotoCategoria>();
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"SELECT * FROM FotosCategorias";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            FotoCategoria foto = new FotoCategoria();
                            foto.Id = Convert.ToInt32(lector["Id"]);
                            foto.CategoriaId = Convert.ToInt32(lector["CategoriaId"]);
                            foto.RutaFoto = lector["RutaFoto"].ToString();
                            fotos.Add(foto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Utilities.Logger.RegistrarError(ex);
                    throw;
                }
            }
            return fotos;
        }
    }
}
