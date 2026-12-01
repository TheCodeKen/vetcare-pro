using Microsoft.Data.SqlClient;
using VetCarePro.Models;
using VetCarePro.Repository;

namespace VetCarePro.DAO
{
    public class ServicioDAO : IServicio
    {
        private readonly string cadena;

        public ServicioDAO(IConfiguration config)
        {
            cadena = config.GetConnectionString("cn") ?? string.Empty;
        }

        public IEnumerable<Servicio> Listar()
        {
            List<Servicio> lista = new List<Servicio>();
            string query = "SELECT Nombre, Descripcion, Precio FROM Servicio ORDER BY Precio ASC";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Servicio
                            {
                                Nombre = dr["Nombre"].ToString() ?? "",
                                Descripcion = dr["Descripcion"]?.ToString() ?? "",
                                Precio = Convert.ToDecimal(dr["Precio"])
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}
