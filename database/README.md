# Base de demostración

Los scripts recuperados se ejecutan únicamente contra el SQL Server aislado de Compose, en este orden:

| Archivo | Responsabilidad |
| --- | --- |
| `01_schema.sql` | Crea `Veterinario_Demo` y sus 12 tablas, 12 claves primarias, 15 foráneas, 9 índices explícitos, 5 restricciones únicas, 7 comprobaciones y 6 valores por defecto. |
| `02_stored_procedures.sql` | Crea 42 procedimientos y 2 funciones, incluidas `ufn_DiaSemana` y `ufn_Estado`. |
| `03_seed_data.sql` | Carga datos ficticios mediante una transacción y revierte ante errores. Los identificadores explícitos solo se usan durante la carga. |
| `04_demo_permissions.sql` | Verifica objetos, cantidades y relaciones del seed, crea el usuario de aplicación y asigna permisos específicos. |

El seed declara 360 filas iniciales. Incluye 25 usuarios con BCrypt, 5 veterinarios, 20 dueños, 30 mascotas, 25 agendas, 10 servicios, 100 citas, 40 historiales, 60 líneas de servicio, 40 pagos, 2 roles y 3 estados. Los estados son **Por Atender**, **Atendida** y **Cancelada**. Los correos usan `example.com`, y los campos de teléfono y dirección de los dueños se dejan vacíos. Las dos cuentas de demostración se verifican con BCrypt en las pruebas automatizadas.

`docker/sql-init.sh` espera a SQL Server y ejecuta cada etapa con `sqlcmd -b`. El script de esquema entra en `master` para crear la única base autorizada. La fase de permisos entra en `master` para crear el login. Las operaciones sobre datos de negocio se realizan en `Veterinario_Demo`.

## Permisos de la aplicación

El usuario `veterinaria_app` usa el valor de `DEMO_APP_PASSWORD`, entregado al último archivo mediante la variable SQLCMD `$(AppPassword)`. Recibe `EXECUTE` sobre los 36 procedimientos referenciados por los DAO. Las lecturas directas tienen permisos por columna para autorización de citas, consultas del chat, tarifario y perfil del dueño. La migración de contraseñas heredadas requiere leer `Usuario.IdUsuario` y actualizar `Usuario.PasswordHash`. El usuario queda fuera de los roles `sysadmin` y `db_owner`. El inicializador usa una cuenta distinta y registra la marca de finalización después de verificar el acceso.

## Diagnóstico y recuperación

1. Consulta `docker compose -p veterinaria-demo ps -a` y `docker compose -p veterinaria-demo logs --tail 100 sql sql-init`.
2. Si SQL Server todavía no está saludable, comprueba la memoria disponible y que la contraseña de administración corresponde al volumen utilizado. Actualizar `.env` no rota una contraseña de SQL ya persistida.
3. Si un archivo falla, el inicializador informa su nombre y código de salida sin imprimir el SQL expandido. Conserva el volumen. Como primer paso revisa el archivo reportado y los registros de SQL Server.
4. Si existe la base sin la marca `VeterinariaComposeSeed`, conserva su estado para diagnóstico. Una prueba posterior en un proyecto Compose temporal, con puerto y volumen propios, requiere autorización independiente. La herramienta evita marcar, borrar o volver a sembrar una base parcial automáticamente.

La sintaxis se comprobó con un parser T-SQL de SQL Server 2022. La verificación de permisos efectivos, dependencias en runtime y autenticación corresponde a la primera prueba real del stack. El perfil de Visual Studio utiliza su configuración local y no ejecuta estos scripts.
