using Microsoft.Data.SqlClient;
using VetCarePro.Models;
using VetCarePro.Repository;
using VetCarePro.ViewsModel;
using System.Data;

namespace VetCarePro.DAO
{
    public class CitaDAO : ICita
    {
        private readonly string cadena;
        public CitaDAO(IConfiguration config) { cadena = config.GetConnectionString("cn") ?? string.Empty; }

        public string actualizar(Cita entidad)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand("sp_ActualizarCita", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCita", entidad.IdCita);
                    cmd.Parameters.AddWithValue("@IdMascota", entidad.IdMascota);
                    cmd.Parameters.AddWithValue("@Motivo", entidad.Motivo);
                    cmd.Parameters.AddWithValue("@IdDueno", entidad.IdDueno);

                    cn.Open();
                    int resultado = Convert.ToInt32(cmd.ExecuteScalar());

                    if (resultado == 0) return "La cita no existe o no le pertenece.";
                    if (resultado == -1) return "Solo se pueden editar citas pendientes.";
                    if (resultado == -2) return "La mascota seleccionada no es suya.";
                    return "Cita actualizada correctamente";
                }
            }
            catch
            {
                return "Ocurrió un error al actualizar la cita";
            }
        }

        public int ActualizarEstadoCita(int idCita, int nuevoIdEstado, int? idVeterinario = null)
        {
            try
            {
                using var cn = new SqlConnection(cadena);
                using var cmd = new SqlCommand("sp_ActualizarEstadoCita", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdCita", idCita);
                cmd.Parameters.AddWithValue("@NuevoIdEstado", nuevoIdEstado);
                cmd.Parameters.AddWithValue("@IdVeterinario", (object?)idVeterinario ?? DBNull.Value);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0 ? 1 : 0;
            }
            catch (SqlException) { return 0; }
        }

        public string agregar(Cita entidad)
        {
            throw new NotImplementedException();
        }

        public Cita buscar(int id)
        {
            throw new NotImplementedException();
        }

        public CitaListadoViewModel? BuscarCita(int idCita, int idDueno)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerCitaPorId", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCita", idCita);
                cmd.Parameters.AddWithValue("@IdDueno", idDueno);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new CitaListadoViewModel
                    {
                        IdCita = dr.GetInt32(dr.GetOrdinal("IdCita")),
                        FechaCita = DateOnly.FromDateTime(dr.GetDateTime(dr.GetOrdinal("FechaCita"))),
                        HoraCita = dr.GetTimeSpan(dr.GetOrdinal("HoraCita")),
                        Motivo = dr["Motivo"]?.ToString(),
                        FechaCreacion = DateOnly.FromDateTime(dr.GetDateTime(dr.GetOrdinal("FechaCreacion"))),
                        IdMascota = dr.GetInt32(dr.GetOrdinal("IdMascota")),
                        NombreMascota = dr["NombreMascota"]?.ToString(),
                        IdEstado = dr.GetInt32(dr.GetOrdinal("IdEstado")),
                        EstadoCita = dr["EstadoCita"]?.ToString(),
                        IdAgenda = dr.GetInt32(dr.GetOrdinal("IdAgenda"))
                    };
                }
            }
        }


        public string eliminar(Cita entidad)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Cita> listado()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<DetalleCitaViewModel> ListarCitasPorVeterinario(int idVeterinario, int? idEstado, string nombreDueno)
        {
            List<DetalleCitaViewModel> temporal = new List<DetalleCitaViewModel>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ListarCitasVet", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdVeterinario", idVeterinario);
                    cmd.Parameters.AddWithValue("@IdEstado", (object)idEstado ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NombreDueno", (object)nombreDueno ?? DBNull.Value);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            temporal.Add(new DetalleCitaViewModel
                            {
                                idcita = (int)dr["IdCita"],
                                fechacita = Convert.ToDateTime(dr["FechaCita"]),
                                horacita = dr.GetTimeSpan(dr.GetOrdinal("HoraCita")),
                                estado = dr["Estado"].ToString(),
                                especie = dr["Especie"].ToString(),
                                nombredueno = dr["NombreDueno"].ToString(),
                                nombremascota = dr["NombreMascota"].ToString(),
                            });
                        }
                    }
                }
            }
            return temporal;
        }

        public IEnumerable<CitaListadoViewModel> MisCitas(int idDueno)
        {
            var lista = new List<CitaListadoViewModel>();

            using (SqlConnection cn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("sp_ListarCitasPorDueno", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdDueno", idDueno);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new CitaListadoViewModel
                        {
                            IdCita = dr.GetInt32(dr.GetOrdinal("IdCita")),
                            FechaCita = DateOnly.FromDateTime(dr.GetDateTime(dr.GetOrdinal("FechaCita"))),
                            HoraCita = dr.GetTimeSpan(dr.GetOrdinal("HoraCita")),
                            Motivo = dr["Motivo"]?.ToString(),
                            FechaCreacion = DateOnly.FromDateTime(dr.GetDateTime(dr.GetOrdinal("FechaCreacion"))),
                            IdMascota = dr.GetInt32(dr.GetOrdinal("IdMascota")),
                            NombreMascota = dr["NombreMascota"].ToString(),
                            IdEstado = dr.GetInt32(dr.GetOrdinal("IdEstado")),
                            EstadoCita = dr["EstadoCita"].ToString(),
                            IdAgenda = dr.GetInt32(dr.GetOrdinal("IdAgenda"))
                        });
                    }
                }
            }
            return lista;
        }

        public int? ObtenerMascotaDeCitaAsignada(int idCita, int idVeterinario)
        {
            using var cn = new SqlConnection(cadena);
            using var cmd = new SqlCommand("""
                SELECT c.IdMascota
                FROM dbo.Cita AS c
                INNER JOIN dbo.AgendaVeterinario AS a ON a.IdAgenda = c.IdAgenda
                WHERE c.IdCita = @IdCita AND a.IdVeterinario = @IdVeterinario
                """, cn);
            cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = idCita;
            cmd.Parameters.Add("@IdVeterinario", SqlDbType.Int).Value = idVeterinario;
            cn.Open();
            return cmd.ExecuteScalar() as int?;
        }

        public DetalleCitaViewModel ObtenerCitaPorId(int idCita)
        {
            DetalleCitaViewModel cita = null;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_VerDetalleCita", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCita", idCita);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            cita = new DetalleCitaViewModel
                            {
                                idcita = Convert.ToInt32(dr["IdCita"]),
                                fechacita = Convert.ToDateTime(dr["FechaCita"]),
                                horacita = (TimeSpan)dr["HoraCita"],
                                estado = dr["Estado"].ToString(),
                                especie = dr["Especie"].ToString(),
                                nombremascota = dr["NombreMascota"].ToString(),
                                nombredueno = dr["NombreDueno"].ToString() + " " + dr["ApellidoDueno"].ToString()
                            };
                        }
                    }
                }
            }
            return cita;
        }

        public int RegistrarCita(Cita objeto)
        {
            int idGenerado = 0;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                //iniciar transaccion
                using (SqlTransaction tran = cn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_RegistrarCita", cn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@IdAgenda", objeto.IdAgenda);
                            cmd.Parameters.AddWithValue("@IdDueno", objeto.IdDueno);
                            cmd.Parameters.AddWithValue("@IdMascota", objeto.IdMascota);
                            cmd.Parameters.AddWithValue("@FechaCita", objeto.FechaCita);
                            cmd.Parameters.AddWithValue("@HoraCita", objeto.HoraCita);
                            cmd.Parameters.AddWithValue("@Motivo", objeto.Motivo);

                            object result = cmd.ExecuteScalar();
                            idGenerado = Convert.ToInt32(result);
                        }

                        //si todo sale bien
                        tran.Commit();
                    }
                    catch (SqlException ex)
                    {
                        try { if (tran.Connection != null) tran.Rollback(); } catch { /* conservar el error original */ }
                        idGenerado = -ex.Number;
                    }
                    catch (Exception)
                    {
                        try { if (tran.Connection != null) tran.Rollback(); } catch { /* conservar el error original */ }
                        idGenerado = -1;
                    }
                }
            }

            return idGenerado;
        }

        //-------METODO REPORTE CITA MENSUAL
        public Paginado<ReporteCitaSemanalVM> ReporteCitaMes(int idVeterinario, DateOnly fechaInicio, DateOnly fechaFin, int page, int pageSize)
        {
            var resultado = new Paginado<ReporteCitaSemanalVM>();

            using SqlConnection cn = new SqlConnection(cadena);
            using SqlCommand cmd = new SqlCommand(
                "sp_ReporteCitasRangoVeterinario", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdVeterinario", idVeterinario);
            cmd.Parameters.AddWithValue("@FechaInicio",
                fechaInicio.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@FechaFin",
                fechaFin.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@PageNumber", page);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                resultado.Total = dr.GetInt32(0);
            }

            dr.NextResult();
            while (dr.Read())
            {
                resultado.Items.Add(new ReporteCitaSemanalVM
                {
                    IdCita = dr.GetInt32(0),
                    FechaCita = DateOnly.FromDateTime(dr.GetDateTime(1)),
                    HoraCita = dr.GetTimeSpan(2),
                    Motivo = dr.IsDBNull(3) ? null : dr.GetString(3),
                    IdEstado = dr.GetInt32(4),
                    Mascota = dr.GetString(5),
                    Dueno = dr.GetString(6)
                });
            }

            return resultado;
        }

        //----METODO REPORTE CITAS POR SEMANA
        public Paginado<ReporteCitaSemanalVM> ReporteCitaSemana(int idVeterinario, DateOnly fechaReferencia, int page, int pageSize)
        {
            var resultado = new Paginado<ReporteCitaSemanalVM>();

            using SqlConnection cn = new SqlConnection(cadena);
            using SqlCommand cmd = new SqlCommand(
                "sp_ReporteCitasSemanaVeterinario", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdVeterinario", idVeterinario);
            cmd.Parameters.AddWithValue("@FechaReferencia",
                fechaReferencia.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@PageNumber", page);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                resultado.Total = dr.GetInt32(0);
            }

            dr.NextResult();
            while (dr.Read())
            {
                resultado.Items.Add(new ReporteCitaSemanalVM
                {
                    IdCita = dr.GetInt32(0),
                    FechaCita = DateOnly.FromDateTime(dr.GetDateTime(1)),
                    HoraCita = dr.GetTimeSpan(2),
                    Motivo = dr.IsDBNull(3) ? null : dr.GetString(3),
                    IdEstado = dr.GetInt32(4),
                    Mascota = dr.GetString(5),
                    Dueno = dr.GetString(6)
                });
            }

            return resultado;
        }

        public DetalleCita VerDetalleCita(int idCita)
        {
            DetalleCita temporal = new DetalleCita();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_VerDetalleCita", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCita", idCita);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            temporal = new DetalleCita
                            {
                                idcita = (int)dr["IdCita"],
                                fechacita = (DateTime)dr["FechaCita"],
                                horacita = dr.GetTimeSpan(dr.GetOrdinal("HoraCita")),
                                motivo = dr["Motivo"].ToString(),
                                fechacreacion = (DateTime)dr["FechaCreacion"],
                                estado = dr["Estado"].ToString(),
                                nombremascota = dr["NombreMascota"].ToString(),
                                especie = dr["Especie"].ToString(),
                                raza = dr["Raza"].ToString(),
                                nombredueno = dr["NombreDueno"].ToString(),
                                apellidodueno = dr["ApellidoDueno"].ToString(),
                                telefonodueno = dr["TelefonoDueno"].ToString(),
                            };
                        }
                    }
                }
            }
            return temporal;
        }        

    }
}
