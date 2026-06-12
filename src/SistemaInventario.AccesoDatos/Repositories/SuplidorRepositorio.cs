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
    public class SuplidorRepositorio : IRepositorio<Suplidor>
    {
        public void Agregar(Suplidor entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"INSERT INTO Suplidores (NombreEmpresa, NombreContacto, Telefono, Email, SitioWeb, FechaCreacion, Activo) VALUES (@NombreEmpresa, @NombreContacto, @Telefono, @Email, @SitioWeb, GETDATE(), 1)";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@NombreEmpresa", entidad.NombreEmpresa);
                    comando.Parameters.AddWithValue("@NombreContacto", entidad.NombreContacto);
                    comando.Parameters.AddWithValue("@Telefono", entidad.Telefono);
                    comando.Parameters.AddWithValue("@Email", entidad.Email);
                    comando.Parameters.AddWithValue("@SitioWeb", entidad.SitioWeb);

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

        public void Actualizar(Suplidor entidad)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Suplidores SET NombreEmpresa = @NombreEmpresa, NombreContacto = @NombreContacto, Telefono = @Telefono, Email = @Email, SitioWeb = @SitioWeb, FechaModificacion = GETDATE() WHERE Id = @Id";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Id", entidad.Id);
                    comando.Parameters.AddWithValue("@NombreEmpresa", entidad.NombreEmpresa);
                    comando.Parameters.AddWithValue("@NombreContacto", entidad.NombreContacto);
                    comando.Parameters.AddWithValue("@Telefono", entidad.Telefono);
                    comando.Parameters.AddWithValue("@Email", entidad.Email);
                    comando.Parameters.AddWithValue("@SitioWeb", entidad.SitioWeb);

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
                    string consulta = @"UPDATE Suplidores SET Activo = 0, FechaModificacion = GETDATE() WHERE Id = @Id";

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

        public Suplidor ObtenerPorId(int id)
        {
            Suplidor suplidor = null;

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Suplidores WHERE Id = @Id";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@Id", id);

                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read())
                    {
                        suplidor = new Suplidor();

                        suplidor.Id = Convert.ToInt32(lector["Id"]);
                        suplidor.NombreEmpresa = lector["NombreEmpresa"].ToString();
                        suplidor.NombreContacto = lector["NombreContacto"].ToString();
                        suplidor.Telefono = lector["Telefono"].ToString();
                        suplidor.Email = lector["Email"].ToString();
                        suplidor.SitioWeb = lector["SitioWeb"].ToString();
                        suplidor.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        suplidor.Activo = Convert.ToBoolean(lector["Activo"]);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return suplidor;
        }

        public List<Suplidor> ObtenerTodos()
        {
            List<Suplidor> suplidores = new List<Suplidor>();

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Suplidores WHERE Activo = 1";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Suplidor suplidor = new Suplidor();

                        suplidor.Id = Convert.ToInt32(lector["Id"]);
                        suplidor.NombreEmpresa = lector["NombreEmpresa"].ToString();
                        suplidor.NombreContacto = lector["NombreContacto"].ToString();
                        suplidor.Telefono = lector["Telefono"].ToString();
                        suplidor.Email = lector["Email"].ToString();
                        suplidor.SitioWeb = lector["SitioWeb"].ToString();
                        suplidor.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        suplidor.Activo = Convert.ToBoolean(lector["Activo"]);

                        suplidores.Add(suplidor);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return suplidores;
        }

        public bool TieneProductosActivos(int suplidorId)
        {
            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"SELECT COUNT(*) FROM Productos WHERE SuplidorId = @SuplidorId AND Activo = 1";

                    SqlCommand comando = new SqlCommand(consulta, conexion);

                    comando.Parameters.AddWithValue("@SuplidorId", suplidorId);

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

        public void Restaurar(int id)
        {
            using (SqlConnection con = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = @"UPDATE Suplidores SET Activo = 1, FechaModificacion = GETDATE() WHERE Id = @Id";

                    SqlCommand comando = new SqlCommand(consulta, con);

                    comando.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }
        }

        public List<Suplidor> ObtenerEliminados()
        {
            List<Suplidor> suplidores = new List<Suplidor>();

            using (SqlConnection conexion = ConexionSingleton.Instancia.ObtenerConexion())
            {
                try
                {
                    string consulta = "SELECT * FROM Suplidores WHERE Activo = 0";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    conexion.Open();

                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Suplidor suplidor = new Suplidor();

                        suplidor.Id = Convert.ToInt32(lector["Id"]);
                        suplidor.NombreEmpresa = lector["NombreEmpresa"].ToString();
                        suplidor.NombreContacto = lector["NombreContacto"].ToString();
                        suplidor.Telefono = lector["Telefono"].ToString();
                        suplidor.Email = lector["Email"].ToString();
                        suplidor.SitioWeb = lector["SitioWeb"].ToString();
                        suplidor.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);
                        suplidor.Activo = Convert.ToBoolean(lector["Activo"]);
                        if (lector["FechaModificacion"] != DBNull.Value)
                        {
                            suplidor.FechaModificacion = Convert.ToDateTime(lector["FechaModificacion"]);
                        }

                        suplidores.Add(suplidor);
                    }
                }
                catch (SqlException ex)
                {
                    Logger.RegistrarError(ex);
                    throw;
                }
            }

            return suplidores;
        }
    }
}

