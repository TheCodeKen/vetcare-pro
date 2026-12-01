using Microsoft.Data.SqlClient;
using VetCarePro.Models;
using VetCarePro.Repository;
using VetCarePro.ViewsModel;
using System.Data;

namespace VetCarePro.DAO
{
    public class DuenoDAO : IDueno
    {
        private readonly string cadena;
        public DuenoDAO(IConfiguration config) { cadena = config.GetConnectionString("cn") ?? string.Empty; }

        public string actualizar(Dueno entidad)
        {
            throw new NotImplementedException();
        }

        public string agregar(Dueno entidad)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_insertar_dueno", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdUsuario", entidad.idusuario);
                        cmd.Parameters.AddWithValue("@Nombre", entidad.nombre);
                        cmd.Parameters.AddWithValue("@Apellido", entidad.apellido);
                        cmd.Parameters.AddWithValue("@Telefono", entidad.telefono);
                        cmd.Parameters.AddWithValue("@Direccion", entidad.direccion);
                        cn.Open();
                        int i = cmd.ExecuteNonQuery();
                        mensaje = $"Se ha registrado {i} un nuevo usuario";
                    }
                }
            }
            catch (Exception ex) { mensaje = ex.Message; }
            return mensaje;

        }

        public Dueno buscar(int id)
        {
            Dueno obj;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT IdDueno, IdUsuario, Nombre, Apellido, Telefono, Direccion FROM dbo.Dueno WHERE IdUsuario = @IdUsuario", cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", id);
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            obj = new Dueno
                            {
                                idueno = Convert.ToInt32(dr["IdDueno"]),
                                idusuario = Convert.ToInt32(dr["IdUsuario"]),
                                nombre = dr["Nombre"].ToString(),
                                apellido = dr["Apellido"].ToString(),
                                telefono = dr["Telefono"] != DBNull.Value ? dr["Telefono"].ToString() : "",
                                direccion = dr["Direccion"] != DBNull.Value ? dr["Direccion"].ToString() : ""
                            };
                        }
                        else
                        {
                            obj = new Dueno();
                        }
                    }
                }
            }

            return obj;

        }

        public Dueno BuscarDuenoPorId(int idDueno)
        {
            Dueno obj;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand("sp_buscarDueno", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdDueno", idDueno);
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            obj = new Dueno
                            {
                                idueno = Convert.ToInt32(dr["IdDueno"]),
                                idusuario = Convert.ToInt32(dr["IdUsuario"]),
                                nombre = dr["Nombre"].ToString(),
                                apellido = dr["Apellido"].ToString(),
                                telefono = dr["Telefono"] != DBNull.Value ? dr["Telefono"].ToString() : "",
                                direccion = dr["Direccion"] != DBNull.Value ? dr["Direccion"].ToString() : ""
                            };
                        }
                        else
                        {
                            obj = new Dueno();
                        }
                    }
                }
            }
            return obj;
        }

        public string eliminar(Dueno entidad)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Dueno> listado()
        {
            throw new NotImplementedException();
        }

    }
}
