-- Aprovisionamiento exclusivo de Compose. Ejecutar después del seed.
USE [Veterinario_Demo];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'Veterinario_Demo'
    THROW 51020, 'Contexto incorrecto para verificar el demo.', 1;
IF (SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo')) <> 12
    OR (SELECT COUNT(*) FROM sys.procedures WHERE schema_id = SCHEMA_ID(N'dbo')) <> 42
    OR OBJECT_ID(N'dbo.ufn_DiaSemana', N'FN') IS NULL
    OR OBJECT_ID(N'dbo.ufn_Estado', N'FN') IS NULL
    THROW 51021, 'El esquema recuperado está incompleto.', 1;
IF (SELECT COUNT(*) FROM dbo.Usuario) <> 25
    OR (SELECT COUNT(*) FROM dbo.Veterinario) <> 5
    OR (SELECT COUNT(*) FROM dbo.Dueno) <> 20
    OR (SELECT COUNT(*) FROM dbo.Mascota) <> 30
    OR (SELECT COUNT(*) FROM dbo.AgendaVeterinario) <> 25
    OR (SELECT COUNT(*) FROM dbo.Servicio) <> 10
    OR (SELECT COUNT(*) FROM dbo.Cita) <> 100
    OR (SELECT COUNT(*) FROM dbo.HistorialMedico) <> 40
    OR (SELECT COUNT(*) FROM dbo.Pago) <> 40
    OR (SELECT COUNT(*) FROM dbo.CitaServicio) <> 60
    OR (SELECT COUNT(*) FROM dbo.Rol) <> 2
    OR (SELECT COUNT(*) FROM dbo.EstadoCita) <> 3
    OR EXISTS (SELECT 1 FROM dbo.Usuario
               WHERE LEN(PasswordHash) <> 60 OR PasswordHash NOT LIKE '$2[aby]$%')
    THROW 51022, 'Los datos iniciales están incompletos.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Usuario u JOIN dbo.Dueno d ON d.IdUsuario = u.IdUsuario
               WHERE u.Email = 'dueno01@example.com' AND u.IdRol = 1)
    OR NOT EXISTS (SELECT 1 FROM dbo.Usuario u JOIN dbo.Veterinario v ON v.IdUsuario = u.IdUsuario
                   WHERE u.Email = 'veterinario01@example.com' AND u.IdRol = 2)
    THROW 51023, 'Falta una de las cuentas ficticias esperadas o su rol.', 1;
IF EXISTS (SELECT 1 FROM dbo.Cita c JOIN dbo.Mascota m ON m.IdMascota = c.IdMascota
           WHERE c.IdDueno <> m.IdDueno)
    THROW 51024, 'Una cita inicial no coincide con el dueño de la mascota.', 1;
GO

USE [master];
GO
CREATE LOGIN [veterinaria_app] WITH PASSWORD = '$(AppPassword)',
    DEFAULT_DATABASE = [Veterinario_Demo], CHECK_POLICY = ON;
GO
USE [Veterinario_Demo];
GO
CREATE USER [veterinaria_app] FOR LOGIN [veterinaria_app] WITH DEFAULT_SCHEMA = [dbo];
GO

-- Solo procedimientos referenciados por los DAO.
GRANT EXECUTE ON OBJECT::dbo.[sp_ActualizarAgendaVet] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ActualizarCita] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ActualizarEstadoCita] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ActualizarMascota] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_buscarAgendaPor_Id] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_buscarDueno] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_BuscarMascotaPorId] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_buscarVeterinario] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_buscarVeterinario_id] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ConsultarHorasOcupadas] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ContarCitasPorAgenda] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_EliminarAgenda] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_EliminarMascota] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_insertar_dueno] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_insertar_mascota] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_insertar_usuario] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_insertar_veterinario] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ListaMascotasPorDueno] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ListarAgendasVeter] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ListarCitasPorDueno] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ListarCitasVet] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ListarEstadosCita] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ListarHistorialesMedicos] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ObtenerCitaPorId] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ObtenerDiponibilidadPorFechav2] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ObtenerHistorialMedicoPorCitaDueno] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ObtenerHoraFin] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ObtenerInfoInicial] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ObtenerResumenCitasVeterinario] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_RegistrarAgendaVet] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_RegistrarAtencionMedica] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_RegistrarCita] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ReporteCitasRangoVeterinario] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_ReporteCitasSemanaVeterinario] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_usuario_buscar_por_email] TO [veterinaria_app];
GRANT EXECUTE ON OBJECT::dbo.[sp_VerDetalleCita] TO [veterinaria_app];

-- Lecturas SQL parametrizadas que todavía residen en los DAO.
GRANT SELECT ON OBJECT::dbo.Cita (IdCita, IdAgenda, IdDueno, IdMascota, FechaCita, HoraCita, Motivo, IdEstado) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.AgendaVeterinario (IdAgenda, IdVeterinario) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.Mascota (IdMascota, IdDueno, Nombre) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.EstadoCita (IdEstado, Estado) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.HistorialMedico (IdMascota, FechaAtencion, Diagnostico, Tratamiento) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.Servicio (Nombre, Descripcion, Precio) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.Pago (IdCita, MontoTotal, MetodoPago, FechaPago) TO [veterinaria_app];
GRANT SELECT ON OBJECT::dbo.Dueno (IdDueno, IdUsuario, Nombre, Apellido, Telefono, Direccion) TO [veterinaria_app];
-- Compatibilidad con la migración BCrypt al iniciar sesión.
GRANT SELECT ON OBJECT::dbo.Usuario (IdUsuario) TO [veterinaria_app];
GRANT UPDATE ON OBJECT::dbo.Usuario (PasswordHash) TO [veterinaria_app];
GO
