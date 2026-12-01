using Microsoft.Data.SqlClient;
using VetCarePro.Models;
using VetCarePro.Repository;
using System.Data;

namespace VetCarePro.DAO
{
    public class EstadoCitaDAO: IEstadoCita
    {
        private readonly string cadena;
        public EstadoCitaDAO(IConfiguration config) { cadena = config.GetConnectionString("cn") ?? string.Empty; }
        public IEnumerable<EstadoCita> ListarEstados()
        {
            List<EstadoCita> temporal = new List<EstadoCita>();
            string spName = "sp_ListarEstadosCita";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(spName, cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            temporal.Add(new EstadoCita
                            {
                                IdEstado = (int)dr["IdEstado"],
                                Estado = dr["Estado"].ToString()
                            });
                        }
                    }
                }
            }
            return temporal;
        }
    }
}
