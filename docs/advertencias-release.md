# Advertencias de compilación Release

La compilación completa de la fase registró 64 advertencias, todas de nulabilidad. No hubo advertencias de obsolescencia, seguridad del compilador, estilo o compatibilidad. La auditoría de seguridad se realiza aparte y sus hallazgos no se deducen de estos códigos.

| Código | Ocurrencias | Riesgo y prioridad |
| --- | ---: | --- |
| CS8602 | 3 | Desreferencia de un valor posiblemente nulo. Prioridad alta en vistas y flujos que reciben datos opcionales. |
| CS8604 | 3 | Argumento posiblemente nulo. Prioridad alta si el destino es sesión o una colección que consume la vista. |
| CS8603 | 5 | Retorno posiblemente nulo. Definir el contrato y comprobar el caso ausente en el consumidor. |
| CS8766 | 1 | Diferencia de nulabilidad entre repositorio y DAO. Alinear el contrato y sus llamadas. |
| CS8600 | 12 | Conversión de posible nulo a tipo no anulable. Revisar primero lecturas de sesión y SQL. |
| CS8601 | 21 | Asignación posiblemente nula. Distinguir campos obligatorios de campos SQL opcionales. |
| CS8618 | 19 | Propiedades no inicializadas. Corregir por modelo según los requisitos de datos y formularios. |

Antes de publicar conviene cubrir las desreferencias y argumentos nulos con pruebas de registros ausentes. Las propiedades descriptivas y otros casos de inicialización pueden corregirse por módulo. Evita suprimir advertencias o añadir valores vacíos donde un nulo indica que un recurso no existe.

| Archivo | Línea | Advertencia |
| --- | ---: | --- |
| Controllers/AgendaController.cs | 23 | CS8600 |
| Controllers/AgendaController.cs | 36 | CS8600 |
| Controllers/AgendaController.cs | 51 | CS8600 |
| Controllers/CitaController.cs | 114 | CS8602 |
| Controllers/CitaController.cs | 116 | CS8602 |
| Controllers/CitaController.cs | 247 | CS8600 |
| Controllers/HistorialController.cs | 73 | CS8600 |
| Controllers/LoginController.cs | 55 | CS8604 |
| Controllers/VeterinarioController.cs | 21 | CS8600 |
| DAO/AgendaDAO.cs | 184 | CS8604 |
| DAO/AgendaDAO.cs | 42 | CS8600 |
| DAO/AgendaDAO.cs | 70 | CS8603 |
| DAO/ChatDAO.cs | 269 | CS8600 |
| DAO/CitaDAO.cs | 121 | CS8600 |
| DAO/CitaDAO.cs | 133 | CS8601 |
| DAO/CitaDAO.cs | 134 | CS8601 |
| DAO/CitaDAO.cs | 135 | CS8601 |
| DAO/CitaDAO.cs | 136 | CS8601 |
| DAO/CitaDAO.cs | 196 | CS8600 |
| DAO/CitaDAO.cs | 214 | CS8601 |
| DAO/CitaDAO.cs | 215 | CS8601 |
| DAO/CitaDAO.cs | 216 | CS8601 |
| DAO/CitaDAO.cs | 223 | CS8603 |
| DAO/CitaDAO.cs | 376 | CS8601 |
| DAO/CitaDAO.cs | 378 | CS8601 |
| DAO/CitaDAO.cs | 379 | CS8601 |
| DAO/CitaDAO.cs | 380 | CS8601 |
| DAO/CitaDAO.cs | 381 | CS8601 |
| DAO/CitaDAO.cs | 382 | CS8601 |
| DAO/CitaDAO.cs | 383 | CS8601 |
| DAO/CitaDAO.cs | 384 | CS8601 |
| DAO/CitaDAO.cs | 67 | CS8766 |
| DAO/EstadoCitaDAO.cs | 30 | CS8601 |
| DAO/HistorialDAO.cs | 31 | CS8601 |
| DAO/HistorialDAO.cs | 79 | CS8601 |
| DAO/HistorialDAO.cs | 80 | CS8601 |
| DAO/HistorialDAO.cs | 82 | CS8601 |
| DAO/HistorialDAO.cs | 83 | CS8601 |
| DAO/UsuarioDAO.cs | 30 | CS8600 |
| DAO/UsuarioDAO.cs | 54 | CS8603 |
| Models/ChatMensaje.cs | 5 | CS8618 |
| Models/ChatMensaje.cs | 6 | CS8618 |
| Models/DetalleCita.cs | 11 | CS8618 |
| Models/DetalleCita.cs | 12 | CS8618 |
| Models/DetalleCita.cs | 13 | CS8618 |
| Models/DetalleCita.cs | 14 | CS8618 |
| Models/DetalleCita.cs | 15 | CS8618 |
| Models/DetalleCita.cs | 16 | CS8618 |
| Models/DetalleCita.cs | 17 | CS8618 |
| Models/DetalleCita.cs | 9 | CS8618 |
| Models/EstadoCita.cs | 6 | CS8618 |
| Models/HistorialMedico.cs | 14 | CS8618 |
| Models/HistorialMedico.cs | 18 | CS8618 |
| Models/Servicio.cs | 6 | CS8618 |
| Models/Servicio.cs | 7 | CS8618 |
| Services/UsuarioService.cs | 23 | CS8603 |
| Services/UsuarioService.cs | 31 | CS8603 |
| Views/Historial/VerMiHistorial.cshtml | 35 | CS8604 |
| Views/Historial/VerMiHistorial.cshtml | 50 | CS8602 |
| Views/Shared/_Layout.cshtml | 24 | CS8600 |
| ViewsModel/DetalleCitaViewModel.cs | 10 | CS8618 |
| ViewsModel/DetalleCitaViewModel.cs | 11 | CS8618 |
| ViewsModel/DetalleCitaViewModel.cs | 12 | CS8618 |
| ViewsModel/DetalleCitaViewModel.cs | 13 | CS8618 |
