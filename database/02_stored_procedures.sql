USE [Veterinario_Demo];
GO
IF DB_NAME() <> N'Veterinario_Demo' THROW 51000, 'Base incorrecta', 1;
GO
/****** Object:  UserDefinedFunction [dbo].[ufn_DiaSemana] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   FUNCTION [dbo].[ufn_DiaSemana] (@Fecha DATE)
RETURNS INT
AS
BEGIN
    RETURN (DATEPART(WEEKDAY, @Fecha) + @@DATEFIRST - 1) % 7;
END;

GO
/****** Object:  UserDefinedFunction [dbo].[ufn_Estado] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*------------------------------------------------------------------------------
  5) FUNCIONES AUXILIARES
------------------------------------------------------------------------------*/
CREATE   FUNCTION [dbo].[ufn_Estado] (@Nombre VARCHAR(20))
RETURNS INT
AS
BEGIN
    RETURN CASE UPPER(@Nombre) WHEN 'PENDIENTE' THEN 1 WHEN 'ATENDIDA' THEN 2 WHEN 'CANCELADA' THEN 3 END;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ActualizarAgendaVet] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ActualizarAgendaVet]
    @IdAgenda INT, @HoraInicio TIME, @HoraFin TIME, @CupoMaximoNuevo INT
AS
BEGIN
    -- sin SET NOCOUNT ON: AgendaDAO.ActualizarAgenda usa ExecuteNonQuery() > 0
    SET XACT_ABORT ON;
    DECLARE @Cancel INT = dbo.ufn_Estado('CANCELADA'), @Hoy DATE = CAST(GETDATE() AS DATE);
    IF NOT EXISTS (SELECT 1 FROM dbo.AgendaVeterinario WHERE IdAgenda = @IdAgenda) THROW 50030, N'La agenda no existe.', 1;
    IF @HoraInicio >= @HoraFin THROW 50031, N'La hora de inicio debe ser menor que la de fin.', 1;
    IF @CupoMaximoNuevo <= 0 THROW 50032, N'El cupo máximo debe ser mayor que cero.', 1;

    DECLARE @MaxOcupado INT = ISNULL((SELECT MAX(n) FROM (SELECT COUNT(*) AS n FROM dbo.Cita
        WHERE IdAgenda = @IdAgenda AND FechaCita >= @Hoy AND IdEstado <> @Cancel GROUP BY FechaCita) t), 0);
    IF @CupoMaximoNuevo < @MaxOcupado THROW 50033, N'No puede reducir el cupo por debajo de las citas ya reservadas en una fecha futura.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Cita WHERE IdAgenda = @IdAgenda AND FechaCita >= @Hoy AND IdEstado <> @Cancel
               AND (HoraCita < @HoraInicio OR HoraCita >= @HoraFin))
        THROW 50034, N'Hay citas futuras fuera del nuevo horario.', 1;

    UPDATE dbo.AgendaVeterinario
    SET HoraInicio = @HoraInicio, HoraFin = @HoraFin, CupoMaximo = @CupoMaximoNuevo, CupoDisponible = @CupoMaximoNuevo
    WHERE IdAgenda = @IdAgenda;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ActualizarCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ActualizarCita]
    @IdCita INT, @IdMascota INT, @Motivo NVARCHAR(200), @IdDueno INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Pend INT = dbo.ufn_Estado('PENDIENTE');
    IF NOT EXISTS (SELECT 1 FROM dbo.Cita WHERE IdCita = @IdCita AND IdDueno = @IdDueno) BEGIN SELECT 0 AS Resultado; RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.Cita WHERE IdCita = @IdCita AND IdEstado = @Pend) BEGIN SELECT -1 AS Resultado; RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.Mascota WHERE IdMascota = @IdMascota AND IdDueno = @IdDueno) BEGIN SELECT -2 AS Resultado; RETURN; END
    UPDATE dbo.Cita SET IdMascota = @IdMascota, Motivo = @Motivo WHERE IdCita = @IdCita AND IdDueno = @IdDueno;
    SELECT @@ROWCOUNT AS Resultado;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ActualizarEstadoCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ActualizarEstadoCita]
    @IdCita INT, @NuevoIdEstado INT, @IdVeterinario INT = NULL
AS
BEGIN
    -- sin SET NOCOUNT ON para permitir que ExecuteNonQuery devuelva filas afectadas > 0
    SET XACT_ABORT ON;
    DECLARE @Pend INT = dbo.ufn_Estado('PENDIENTE'), @Aten INT = dbo.ufn_Estado('ATENDIDA'), @Cancel INT = dbo.ufn_Estado('CANCELADA');
    DECLARE @Actual INT, @VetCita INT;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Actual = c.IdEstado, @VetCita = av.IdVeterinario
        FROM dbo.Cita c WITH (UPDLOCK) INNER JOIN dbo.AgendaVeterinario av ON av.IdAgenda = c.IdAgenda
        WHERE c.IdCita = @IdCita;

        IF @VetCita IS NULL THROW 50010, N'La cita no existe.', 1;
        IF @IdVeterinario IS NOT NULL AND @IdVeterinario <> @VetCita THROW 50011, N'La cita no pertenece a este veterinario.', 1;
        IF @NuevoIdEstado NOT IN (@Aten, @Cancel) THROW 50012, N'Transición de estado no permitida.', 1;
        IF ISNULL(@Actual, 0) <> @Pend THROW 50013, N'Solo se pueden modificar citas pendientes.', 1;

        UPDATE dbo.Cita SET IdEstado = @NuevoIdEstado WHERE IdCita = @IdCita;
        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ActualizarMascota] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_ActualizarMascota]
    @IdMascota INT, @IdDueno INT, @Nombre NVARCHAR(50), @Especie NVARCHAR(50), @Raza NVARCHAR(50), @FechaNacimiento DATE, @Peso DECIMAL(5,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Mascota SET Nombre = @Nombre, Especie = @Especie, Raza = @Raza, FechaNacimiento = @FechaNacimiento, Peso = @Peso
    WHERE IdMascota = @IdMascota AND IdDueno = @IdDueno;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_buscarAgendaPor_Id] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_buscarAgendaPor_Id]
    @IdAgenda INT
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.sp_ObtenerAgendaPorId @IdAgenda = @IdAgenda;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_buscarDueno] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_buscarDueno]
    @IdDueno INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdDueno, IdUsuario, Nombre, Apellido, Telefono, Direccion FROM dbo.Dueno WHERE IdDueno = @IdDueno;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_buscarDueno_id] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_buscarDueno_id]
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdDueno, IdUsuario, Nombre, Apellido, Telefono, Direccion FROM Dueno WHERE IdUsuario = @IdUsuario;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_BuscarMascotaPorId] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_BuscarMascotaPorId]
    @IdMascota INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMascota, IdDueno, Nombre, Especie, Raza, FechaNacimiento, Peso FROM Mascota WHERE IdMascota = @IdMascota;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_buscarVeterinario] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_buscarVeterinario]
    @IdVeterinario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdVeterinario, IdUsuario, Nombre, Apellido FROM dbo.Veterinario WHERE IdVeterinario = @IdVeterinario;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_buscarVeterinario_id] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_buscarVeterinario_id]
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdVeterinario, IdUsuario, Nombre, Apellido FROM dbo.Veterinario WHERE IdUsuario = @IdUsuario;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ConsultarHorasOcupadas] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ConsultarHorasOcupadas]
    @IdAgenda INT, @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Cancel INT = dbo.ufn_Estado('CANCELADA');
    SELECT HoraCita FROM dbo.Cita
    WHERE IdAgenda = @IdAgenda AND FechaCita = @Fecha AND IdEstado <> @Cancel;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ContarCitasPorAgenda] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ContarCitasPorAgenda]
    @IdAgenda INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Pend INT = dbo.ufn_Estado('PENDIENTE');
    SELECT COUNT(*) FROM dbo.Cita
    WHERE IdAgenda = @IdAgenda AND IdEstado = @Pend AND FechaCita >= CAST(GETDATE() AS DATE);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarAgenda] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_EliminarAgenda]
    @IdAgenda INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Pend INT = dbo.ufn_Estado('PENDIENTE'), @Resultado INT = 0;
    IF EXISTS (SELECT 1 FROM dbo.Cita WHERE IdAgenda = @IdAgenda AND IdEstado = @Pend) SET @Resultado = -1;
    ELSE IF EXISTS (SELECT 1 FROM dbo.Cita WHERE IdAgenda = @IdAgenda) SET @Resultado = -2;
    ELSE
    BEGIN
        DELETE FROM dbo.AgendaVeterinario WHERE IdAgenda = @IdAgenda;
        SET @Resultado = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
    END
    SELECT @Resultado AS Resultado;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarMascota] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_EliminarMascota]
    @IdMascota INT, @IdDueno INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Mascota WHERE IdMascota = @IdMascota AND IdDueno = @IdDueno) BEGIN SELECT 0 AS Resultado; RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.Cita WHERE IdMascota = @IdMascota)
       OR EXISTS (SELECT 1 FROM dbo.HistorialMedico WHERE IdMascota = @IdMascota)
    BEGIN SELECT -1 AS Resultado; RETURN; END
    DELETE FROM dbo.Mascota WHERE IdMascota = @IdMascota AND IdDueno = @IdDueno;
    SELECT @@ROWCOUNT AS Resultado;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_insertar_dueno] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_insertar_dueno]
    @IdUsuario INT, @Nombre NVARCHAR(100), @Apellido NVARCHAR(100), @Telefono NVARCHAR(20), @Direccion NVARCHAR(200)
AS
BEGIN
    INSERT INTO dbo.Dueno (IdUsuario, Nombre, Apellido, Telefono, Direccion)
    VALUES (@IdUsuario, @Nombre, @Apellido, @Telefono, @Direccion);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_insertar_mascota] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- USUARIOS Y MASCOTAS
CREATE   PROCEDURE [dbo].[sp_insertar_mascota]
    @IdDueno INT, @Nombre NVARCHAR(50), @Especie NVARCHAR(50), @Raza NVARCHAR(50), @FechaNacimiento DATE, @Peso DECIMAL(5,2)
AS
BEGIN
    -- sin SET NOCOUNT ON para retorno compatible
    INSERT INTO dbo.Mascota (IdDueno, Nombre, Especie, Raza, FechaNacimiento, Peso)
    VALUES (@IdDueno, @Nombre, @Especie, @Raza, @FechaNacimiento, @Peso);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_insertar_usuario] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- GESTIÓN DE USUARIOS (Dueños y Veterinarios)

CREATE PROCEDURE [dbo].[sp_insertar_usuario]
    @email VARCHAR(100),
    @password VARCHAR(MAX),
    @idrol INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Usuario (Email, PasswordHash, IdRol) VALUES (@email, @password, @idrol);
    SELECT SCOPE_IDENTITY();
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_insertar_veterinario] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_insertar_veterinario]
    @IdUsuario INT, @Nombre NVARCHAR(100), @Apellido NVARCHAR(100)
AS
BEGIN
    INSERT INTO dbo.Veterinario (IdUsuario, Nombre, Apellido) VALUES (@IdUsuario, @Nombre, @Apellido);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ListaMascotasPorDueno] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ListaMascotasPorDueno]
    @IdDueno INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMascota, IdDueno, Nombre, Especie, Raza, FechaNacimiento, Peso FROM dbo.Mascota WHERE IdDueno = @IdDueno;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ListarAgendasVeter] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ListarAgendasVeter]
    @IdVeterinario INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Hoy DATE = CAST(GETDATE() AS DATE), @Cancel INT = dbo.ufn_Estado('CANCELADA');
    SELECT a.IdAgenda, a.DiaSemana, a.HoraInicio, a.HoraFin, a.CupoMaximo,
           a.CupoMaximo - o.Ocupadas AS CupoDisponible,
           f.ProximaFecha
    FROM dbo.AgendaVeterinario a
    CROSS APPLY (SELECT DATEADD(DAY, (a.DiaSemana - dbo.ufn_DiaSemana(@Hoy) + 7) % 7, @Hoy) AS ProximaFecha) f
    OUTER APPLY (SELECT COUNT(*) AS Ocupadas FROM dbo.Cita c
                 WHERE c.IdAgenda = a.IdAgenda AND c.FechaCita = f.ProximaFecha AND c.IdEstado <> @Cancel) o
    WHERE a.IdVeterinario = @IdVeterinario
    ORDER BY a.DiaSemana ASC, a.HoraInicio ASC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ListarCitasPorDueno] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_ListarCitasPorDueno]
    @IdDueno INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.IdCita, c.FechaCita, c.HoraCita, c.Motivo, c.FechaCreacion, m.IdMascota, m.Nombre AS NombreMascota, e.IdEstado, e.Estado AS EstadoCita, c.IdAgenda
    FROM Cita c INNER JOIN Mascota m ON c.IdMascota = m.IdMascota INNER JOIN EstadoCita e ON c.IdEstado = e.IdEstado
    WHERE c.IdDueno = @IdDueno;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ListarCitasVet] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ListarCitasVet]
    @IdVeterinario INT, 
    @IdEstado INT = NULL, 
    @NombreDueno NVARCHAR(100) = NULL 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        c.IdCita, 
        c.FechaCita, 
        c.HoraCita, 
        ec.Estado, 
        m.Especie, 
        m.Nombre AS NombreMascota, 
        d.Nombre + ' ' + d.Apellido AS NombreDueno 
    FROM Cita c 
    INNER JOIN AgendaVeterinario av ON c.IdAgenda = av.IdAgenda 
    INNER JOIN Mascota m ON c.IdMascota = m.IdMascota 
    INNER JOIN Dueno d ON c.IdDueno = d.IdDueno 
    INNER JOIN EstadoCita ec ON c.IdEstado = ec.IdEstado 
    WHERE av.IdVeterinario = @IdVeterinario 
      AND (@IdEstado IS NULL OR c.IdEstado = @IdEstado) 
      AND (@NombreDueno IS NULL OR @NombreDueno = '' OR d.Nombre LIKE '%' + @NombreDueno + '%' OR d.Apellido LIKE '%' + @NombreDueno + '%')
    ORDER BY c.FechaCita ASC, c.HoraCita ASC; 
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ListarEstadosCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_ListarEstadosCita]
AS
BEGIN
    SELECT IdEstado, Estado FROM EstadoCita ORDER BY IdEstado;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ListarHistorialesMedicos] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ListarHistorialesMedicos]
    @IdVeterinario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.IdHistorial, m.Nombre AS NombreMascota, d.Nombre + ' ' + d.Apellido AS NombreDueno,
           h.FechaAtencion, h.Diagnostico, h.Tratamiento
    FROM dbo.HistorialMedico h
    INNER JOIN dbo.Mascota m ON h.IdMascota = m.IdMascota
    INNER JOIN dbo.Dueno d ON m.IdDueno = d.IdDueno
    WHERE (@IdVeterinario IS NULL OR h.IdVeterinario = @IdVeterinario)
    ORDER BY h.FechaAtencion DESC;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ListarServicios] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*------------------------------------------------------------------------------
  7) COBROS Y SERVICIOS
------------------------------------------------------------------------------*/
CREATE   PROCEDURE [dbo].[sp_ListarServicios]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdServicio, Nombre, Descripcion, Precio FROM dbo.Servicio ORDER BY Nombre;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerAgendaPorId] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_ObtenerAgendaPorId]
    @IdAgenda INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdAgenda, IdVeterinario, DiaSemana, HoraInicio, HoraFin, CupoMaximo, CupoDisponible FROM AgendaVeterinario WHERE IdAgenda = @IdAgenda;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerCitaPorId] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_ObtenerCitaPorId]
    @IdCita INT, @IdDueno INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.IdCita, c.FechaCita, c.HoraCita, c.Motivo, c.FechaCreacion, m.IdMascota, m.Nombre AS NombreMascota, e.IdEstado, e.Estado AS EstadoCita, c.IdAgenda
    FROM Cita c INNER JOIN Mascota m ON c.IdMascota = m.IdMascota INNER JOIN EstadoCita e ON c.IdEstado = e.IdEstado
    WHERE c.IdCita = @IdCita AND c.IdDueno = @IdDueno;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerDiponibilidadPorFechav2] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ObtenerDiponibilidadPorFechav2]
    @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Cancel INT = dbo.ufn_Estado('CANCELADA');
    SELECT A.IdAgenda, A.IdVeterinario, ISNULL(V.Nombre, '') AS NombreVeterinario, A.HoraInicio, A.HoraFin,
           A.CupoMaximo, A.CupoMaximo - o.Ocupadas AS CupoDisponible
    FROM dbo.AgendaVeterinario A
    LEFT JOIN dbo.Veterinario V ON V.IdVeterinario = A.IdVeterinario
    OUTER APPLY (SELECT COUNT(*) AS Ocupadas FROM dbo.Cita c
                 WHERE c.IdAgenda = A.IdAgenda AND c.FechaCita = @Fecha AND c.IdEstado <> @Cancel) o
    WHERE A.DiaSemana = dbo.ufn_DiaSemana(@Fecha)
      AND @Fecha >= CAST(GETDATE() AS DATE)
      AND A.CupoMaximo - o.Ocupadas > 0
    ORDER BY A.HoraInicio;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerHistorialMedicoPorCitaDueno] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_ObtenerHistorialMedicoPorCitaDueno]
    @IdCita INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT hm.IdHistorial, hm.IdCita, hm.IdMascota, hm.IdVeterinario, hm.Diagnostico, hm.Tratamiento, ISNULL(hm.Observaciones, '') AS Observaciones, hm.FechaAtencion, m.Nombre AS NombreMascota, CONCAT(d.Nombre, ' ', d.Apellido) AS NombreDueno
    FROM HistorialMedico hm INNER JOIN Mascota m ON hm.IdMascota = m.IdMascota INNER JOIN Dueno d ON m.IdDueno = d.IdDueno
    WHERE hm.IdCita = @IdCita;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerHoraFin] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ObtenerHoraFin]
    @IdAgenda INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT HoraFin FROM dbo.AgendaVeterinario WHERE IdAgenda = @IdAgenda;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerInfoInicial] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ObtenerInfoInicial]
    @IdCita INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.IdCita,
        c.IdMascota,
        m.Nombre AS NombreMascota,
        c.IdDueno,
        d.Nombre + ' ' + d.Apellido AS NombreDueno,
        av.IdVeterinario
    FROM Cita c
    INNER JOIN Mascota m ON c.IdMascota = m.IdMascota
    INNER JOIN Dueno d ON c.IdDueno = d.IdDueno
    INNER JOIN AgendaVeterinario av ON c.IdAgenda = av.IdAgenda
    WHERE c.IdCita = @IdCita;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerPagoPorCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ObtenerPagoPorCita]
    @IdCita INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPago, IdCita, MontoTotal, FechaPago, MetodoPago FROM dbo.Pago WHERE IdCita = @IdCita;
    SELECT s.IdServicio, s.Nombre, cs.Cantidad, cs.Subtotal
    FROM dbo.CitaServicio cs INNER JOIN dbo.Servicio s ON s.IdServicio = cs.IdServicio
    WHERE cs.IdCita = @IdCita;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ObtenerResumenCitasVeterinario] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ObtenerResumenCitasVeterinario]
    @IdVeterinario INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Hoy DATE = CAST(GETDATE() AS DATE), @Pend INT = dbo.ufn_Estado('PENDIENTE'), @Aten INT = dbo.ufn_Estado('ATENDIDA');
    SELECT
        COUNT(CASE WHEN c.FechaCita = @Hoy THEN 1 END) AS CitasHoy,
        COUNT(CASE WHEN c.IdEstado = @Pend THEN 1 END) AS CitasPendientes,
        COUNT(CASE WHEN c.IdEstado = @Aten THEN 1 END) AS CItasAtendidas
    FROM dbo.Cita c
    INNER JOIN dbo.AgendaVeterinario a ON c.IdAgenda = a.IdAgenda
    WHERE a.IdVeterinario = @IdVeterinario;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_RegistrarAgendaVet] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*------------------------------------------------------------------------------
  6) PROCEDIMIENTOS ALMACENADOS (COMBINADOS MEJORADO + PARCHE v2)
------------------------------------------------------------------------------*/

-- AGENDA: Registrar, Actualizar, Eliminar, Buscar
CREATE   PROCEDURE [dbo].[sp_RegistrarAgendaVet]
    @IdVeterinario INT, @DiaSemana INT, @HoraInicio TIME, @HoraFin TIME, @CupoMaximo INT
AS
BEGIN
    -- sin SET NOCOUNT ON: AgendaDAO.RegistrarAgenda usa ExecuteNonQuery() > 0
    IF @DiaSemana NOT BETWEEN 0 AND 6 THROW 50040, N'DiaSemana debe estar entre 0 (domingo) y 6 (sábado).', 1;
    IF @HoraInicio >= @HoraFin THROW 50041, N'La hora de inicio debe ser menor que la de fin.', 1;
    IF @CupoMaximo <= 0 THROW 50042, N'El cupo máximo debe ser mayor que cero.', 1;
    IF EXISTS (SELECT 1 FROM dbo.AgendaVeterinario WHERE IdVeterinario = @IdVeterinario AND DiaSemana = @DiaSemana)
        THROW 50043, N'El veterinario ya tiene una agenda para ese día.', 1;
    INSERT INTO dbo.AgendaVeterinario (IdVeterinario, DiaSemana, HoraInicio, HoraFin, CupoMaximo, CupoDisponible)
    VALUES (@IdVeterinario, @DiaSemana, @HoraInicio, @HoraFin, @CupoMaximo, @CupoMaximo);
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_RegistrarAtencionMedica] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- HISTORIAL MEDICO Y ATENCION
CREATE   PROCEDURE [dbo].[sp_RegistrarAtencionMedica]
    @IdCita INT, @IdMascota INT, @Diagnostico NVARCHAR(MAX), @Tratamiento NVARCHAR(MAX), @Observaciones NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Pend INT = dbo.ufn_Estado('PENDIENTE'), @Aten INT = dbo.ufn_Estado('ATENDIDA');
    DECLARE @IdVet INT, @MascotaCita INT, @Estado INT;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @IdVet = av.IdVeterinario, @MascotaCita = c.IdMascota, @Estado = c.IdEstado
        FROM dbo.Cita c WITH (UPDLOCK) INNER JOIN dbo.AgendaVeterinario av ON c.IdAgenda = av.IdAgenda
        WHERE c.IdCita = @IdCita;

        IF @IdVet IS NULL THROW 50020, N'Veterinario asociado a la cita no encontrado.', 1;
        IF ISNULL(@Estado, 0) <> @Pend THROW 50021, N'Solo se puede registrar atención en citas pendientes.', 1;
        IF @IdMascota <> @MascotaCita THROW 50022, N'La mascota no coincide con la de la cita.', 1;

        INSERT INTO dbo.HistorialMedico (IdMascota, IdVeterinario, IdCita, FechaAtencion, Diagnostico, Tratamiento, Observaciones)
        VALUES (@MascotaCita, @IdVet, @IdCita, GETDATE(), @Diagnostico, @Tratamiento, @Observaciones);
        UPDATE dbo.Cita SET IdEstado = @Aten WHERE IdCita = @IdCita;
        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_RegistrarCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CITAS: Registrar, Actualizar, Contar, Reportes
CREATE   PROCEDURE [dbo].[sp_RegistrarCita]
    @IdAgenda INT, @IdDueno INT, @IdMascota INT, @FechaCita DATE, @HoraCita TIME, @Motivo NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Pend INT = dbo.ufn_Estado('PENDIENTE'), @Cancel INT = dbo.ufn_Estado('CANCELADA');
    DECLARE @Dia INT, @Ini TIME, @Fin TIME, @Max INT, @IdNueva INT;
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Dia = DiaSemana, @Ini = HoraInicio, @Fin = HoraFin, @Max = CupoMaximo
        FROM dbo.AgendaVeterinario WITH (UPDLOCK, HOLDLOCK) WHERE IdAgenda = @IdAgenda;

        IF @Max IS NULL THROW 50001, N'La agenda no existe.', 1;
        IF @FechaCita < CAST(GETDATE() AS DATE) THROW 50002, N'La fecha de la cita no puede ser pasada.', 1;
        IF @FechaCita = CAST(GETDATE() AS DATE) AND @HoraCita <= CAST(GETDATE() AS TIME)
            THROW 50002, N'La hora de la cita ya pasó.', 1;
        IF dbo.ufn_DiaSemana(@FechaCita) <> ISNULL(@Dia, -1) THROW 50003, N'La fecha no corresponde al día de la agenda.', 1;
        IF @HoraCita < @Ini OR @HoraCita >= @Fin THROW 50004, N'La hora está fuera del horario de la agenda.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Mascota WHERE IdMascota = @IdMascota AND IdDueno = @IdDueno)
            THROW 50005, N'La mascota no pertenece al dueño.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Cita WHERE IdAgenda = @IdAgenda AND FechaCita = @FechaCita AND HoraCita = @HoraCita AND IdEstado <> @Cancel)
            THROW 50006, N'Esa hora ya está ocupada.', 1;
        IF (SELECT COUNT(*) FROM dbo.Cita WHERE IdAgenda = @IdAgenda AND FechaCita = @FechaCita AND IdEstado <> @Cancel) >= @Max
            THROW 50007, N'No hay cupo disponible para esa fecha.', 1;

        INSERT INTO dbo.Cita (IdAgenda, IdDueno, IdMascota, FechaCita, HoraCita, Motivo, IdEstado, FechaCreacion)
        VALUES (@IdAgenda, @IdDueno, @IdMascota, @FechaCita, @HoraCita, @Motivo, @Pend, GETDATE());
        SET @IdNueva = SCOPE_IDENTITY();
        COMMIT TRAN;
        SELECT @IdNueva AS IdGenerado;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_RegistrarPago] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_RegistrarPago]
    @IdCita INT, @MetodoPago NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Aten INT = dbo.ufn_Estado('ATENDIDA'), @Estado INT, @Monto DECIMAL(10,2);
    BEGIN TRY
        BEGIN TRAN;
        SELECT @Estado = IdEstado FROM dbo.Cita WITH (UPDLOCK) WHERE IdCita = @IdCita;
        IF @@ROWCOUNT = 0 THROW 50060, N'La cita no existe.', 1;
        IF ISNULL(@Estado, 0) <> @Aten THROW 50061, N'Solo se pueden cobrar citas atendidas.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Pago WHERE IdCita = @IdCita) THROW 50062, N'La cita ya fue pagada.', 1;
        SELECT @Monto = SUM(Subtotal) FROM dbo.CitaServicio WHERE IdCita = @IdCita;
        IF ISNULL(@Monto, 0) <= 0 THROW 50063, N'La cita no tiene servicios por cobrar.', 1;

        INSERT INTO dbo.Pago (IdCita, MontoTotal, FechaPago, MetodoPago) VALUES (@IdCita, @Monto, GETDATE(), @MetodoPago);
        DECLARE @IdPago INT = SCOPE_IDENTITY();
        COMMIT TRAN;
        SELECT @IdPago AS IdPago, @Monto AS MontoTotal;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_RegistrarServicioCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_RegistrarServicioCita]
    @IdCita INT, @IdServicio INT, @Cantidad INT = 1
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Cancel INT = dbo.ufn_Estado('CANCELADA'), @Precio DECIMAL(10,2), @Estado INT;
    BEGIN TRY
        BEGIN TRAN;
        IF @Cantidad <= 0 THROW 50050, N'La cantidad debe ser mayor que cero.', 1;
        SELECT @Estado = IdEstado FROM dbo.Cita WITH (UPDLOCK) WHERE IdCita = @IdCita;
        IF @@ROWCOUNT = 0 THROW 50051, N'La cita no existe.', 1;
        IF @Estado = @Cancel THROW 50052, N'No se pueden agregar servicios a una cita cancelada.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Pago WHERE IdCita = @IdCita) THROW 50053, N'La cita ya fue pagada.', 1;
        SELECT @Precio = Precio FROM dbo.Servicio WHERE IdServicio = @IdServicio;
        IF @Precio IS NULL THROW 50054, N'El servicio no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.CitaServicio WHERE IdCita = @IdCita AND IdServicio = @IdServicio)
            UPDATE dbo.CitaServicio SET Cantidad = Cantidad + @Cantidad, Subtotal = (Cantidad + @Cantidad) * @Precio
            WHERE IdCita = @IdCita AND IdServicio = @IdServicio;
        ELSE
            INSERT INTO dbo.CitaServicio (IdCita, IdServicio, Cantidad, Subtotal) VALUES (@IdCita, @IdServicio, @Cantidad, @Cantidad * @Precio);
        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ReporteCitasRangoVeterinario] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ReporteCitasRangoVeterinario]
    @IdVeterinario INT, @FechaInicio DATE, @FechaFin DATE, @PageNumber INT, @PageSize INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaInicio > @FechaFin THROW 50070, N'La fecha de inicio no puede ser mayor que la fecha fin.', 1;
    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 10;

    SELECT COUNT(*) AS TotalRegistros
    FROM dbo.Cita c INNER JOIN dbo.AgendaVeterinario a ON c.IdAgenda = a.IdAgenda
    WHERE a.IdVeterinario = @IdVeterinario AND c.FechaCita BETWEEN @FechaInicio AND @FechaFin;

    SELECT c.IdCita, c.FechaCita, c.HoraCita, c.Motivo, c.IdEstado, m.Nombre AS Mascota, d.Nombre + ' ' + d.Apellido AS Dueno
    FROM dbo.Cita c
    INNER JOIN dbo.AgendaVeterinario a ON c.IdAgenda = a.IdAgenda
    INNER JOIN dbo.Mascota m ON c.IdMascota = m.IdMascota
    INNER JOIN dbo.Dueno d ON c.IdDueno = d.IdDueno
    WHERE a.IdVeterinario = @IdVeterinario AND c.FechaCita BETWEEN @FechaInicio AND @FechaFin
    ORDER BY c.FechaCita, c.HoraCita
    OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_ReporteCitasSemanaVeterinario] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_ReporteCitasSemanaVeterinario]
    @IdVeterinario INT, @FechaReferencia DATE, @PageNumber INT, @PageSize INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 10;

    DECLARE @Lunes DATE = DATEADD(DAY, -((DATEPART(WEEKDAY, @FechaReferencia) + @@DATEFIRST - 2) % 7), @FechaReferencia);
    DECLARE @Domingo DATE = DATEADD(DAY, 6, @Lunes);

    SELECT COUNT(*) AS TotalRegistros
    FROM dbo.Cita c INNER JOIN dbo.AgendaVeterinario a ON c.IdAgenda = a.IdAgenda
    WHERE a.IdVeterinario = @IdVeterinario AND c.FechaCita BETWEEN @Lunes AND @Domingo;

    SELECT c.IdCita, c.FechaCita, c.HoraCita, c.Motivo, c.IdEstado, m.Nombre AS Mascota, d.Nombre + ' ' + d.Apellido AS Dueno
    FROM dbo.Cita c
    INNER JOIN dbo.AgendaVeterinario a ON c.IdAgenda = a.IdAgenda
    INNER JOIN dbo.Mascota m ON c.IdMascota = m.IdMascota
    INNER JOIN dbo.Dueno d ON c.IdDueno = d.IdDueno
    WHERE a.IdVeterinario = @IdVeterinario AND c.FechaCita BETWEEN @Lunes AND @Domingo
    ORDER BY c.FechaCita, c.HoraCita
    OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;

GO
/****** Object:  StoredProcedure [dbo].[sp_usuario_buscar_por_email] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_usuario_buscar_por_email]
    @Email VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, Email, PasswordHash, IdRol FROM Usuario WHERE Email = @Email;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_VerDetalleCita] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_VerDetalleCita]
    @IdCita INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        c.IdCita, 
        c.FechaCita, 
        c.HoraCita, 
        c.Motivo, 
        c.FechaCreacion, 
        ec.Estado, 
        m.Nombre AS NombreMascota, 
        m.Especie, 
        m.Raza, 
        d.Nombre AS NombreDueno, 
        d.Apellido AS ApellidoDueno, 
        d.Telefono AS TelefonoDueno
    FROM Cita c 
    INNER JOIN Mascota m ON c.IdMascota = m.IdMascota 
    INNER JOIN Dueno d ON c.IdDueno = d.IdDueno 
    INNER JOIN EstadoCita ec ON c.IdEstado = ec.IdEstado 
    WHERE c.IdCita = @IdCita; 
END;
GO
