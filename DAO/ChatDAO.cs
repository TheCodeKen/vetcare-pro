using Microsoft.Data.SqlClient;
using VetCarePro.Repository;
using System.Data;

namespace VetCarePro.DAO
{
    /// <summary>
    /// Acceso a datos del asistente virtual. Devuelve el texto ya armado para mostrarse en el chat.
    /// </summary>
    public class ChatDAO : IChat
    {
        private readonly string cadena;

        public ChatDAO(IConfiguration config)
        {
            cadena = config.GetConnectionString("cn") ?? string.Empty;
        }

        public List<DateTime> ObtenerDiasConCupo(IEnumerable<DateTime> fechas)
        {
            List<DateTime> disponibles = new List<DateTime>();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                foreach (DateTime fecha in fechas)
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerDiponibilidadPorFechav2", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows) disponibles.Add(fecha);
                        }
                    }
                }
            }
            return disponibles;
        }

        public string ObtenerMascotas(int idDueno)
        {
            string resultado = "🐾 TUS MASCOTAS REGISTRADAS:\n";
            string conexion = cadena;
            if (string.IsNullOrWhiteSpace(conexion)) return "Error de conexión.";

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ListaMascotasPorDueno", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdDueno", SqlDbType.Int).Value = idDueno;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool tieneMascotas = false;
                        while (reader.Read())
                        {
                            tieneMascotas = true;
                            string nombre = reader["Nombre"].ToString() ?? "";
                            string especie = reader["Especie"].ToString() ?? "";
                            string raza = reader["Raza"] != DBNull.Value ? reader["Raza"].ToString() ?? "" : "";
                            string detalleRaza = string.IsNullOrEmpty(raza) ? "" : $", {raza}";

                            resultado += $"🔹 {nombre} ({especie}{detalleRaza})\n";
                        }
                        if (!tieneMascotas) return "No tienes mascotas registradas 🐾";
                    }
                }
            }
            return resultado;
        }

        public string ObtenerCitas(int idDueno)
        {
            string resultado = "📅 TU HISTORIAL DE CITAS:\n";
            string conexion = cadena;
            if (string.IsNullOrWhiteSpace(conexion)) return "Error de conexión.";

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ListarCitasPorDueno", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdDueno", SqlDbType.Int).Value = idDueno;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool tieneCitas = false;
                        while (reader.Read())
                        {
                            tieneCitas = true;
                            DateTime fecha = Convert.ToDateTime(reader["FechaCita"]);

                            TimeSpan hora = (TimeSpan)reader["HoraCita"];
                            string horaFormateada = hora.ToString(@"hh\:mm");

                            string mascota = reader["NombreMascota"].ToString() ?? "";
                            string estado = reader["EstadoCita"].ToString() ?? "";
                            string motivo = reader["Motivo"] != DBNull.Value ? reader["Motivo"].ToString() ?? "" : "Sin motivo especificado";

                            resultado += $"🐶 {mascota} | {fecha:dd/MM/yyyy} a las {horaFormateada} | {estado}\n📝 Motivo: {motivo}\n\n";
                        }
                        if (!tieneCitas) return "No tienes citas registradas 📅";
                    }
                }
            }
            return resultado;
        }

        public string BuscarCitaPorTexto(int idDueno, string terminoBusqueda)
        {
            if (string.IsNullOrWhiteSpace(terminoBusqueda)) return "Indícame qué mascota buscas. 🔍";
            string resultado = $"🔍 CITAS DE '{terminoBusqueda.ToUpper()}':\n";
            string conexion = cadena;

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                string query = @"SELECT c.FechaCita, c.HoraCita, c.Motivo, m.Nombre AS NombreMascota, ec.Estado AS EstadoCita
                                 FROM Cita c 
                                 INNER JOIN Mascota m ON c.IdMascota = m.IdMascota
                                 INNER JOIN EstadoCita ec ON c.IdEstado = ec.IdEstado
                                 WHERE c.IdDueno = @IdDueno AND m.Nombre LIKE @Texto 
                                 ORDER BY c.FechaCita DESC, c.HoraCita DESC;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@IdDueno", SqlDbType.Int).Value = idDueno;
                    cmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 200).Value = "%" + terminoBusqueda + "%";
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool encontro = false;
                        while (reader.Read())
                        {
                            encontro = true;
                            DateTime fecha = Convert.ToDateTime(reader["FechaCita"]);
                            TimeSpan hora = (TimeSpan)reader["HoraCita"];
                            string motivo = reader["Motivo"] != DBNull.Value ? reader["Motivo"].ToString() ?? "" : "Sin motivo";

                            resultado += $"🐶 {reader["NombreMascota"]} | {fecha:dd/MM/yyyy} a las {hora:hh\\:mm} | {reader["EstadoCita"]}\n📝 Motivo: {motivo}\n\n";
                        }
                        if (!encontro) return $"No encontré citas registradas para '{terminoBusqueda}'.";
                    }
                }
            }
            return resultado;
        }

        public string ObtenerHistorialMedico(int idDueno, string mascota)
        {
            string resultado = $"🩺 HISTORIAL MÉDICO DE {mascota.ToUpper()}:\n\n";
            string conexion = cadena;

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                string query = @"SELECT TOP 3 h.FechaAtencion, h.Diagnostico, h.Tratamiento 
                                 FROM HistorialMedico h 
                                 INNER JOIN Mascota m ON h.IdMascota = m.IdMascota 
                                 WHERE m.IdDueno = @IdDueno AND m.Nombre LIKE @Texto 
                                 ORDER BY h.FechaAtencion DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@IdDueno", SqlDbType.Int).Value = idDueno;
                    cmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 100).Value = "%" + mascota + "%";
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool encontro = false;
                        while (reader.Read())
                        {
                            encontro = true;
                            DateTime fecha = Convert.ToDateTime(reader["FechaAtencion"]);
                            resultado += $"📅 {fecha:dd/MM/yyyy}\n⚠️ Diagnóstico: {reader["Diagnostico"]}\n💊 Tratamiento: {reader["Tratamiento"]}\n---\n";
                        }
                        if (!encontro) return $"No encontré historial médico registrado para '{mascota}'.";
                    }
                }
            }
            return resultado;
        }

        public string ConsultarPrecios(string servicio)
        {
            string resultado = "💰 TARIFARIO DE SERVICIOS:\n";
            string conexion = cadena;

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                string query = string.IsNullOrWhiteSpace(servicio)
                    ? "SELECT Nombre, Precio FROM Servicio"
                    : "SELECT Nombre, Precio FROM Servicio WHERE Nombre LIKE @Texto";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(servicio))
                        cmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 100).Value = "%" + servicio + "%";

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool encontro = false;
                        while (reader.Read())
                        {
                            encontro = true;
                            decimal precio = Convert.ToDecimal(reader["Precio"]);
                            resultado += $"✅ {reader["Nombre"]}: S/ {precio:F2}\n";
                        }
                        if (!encontro) return $"No encontré un servicio llamado '{servicio}'. Te sugiero consultar nuestro tarifario general.";
                    }
                }
            }
            return resultado;
        }

        public string ConsultarUltimoPago(int idDueno)
        {
            string resultado = "💳 TUS ÚLTIMOS PAGOS:\n\n";
            string conexion = cadena;

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                string query = @"SELECT TOP 3 p.MontoTotal, p.MetodoPago, p.FechaPago, m.Nombre AS Mascota
                                 FROM Pago p 
                                 INNER JOIN Cita c ON p.IdCita = c.IdCita 
                                 INNER JOIN Mascota m ON c.IdMascota = m.IdMascota
                                 WHERE c.IdDueno = @IdDueno 
                                 ORDER BY p.FechaPago DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@IdDueno", SqlDbType.Int).Value = idDueno;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool encontro = false;
                        while (reader.Read())
                        {
                            encontro = true;
                            DateTime fecha = Convert.ToDateTime(reader["FechaPago"]);
                            decimal monto = Convert.ToDecimal(reader["MontoTotal"]);
                            string metodo = reader["MetodoPago"].ToString() ?? "";
                            string mascota = reader["Mascota"].ToString() ?? "";

                            resultado += $"🐶 Mascota: {mascota}\n💵 Monto: S/ {monto:F2} ({metodo})\n📅 Fecha: {fecha:dd/MM/yyyy}\n---\n";
                        }
                        if (!encontro) return "No tienes registros de pagos recientes en el sistema.";
                    }
                }
            }
            return resultado;
        }

        public string ConsultarDisponibilidad(string diaTexto)
        {
            string resultado = "🗓️ DISPONIBILIDAD DE VETERINARIOS:\n\n";
            string conexion = cadena;
            DateTime hoy = DateTime.Today;
            DateTime fechaConsulta = hoy.AddDays(1);
            string termino = (diaTexto ?? string.Empty).Trim().ToLowerInvariant();
            if (termino.Contains("pasado mañana") || termino.Contains("pasado manana")) fechaConsulta = hoy.AddDays(2);
            else if (termino.Contains("hoy")) fechaConsulta = hoy;
            else if (termino.Contains("mañana") || termino.Contains("manana")) fechaConsulta = hoy.AddDays(1);
            else if (DateTime.TryParse(termino, out var fechaExplicita)) fechaConsulta = fechaExplicita.Date;
            else
            {
                string[] dias = { "domingo", "lunes", "martes", "miércoles", "miercoles", "jueves", "viernes", "sábado", "sabado" };
                string diaEncontrado = dias.FirstOrDefault(d => termino.Contains(d));
                if (!string.IsNullOrEmpty(diaEncontrado))
                {
                    int objetivo = diaEncontrado switch
                    {
                        "domingo" => 0, "lunes" => 1, "martes" => 2, "miércoles" or "miercoles" => 3,
                        "jueves" => 4, "viernes" => 5, "sábado" or "sabado" => 6, _ => -1
                    };
                    int actual = (int)hoy.DayOfWeek;
                    int salto = (objetivo - actual + 7) % 7;
                    fechaConsulta = hoy.AddDays(salto == 0 ? 7 : salto);
                }
            }
            if (fechaConsulta < hoy) return "La fecha indicada ya pasó. Consulta una fecha futura.";

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerDiponibilidadPorFechav2", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = fechaConsulta;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool hayCupos = false;
                        resultado += $"Turnos para el {fechaConsulta:dd/MM/yyyy}:\n";

                        while (reader.Read())
                        {
                            hayCupos = true;
                            TimeSpan inicio = (TimeSpan)reader["HoraInicio"];
                            TimeSpan fin = (TimeSpan)reader["HoraFin"];
                            string nombreVet = reader["NombreVeterinario"].ToString() ?? "";
                            int cupos = Convert.ToInt32(reader["CupoDisponible"]);

                            resultado += $"👨‍⚕️ Dr(a). {nombreVet} | ⏰ {inicio:hh\\:mm} - {fin:hh\\:mm} | Cupos: {cupos}\n";
                        }

                        if (!hayCupos)
                        {
                            return $"Lo siento, por el momento no hay cupos disponibles para el {fechaConsulta:dd/MM/yyyy} 😔. ¿Deseas consultar para otro día?";
                        }
                    }
                }
            }

            resultado += "\n👉 Para agendar, por favor usa el botón 'Reservar Cita' en el menú superior.";
            return resultado;
        }
    }
}
