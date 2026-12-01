using Microsoft.Data.SqlClient;
using VetCarePro.Models;
using VetCarePro.Repository;
using System.Data;

namespace VetCarePro.DAO
{
    public class HistorialDAO: IHistorial
    {
        private readonly string cadena;
        public HistorialDAO(IConfiguration config) { cadena = config.GetConnectionString("cn") ?? string.Empty; }
        public HistorialMedico ObtenerInfoInicial(int idCita)
        {
            HistorialMedico info = new HistorialMedico();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerInfoInicial", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCita", idCita);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            info = new HistorialMedico
                            {
                                IdMascota = (int)dr["IdMascota"],
                                NombreMascota = dr["NombreMascota"].ToString()
                            };
                        }
                    }
                }
            }
            return info;
        }

        public int RegistrarAtencionMedica(HistorialMedico model)
        {
            int resultado = 0;

            try
            {
                using var cn = new SqlConnection(cadena);
                using var cmd = new SqlCommand("sp_RegistrarAtencionMedica", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdCita", model.IdCita);
                cmd.Parameters.AddWithValue("@IdMascota", model.IdMascota);
                cmd.Parameters.AddWithValue("@Diagnostico", model.Diagnostico);
                cmd.Parameters.AddWithValue("@Tratamiento", model.Tratamiento);
                cmd.Parameters.AddWithValue("@Observaciones", string.IsNullOrEmpty(model.Observaciones) ? (object)DBNull.Value : model.Observaciones);
                cn.Open();
                cmd.ExecuteNonQuery();
                resultado = 1;
            }
            catch (SqlException) { resultado = 0; }
            return resultado;
        }

        public IEnumerable<HistorialMedico> ListarHistorialesPorVeterinario(int idVeterinario)
        {
            List<HistorialMedico> lista = new List<HistorialMedico>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ListarHistorialesMedicos", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdVeterinario", idVeterinario);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new HistorialMedico
                            {
                                IdHistorial = Convert.ToInt32(dr["IdHistorial"]),
                                NombreMascota = dr["NombreMascota"].ToString(),
                                NombreDueno = dr["NombreDueno"].ToString(),
                                FechaAtencion = Convert.ToDateTime(dr["FechaAtencion"]),
                                Diagnostico = dr["Diagnostico"].ToString(),
                                Tratamiento = dr["Tratamiento"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public IEnumerable<HistorialMedico> VerMiHistorialMedico(int idCita)
        {
            var lista = new List<HistorialMedico>();

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerHistorialMedicoPorCitaDueno", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCita", idCita);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new HistorialMedico
                        {
                            IdHistorial = dr.GetInt32(0),
                            IdCita = dr.GetInt32(1),
                            IdMascota = dr.GetInt32(2),
                            IdVeterinario = dr.GetInt32(3),
                            Diagnostico = dr.GetString(4),
                            Tratamiento = dr.GetString(5),
                            Observaciones = dr.GetString(6),
                            FechaAtencion = dr.GetDateTime(7),
                            NombreMascota = dr.GetString(8),
                            NombreDueno = dr.GetString(9)
                        });
                    }
                }
            }

            return lista;
        }
    }
}
