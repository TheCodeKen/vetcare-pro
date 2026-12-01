USE [Veterinario_Demo];
GO
IF DB_NAME() <> N'Veterinario_Demo' THROW 51000, 'Base incorrecta', 1;
GO

SET XACT_ABORT ON;
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
BEGIN TRY
BEGIN TRAN;
IF EXISTS (SELECT 1 FROM dbo.Usuario) OR EXISTS (SELECT 1 FROM dbo.Rol) OR EXISTS (SELECT 1 FROM dbo.EstadoCita) THROW 51001, N'Ejecutar solo en una base demo vacía.', 1;
SET IDENTITY_INSERT dbo.Rol ON; INSERT dbo.Rol(IdRol,Nombre) VALUES (1,N'Dueño'),(2,'Veterinario'); SET IDENTITY_INSERT dbo.Rol OFF;
SET IDENTITY_INSERT dbo.EstadoCita ON; INSERT dbo.EstadoCita(IdEstado,Estado) VALUES (1,'Por Atender'),(2,'Atendida'),(3,'Cancelada'); SET IDENTITY_INSERT dbo.EstadoCita OFF;
SET IDENTITY_INSERT dbo.Usuario ON;
INSERT dbo.Usuario (IdUsuario,Email,PasswordHash,IdRol) VALUES
(1,N'veterinario01@example.com',N'$2a$11$QvP86epy5Khe.bqwZYQEq.Vm98oPdCJPzOMAJuf3WZQ4hz/e.NJlK',2),
(2,N'veterinario02@example.com',N'$2a$11$jc0SMf3SglR3XnvIl34N4.73O/zpO2kwxGrJh60HRxRuelYVIg1uO',2),
(3,N'veterinario03@example.com',N'$2a$11$OG3lCW5h5lgwPIsjPMdXtOFxBsif9R8W55ulPeEwKBpHLWArSoEdi',2),
(4,N'veterinario04@example.com',N'$2a$11$FLX.fJVVx0snoiKaKy.juucspNrLJwX.pK50JaeUGjQPeeiYfEKIi',2),
(5,N'veterinario05@example.com',N'$2a$11$4svFbqB7DmnmQZLQUDsTv.JMUccu79kYMW4Hrz3zkL0sxp4waim7C',2),
(6,N'dueno01@example.com',N'$2a$11$yoaFzdMZMUTxg6PwmR7/6.SH10YhzvuWTLV5nbYuayAwPj3CR1Hze',1),
(7,N'dueno02@example.com',N'$2a$11$KLgEKsAibfQRpabWPix2BemPq1.8wAURSruvs3vekDZ0ttD0OiTiG',1),
(8,N'dueno03@example.com',N'$2a$11$E.oI0vdNGEk5t/qPQu1Yx.UcGtJUTtcrXE97XKze7wF4BmNx1q1HG',1),
(9,N'dueno04@example.com',N'$2a$11$FYBbTpb./YFcJZZkEHpmue8VNGVI69m2bOcwZY/ELQS3UD4B891sq',1),
(10,N'dueno05@example.com',N'$2a$11$vT2Pq.uouJlgQtqVJeLsve2WOEWQZFbvyaaEaOiEqC0IARCZ/34tG',1),
(11,N'dueno06@example.com',N'$2a$11$.3wUeATu5H3TvzQWid3AXOnM6VI4dIRUSC.UCh8zL2.TE1x.Efnqq',1),
(12,N'dueno07@example.com',N'$2a$11$A.DBjYCj6Dav9IBGPf0p0.7GidPfPK0GRQ5DZldQAJrh81YDr56zm',1),
(13,N'dueno08@example.com',N'$2a$11$fSgsFBwATq2ylJ7QqS4xFe764SIESAPjhxurtLFAAAGEBQY1WR8PG',1),
(14,N'dueno09@example.com',N'$2a$11$FS5ydrRTJIJinIufK9i22uGFgY79WYJ/v2RHS/Gm4tJg.aKn.I/D2',1),
(15,N'dueno10@example.com',N'$2a$11$Nl76HYNiDtEulfez2TpYHe5LrYNajBGWcV1xcK0M2o4SZYlwA5vZG',1),
(16,N'dueno11@example.com',N'$2a$11$tXQMxWFssEyQFAC7sf13cebWrfVNrfahsPgUVnk/RW7KIHBP68lfy',1),
(17,N'dueno12@example.com',N'$2a$11$nSjfkuuiv6pTE6dQCwtRRO9ctc3ffxtf0soyOL8yilGsFJObmsOEO',1),
(18,N'dueno13@example.com',N'$2a$11$/YitW7.91m3hSfLk3HqkvuDrKL7f7AScFrzPwfH6T4N9Ychpcl1pK',1),
(19,N'dueno14@example.com',N'$2a$11$pqJAxb7gaJPM95dsm89QOOsVIDbwMgVunNUsLV9hG2vVg30fDdWOG',1),
(20,N'dueno15@example.com',N'$2a$11$hgyWBMFMeeyCnRsOmVvjTeIiHgtY3BA5SoEvoO5aUoz5eSnMW90KS',1),
(21,N'dueno16@example.com',N'$2a$11$JfWavXwTBV97onKuT1DNfOjx.BucxsJuSGVZiMoupRoMdR3LUXCCG',1),
(22,N'dueno17@example.com',N'$2a$11$IHLw8KOoKodo75MIZliRJOr4vR2PB7D2SW7KW1B4kRxFDfoTPcZR6',1),
(23,N'dueno18@example.com',N'$2a$11$iNLxX1W9cADKxK.en7Tz3.znhRgrNAN.h1mwTBY9NOpLpVzMVH.Uy',1),
(24,N'dueno19@example.com',N'$2a$11$FWsACqSmDzbi9FQg2I298uaVnqOgpxwim2.x0MzBWGwinKvLXlC5S',1),
(25,N'dueno20@example.com',N'$2a$11$X1.xWHx3zYGkQcGVF505T.fdqiFtBk3VRRDtOyIaaMlLsqkqmp7Oi',1);
SET IDENTITY_INSERT dbo.Usuario OFF;
SET IDENTITY_INSERT dbo.Veterinario ON;
INSERT dbo.Veterinario (IdVeterinario,IdUsuario,Nombre,Apellido) VALUES
(1,1,N'Elena',N'Demo 01'),
(2,2,N'Mateo',N'Demo 02'),
(3,3,N'Clara',N'Demo 03'),
(4,4,N'Lucas',N'Demo 04'),
(5,5,N'Sofia',N'Demo 05');
SET IDENTITY_INSERT dbo.Veterinario OFF;
SET IDENTITY_INSERT dbo.Dueno ON;
INSERT dbo.Dueno (IdDueno,IdUsuario,Nombre,Apellido,Telefono,Direccion) VALUES
(1,6,N'Cliente 01',N'Demostracion',NULL,NULL),
(2,7,N'Cliente 02',N'Demostracion',NULL,NULL),
(3,8,N'Cliente 03',N'Demostracion',NULL,NULL),
(4,9,N'Cliente 04',N'Demostracion',NULL,NULL),
(5,10,N'Cliente 05',N'Demostracion',NULL,NULL),
(6,11,N'Cliente 06',N'Demostracion',NULL,NULL),
(7,12,N'Cliente 07',N'Demostracion',NULL,NULL),
(8,13,N'Cliente 08',N'Demostracion',NULL,NULL),
(9,14,N'Cliente 09',N'Demostracion',NULL,NULL),
(10,15,N'Cliente 10',N'Demostracion',NULL,NULL),
(11,16,N'Cliente 11',N'Demostracion',NULL,NULL),
(12,17,N'Cliente 12',N'Demostracion',NULL,NULL),
(13,18,N'Cliente 13',N'Demostracion',NULL,NULL),
(14,19,N'Cliente 14',N'Demostracion',NULL,NULL),
(15,20,N'Cliente 15',N'Demostracion',NULL,NULL),
(16,21,N'Cliente 16',N'Demostracion',NULL,NULL),
(17,22,N'Cliente 17',N'Demostracion',NULL,NULL),
(18,23,N'Cliente 18',N'Demostracion',NULL,NULL),
(19,24,N'Cliente 19',N'Demostracion',NULL,NULL),
(20,25,N'Cliente 20',N'Demostracion',NULL,NULL);
SET IDENTITY_INSERT dbo.Dueno OFF;
SET IDENTITY_INSERT dbo.Mascota ON;
INSERT dbo.Mascota (IdMascota,IdDueno,Nombre,Especie,Raza,FechaNacimiento,Peso) VALUES
(1,1,N'Luna 01',N'Perro',N'Mestizo',DATEADD(YEAR,-2,CAST(GETDATE() AS date)),9),
(2,2,N'Max 02',N'Gato',N'Mestizo',DATEADD(YEAR,-3,CAST(GETDATE() AS date)),5),
(3,3,N'Nube 03',N'Perro',N'Mestizo',DATEADD(YEAR,-4,CAST(GETDATE() AS date)),11),
(4,4,N'Coco 04',N'Gato',N'Mestizo',DATEADD(YEAR,-5,CAST(GETDATE() AS date)),3),
(5,5,N'Milo 05',N'Perro',N'Mestizo',DATEADD(YEAR,-6,CAST(GETDATE() AS date)),13),
(6,6,N'Kira 06',N'Gato',N'Mestizo',DATEADD(YEAR,-7,CAST(GETDATE() AS date)),5),
(7,7,N'Luna 07',N'Perro',N'Mestizo',DATEADD(YEAR,-8,CAST(GETDATE() AS date)),15),
(8,8,N'Max 08',N'Gato',N'Mestizo',DATEADD(YEAR,-1,CAST(GETDATE() AS date)),3),
(9,9,N'Nube 09',N'Perro',N'Mestizo',DATEADD(YEAR,-2,CAST(GETDATE() AS date)),17),
(10,10,N'Coco 10',N'Gato',N'Mestizo',DATEADD(YEAR,-3,CAST(GETDATE() AS date)),5),
(11,11,N'Milo 11',N'Perro',N'Mestizo',DATEADD(YEAR,-4,CAST(GETDATE() AS date)),19),
(12,12,N'Kira 12',N'Gato',N'Mestizo',DATEADD(YEAR,-5,CAST(GETDATE() AS date)),3),
(13,13,N'Luna 13',N'Perro',N'Mestizo',DATEADD(YEAR,-6,CAST(GETDATE() AS date)),9),
(14,14,N'Max 14',N'Gato',N'Mestizo',DATEADD(YEAR,-7,CAST(GETDATE() AS date)),5),
(15,15,N'Nube 15',N'Perro',N'Mestizo',DATEADD(YEAR,-8,CAST(GETDATE() AS date)),11),
(16,16,N'Coco 16',N'Gato',N'Mestizo',DATEADD(YEAR,-1,CAST(GETDATE() AS date)),3),
(17,17,N'Milo 17',N'Perro',N'Mestizo',DATEADD(YEAR,-2,CAST(GETDATE() AS date)),13),
(18,18,N'Kira 18',N'Gato',N'Mestizo',DATEADD(YEAR,-3,CAST(GETDATE() AS date)),5),
(19,19,N'Luna 19',N'Perro',N'Mestizo',DATEADD(YEAR,-4,CAST(GETDATE() AS date)),15),
(20,20,N'Max 20',N'Gato',N'Mestizo',DATEADD(YEAR,-5,CAST(GETDATE() AS date)),3),
(21,1,N'Nube 21',N'Perro',N'Mestizo',DATEADD(YEAR,-6,CAST(GETDATE() AS date)),17),
(22,2,N'Coco 22',N'Gato',N'Mestizo',DATEADD(YEAR,-7,CAST(GETDATE() AS date)),5),
(23,3,N'Milo 23',N'Perro',N'Mestizo',DATEADD(YEAR,-8,CAST(GETDATE() AS date)),19),
(24,4,N'Kira 24',N'Gato',N'Mestizo',DATEADD(YEAR,-1,CAST(GETDATE() AS date)),3),
(25,5,N'Luna 25',N'Perro',N'Mestizo',DATEADD(YEAR,-2,CAST(GETDATE() AS date)),9),
(26,6,N'Max 26',N'Gato',N'Mestizo',DATEADD(YEAR,-3,CAST(GETDATE() AS date)),5),
(27,7,N'Nube 27',N'Perro',N'Mestizo',DATEADD(YEAR,-4,CAST(GETDATE() AS date)),11),
(28,8,N'Coco 28',N'Gato',N'Mestizo',DATEADD(YEAR,-5,CAST(GETDATE() AS date)),3),
(29,9,N'Milo 29',N'Perro',N'Mestizo',DATEADD(YEAR,-6,CAST(GETDATE() AS date)),13),
(30,10,N'Kira 30',N'Gato',N'Mestizo',DATEADD(YEAR,-7,CAST(GETDATE() AS date)),5);
SET IDENTITY_INSERT dbo.Mascota OFF;
SET IDENTITY_INSERT dbo.AgendaVeterinario ON;
INSERT dbo.AgendaVeterinario (IdAgenda,IdVeterinario,DiaSemana,HoraInicio,HoraFin,CupoMaximo,CupoDisponible) VALUES
(1,1,1,N'09:00',N'17:00',8,8),
(2,1,2,N'09:00',N'17:00',8,8),
(3,1,3,N'09:00',N'17:00',8,8),
(4,1,4,N'09:00',N'17:00',8,8),
(5,1,5,N'09:00',N'17:00',8,8),
(6,2,1,N'09:00',N'17:00',8,8),
(7,2,2,N'09:00',N'17:00',8,8),
(8,2,3,N'09:00',N'17:00',8,8),
(9,2,4,N'09:00',N'17:00',8,8),
(10,2,5,N'09:00',N'17:00',8,8),
(11,3,1,N'09:00',N'17:00',8,8),
(12,3,2,N'09:00',N'17:00',8,8),
(13,3,3,N'09:00',N'17:00',8,8),
(14,3,4,N'09:00',N'17:00',8,8),
(15,3,5,N'09:00',N'17:00',8,8),
(16,4,1,N'09:00',N'17:00',8,8),
(17,4,2,N'09:00',N'17:00',8,8),
(18,4,3,N'09:00',N'17:00',8,8),
(19,4,4,N'09:00',N'17:00',8,8),
(20,4,5,N'09:00',N'17:00',8,8),
(21,5,1,N'09:00',N'17:00',8,8),
(22,5,2,N'09:00',N'17:00',8,8),
(23,5,3,N'09:00',N'17:00',8,8),
(24,5,4,N'09:00',N'17:00',8,8),
(25,5,5,N'09:00',N'17:00',8,8);
SET IDENTITY_INSERT dbo.AgendaVeterinario OFF;
SET IDENTITY_INSERT dbo.Servicio ON;
INSERT dbo.Servicio (IdServicio,Nombre,Descripcion,Precio) VALUES
(1,N'Consulta',N'Servicio de demostracion',30),
(2,N'Vacunacion',N'Servicio de demostracion',40),
(3,N'Control',N'Servicio de demostracion',50),
(4,N'Higiene',N'Servicio de demostracion',60),
(5,N'Evaluacion',N'Servicio de demostracion',70),
(6,N'Curacion',N'Servicio de demostracion',80),
(7,N'Revision dental',N'Servicio de demostracion',90),
(8,N'Control de peso',N'Servicio de demostracion',100),
(9,N'Laboratorio',N'Servicio de demostracion',110),
(10,N'Seguimiento',N'Servicio de demostracion',120);
SET IDENTITY_INSERT dbo.Servicio OFF;
DECLARE @Hoy date=CAST(GETDATE() AS date);
SET IDENTITY_INSERT dbo.Cita ON;
INSERT dbo.Cita (IdCita,IdMascota,IdAgenda,IdDueno,IdEstado,FechaCita,HoraCita,Motivo,FechaCreacion) VALUES
(1,1,1,1,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(2,2,2,2,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(3,3,3,3,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(4,4,4,4,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(5,5,5,5,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(6,6,6,6,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(7,7,7,7,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(8,8,8,8,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(9,9,9,9,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(10,10,10,10,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(11,11,11,11,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(12,12,12,12,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(13,13,13,13,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(14,14,14,14,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(15,15,15,15,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(16,16,16,16,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(17,17,17,17,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(18,18,18,18,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(19,19,19,19,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(20,20,20,20,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(21,21,21,1,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(22,22,22,2,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(23,23,23,3,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(24,24,24,4,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(25,25,25,5,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-21),@Hoy))),
(26,26,1,6,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(27,27,2,7,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(28,28,3,8,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(29,29,4,9,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(30,30,5,10,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(31,1,6,1,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(32,2,7,2,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(33,3,8,3,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(34,4,9,4,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(35,5,10,5,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(36,6,11,6,2,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(37,7,12,7,2,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(38,8,13,8,2,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(39,9,14,9,2,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(40,10,15,10,2,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(41,11,16,11,3,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(42,12,17,12,3,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(43,13,18,13,3,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(44,14,19,14,3,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(45,15,20,15,3,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(46,16,21,16,3,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(47,17,22,17,3,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(48,18,23,18,3,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(49,19,24,19,3,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(50,20,25,20,3,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(-14),@Hoy))),
(51,21,1,1,3,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(52,22,2,2,3,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(53,23,3,3,3,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(54,24,4,4,3,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(55,25,5,5,3,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(56,26,6,6,3,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(57,27,7,7,3,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(58,28,8,8,3,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(59,29,9,9,3,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(60,30,10,10,3,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(61,1,11,1,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(62,2,12,2,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(63,3,13,3,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(64,4,14,4,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(65,5,15,5,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(66,6,16,6,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(67,7,17,7,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(68,8,18,8,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(69,9,19,9,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(70,10,20,10,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(71,11,21,11,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(72,12,22,12,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(73,13,23,13,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(74,14,24,14,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(75,15,25,15,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(7),@Hoy))),
(76,16,1,16,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(77,17,2,17,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(78,18,3,18,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(79,19,4,19,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(80,20,5,20,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(81,21,6,1,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(82,22,7,2,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(83,23,8,3,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(84,24,9,4,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(85,25,10,5,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(86,26,11,6,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(87,27,12,7,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(88,28,13,8,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(89,29,14,9,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(90,30,15,10,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(91,1,16,1,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(92,2,17,2,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(93,3,18,3,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(94,4,19,4,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(95,5,20,5,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(96,6,21,6,1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(1-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(97,7,22,7,1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(2-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(98,8,23,8,1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(3-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(99,9,24,9,1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(4-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy))),
(100,10,25,10,1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy),N'10:00',N'Consulta de demostracion',DATEADD(DAY,-1,DATEADD(DAY,(5-dbo.ufn_DiaSemana(@Hoy)+7)%7+(14),@Hoy)));
SET IDENTITY_INSERT dbo.Cita OFF;
INSERT dbo.HistorialMedico(IdMascota,IdVeterinario,IdCita,FechaAtencion,Diagnostico,Tratamiento,Observaciones) SELECT c.IdMascota,a.IdVeterinario,c.IdCita,CAST(c.FechaCita AS datetime),N'Evaluación ficticia',N'Seguimiento de demostración',N'Sin datos reales' FROM dbo.Cita c JOIN dbo.AgendaVeterinario a ON a.IdAgenda=c.IdAgenda WHERE c.IdEstado=2;
INSERT dbo.CitaServicio(IdCita,IdServicio,Cantidad,Subtotal) SELECT c.IdCita,s.IdServicio,1,s.Precio FROM dbo.Cita c JOIN dbo.Servicio s ON s.IdServicio=1 OR (s.IdServicio=2 AND c.IdCita<=20) WHERE c.IdEstado=2;
INSERT dbo.Pago(IdCita,MontoTotal,FechaPago,MetodoPago) SELECT c.IdCita,SUM(cs.Subtotal),CAST(c.FechaCita AS datetime),N'Efectivo' FROM dbo.Cita c JOIN dbo.CitaServicio cs ON cs.IdCita=c.IdCita WHERE c.IdEstado=2 GROUP BY c.IdCita,c.FechaCita;
COMMIT;
END TRY
BEGIN CATCH
IF @@TRANCOUNT > 0 ROLLBACK;
THROW;
END CATCH;
GO
