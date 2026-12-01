using Microsoft.Data.SqlClient;
using VetCarePro.Models;
using VetCarePro.Repository;
using System.Data;

namespace VetCarePro.DAO
{
    public class MascotaDAO : IMascota
    {
        private readonly string cadena;
        public MascotaDAO(IConfiguration config) { cadena = config.GetConnectionString("cn") ?? string.Empty; }

        public string actualizar(Mascota entidad)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ActualizarMascota", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdMascota", entidad.idmascota);
                        cmd.Parameters.AddWithValue("@IdDueno", entidad.iddueno);
                        cmd.Parameters.AddWithValue("@Nombre", entidad.nombre);
                        cmd.Parameters.AddWithValue("@Especie", entidad.especie);

                        // Manejo de nulos al enviar a la BD
                        cmd.Parameters.AddWithValue("@Raza", string.IsNullOrEmpty(entidad.raza) ? DBNull.Value : entidad.raza);
                        cmd.Parameters.AddWithValue("@FechaNacimiento", entidad.fechanacimiento == default ? DBNull.Value : entidad.fechanacimiento);
                        cmd.Parameters.AddWithValue("@Peso", entidad.peso == 0 ? DBNull.Value : entidad.peso);

                        cn.Open();
                        int filas = Convert.ToInt32(cmd.ExecuteScalar());

                        if (filas == 0)
                            return "No se pudo actualizar la mascota (no existe o no le pertenece).";

                        return "Mascota actualizada correctamente.";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = "Ha ocurrido un error al actualizar la mascota: " + ex.Message;
            }
            return mensaje;
        }

        public string agregar(Mascota entidad)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_insertar_mascota", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdDueno", entidad.iddueno);
                        cmd.Parameters.AddWithValue("@Nombre", entidad.nombre);
                        cmd.Parameters.AddWithValue("@Especie", entidad.especie);

                        // Manejo de nulos al enviar a la BD
                        cmd.Parameters.AddWithValue("@Raza", string.IsNullOrEmpty(entidad.raza) ? DBNull.Value : entidad.raza);
                        cmd.Parameters.AddWithValue("@FechaNacimiento", entidad.fechanacimiento == default ? DBNull.Value : entidad.fechanacimiento);
                        cmd.Parameters.AddWithValue("@Peso", entidad.peso == 0 ? DBNull.Value : entidad.peso);

                        cn.Open();
                        int i = cmd.ExecuteNonQuery();
                        mensaje = "Mascota registrada correctamente.";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }
            return mensaje;
        }

        public Mascota buscar(int id)
        {
            Mascota mascota = new Mascota(); // Inicializar para evitar null references

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarMascotaPorId", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdMascota", id);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                mascota = new Mascota
                                {
                                    idmascota = (int)dr["IdMascota"],
                                    iddueno = (int)dr["IdDueno"],
                                    nombre = dr["Nombre"].ToString()!,
                                    especie = dr["Especie"].ToString()!,

                                    // Lectura segura de campos que permiten NULL
                                    raza = dr["Raza"] != DBNull.Value ? dr["Raza"].ToString()! : "",

                                    fechanacimiento = dr["FechaNacimiento"] != DBNull.Value
                                        ? DateOnly.FromDateTime((DateTime)dr["FechaNacimiento"])
                                        : default,

                                    peso = dr["Peso"] != DBNull.Value ? (decimal)dr["Peso"] : 0
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Aquí podrías registrar el error en un log
                throw;
            }
            return mascota;
        }

        public IEnumerable<Mascota> BuscarMascotasPorDueno(int idDueno)
        {
            var lista = new List<Mascota>();

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    // Nota: Asegúrate de que el Procedure se llame exactamente así en tu SQL
                    using (SqlCommand cmd = new SqlCommand("sp_ListaMascotasPorDueno", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdDueno", idDueno);

                        cn.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                lista.Add(new Mascota
                                {
                                    idmascota = (int)dr["IdMascota"],
                                    iddueno = (int)dr["IdDueno"],
                                    nombre = dr["Nombre"].ToString()!,
                                    especie = dr["Especie"].ToString()!,

                                    // Lectura segura de campos que permiten NULL
                                    raza = dr["Raza"] != DBNull.Value ? dr["Raza"].ToString()! : "",

                                    fechanacimiento = dr["FechaNacimiento"] != DBNull.Value
                                        ? DateOnly.FromDateTime((DateTime)dr["FechaNacimiento"])
                                        : default,

                                    peso = dr["Peso"] != DBNull.Value ? (decimal)dr["Peso"] : 0
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return lista;
        }

        public string eliminar(Mascota entidad)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand("sp_EliminarMascota", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdMascota", entidad.idmascota);
                    cmd.Parameters.AddWithValue("@IdDueno", entidad.iddueno);

                    cn.Open();
                    int resultado = Convert.ToInt32(cmd.ExecuteScalar());

                    if (resultado == -1)
                        return "No se puede eliminar la mascota porque tiene citas registradas.";

                    if (resultado == 0)
                        return "No se encontró la mascota o no le pertenece.";

                    return "Mascota eliminada correctamente.";
                }
            }
            catch
            {
                return "Ocurrió un error al eliminar la mascota.";
            }
        }

        public IEnumerable<Mascota> listado()
        {
            throw new NotImplementedException();
        }
    }
}