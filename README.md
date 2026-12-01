# 🐾 VetCare Pro — Gestión de citas y operaciones veterinarias

Aplicación web para una clínica veterinaria: los dueños registran a sus mascotas y reservan citas, y los
veterinarios administran su agenda, atienden las citas y registran el historial médico. Incluye un
**asistente virtual (chatbot)** con IA que responde consultas del dueño sobre sus mascotas, citas, precios y
disponibilidad.

Para probar la aplicación, sigue el [inicio rápido con Docker Compose](#inicio-rápido-con-docker-compose). La demo inicializa `Veterinario_Demo` con datos ficticios y funciona sin Visual Studio, SQL Server local ni Ollama.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4) ![C%23](https://img.shields.io/badge/C%23-ASP.NET_Core_MVC-512BD4) ![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927) ![Docker](https://img.shields.io/badge/Docker-Compose-2496ED) ![Ollama](https://img.shields.io/badge/Ollama-Qwen3_4B-222222)

Proyecto académico orientado al portafolio profesional. VetCare Pro es el nombre del software; la clínica San Valentín es el escenario de demostración.

## Vista previa

Las capturas corresponden al entorno local con datos ficticios.

### Inicio de sesión

![Inicio de sesión](docs/screenshots/login.webp)

### Módulo dueño

| Panel principal | Gestión de mascotas |
| --- | --- |
| ![Panel dueño](docs/screenshots/dashboard-dueno.webp) | ![Mascotas](docs/screenshots/mascotas.webp) |
| **Reserva de citas** | **Mis citas** |
| ![Reservar cita](docs/screenshots/reservar-cita.webp) | ![Mis citas](docs/screenshots/mis-citas.webp) |

**Asistente virtual**

![Asistente virtual](docs/screenshots/asistente-ia.webp)

### Módulo veterinario

**Panel médico**

![Panel veterinario](docs/screenshots/dashboard-veterinario.webp)

| Agenda semanal | Gestión de citas |
| --- | --- |
| ![Agenda](docs/screenshots/agenda-veterinario.webp) | ![Citas](docs/screenshots/citas-veterinario.webp) |
| **Historial clínico** | **Centro de reportes** |
| ![Historial clínico](docs/screenshots/historial-clinico.webp) | ![Reportes](docs/screenshots/reportes.webp) |

## Tecnologías

- **Backend:** C# · .NET 8 · ASP.NET Core MVC
- **Base de datos:** SQL Server (ADO.NET con `Microsoft.Data.SqlClient` y stored procedures)
- **Frontend:** Razor Views · Bootstrap · JavaScript
- **Seguridad:** autenticación por cookies con roles, contraseñas con BCrypt, token antiforgery, consultas parametrizadas
- **IA:** Ollama local con Qwen3 4B para clasificar las consultas del chatbot

## Funcionalidades

**Dueño de mascota**
- Crear cuenta e iniciar sesión
- Registrar, editar y eliminar mascotas
- Buscar disponibilidad, reservar, consultar y modificar citas
- Ver el historial médico de cada cita
- Consultar el tarifario de servicios
- Chatbot: mascotas, citas, historial, precios, pagos, disponibilidad y flujo de emergencias

**Veterinario**
- Administrar su agenda (crear, editar y eliminar horarios)
- Ver sus citas, filtrarlas y cambiar su estado
- Registrar la atención médica (historial)
- Reportes de citas semanales y por rango de fechas
- Dar de alta a otros veterinarios

## Arquitectura

Capas separadas, con acceso a datos mediante el patrón **Repository + DAO**:

```
Controllers/   → reciben las peticiones y devuelven vistas / JSON
Services/      → lógica de negocio
Repository/    → interfaces (contratos) de acceso a datos
DAO/           → implementación con SQL Server (stored procedures)
Models/        → entidades
ViewsModel/    → modelos específicos para las vistas
Views/         → interfaz (Razor)
```

## Inicio rápido con Docker Compose

La topología de demostración usa un proyecto Compose llamado `veterinaria-demo`.

```mermaid
flowchart LR
    B["Navegador · 127.0.0.1:8085"] --> W["ASP.NET Core · 8080"]
    W --> S["SQL Server 2022 · 1433 interno"]
    I["Inicializador SQL"] --> S
    W -. modo opcional .-> O["Ollama · 11434 interno"]
    M["Inicializador del modelo"] -. solo Ollama .-> O
    S --> V["Volumen de datos"]
    W --> K["Volumen de claves web"]
    O --> Q["Volumen del modelo"]
```

### Requisitos y estado

- Docker Engine con contenedores Linux y Docker Compose v2. En Windows, Docker Desktop con WSL2.
- Host **x86-64** para SQL Server 2022. La imagen `Developer` es para desarrollo y demostración. Revisa sus términos antes de aceptar la licencia mediante Compose. Reserva al menos 2 GB para SQL Server; el stack aplica un límite de 3 GiB al contenedor. [Requisitos oficiales de SQL Server](https://learn.microsoft.com/sql/linux/quickstart-install-connect-docker)
- [Los scripts incluidos](database/README.md) crean `Veterinario_Demo`, sus datos ficticios y sus permisos. Compose espera a que la inicialización termine antes de iniciar la aplicación.
- Se comprobó la inicialización del esquema y el acceso por navegador en la modalidad básica de Docker. Los hashes de ambas cuentas también se verificaron en la suite .NET.

| Entorno | Selección | Servidor y base |
| --- | --- | --- |
| Visual Studio, perfil `https` | `Development`, configuración local y User Secrets existentes | Instancia Windows propia, base `Veterinario` |
| Docker Compose | `DemoDocker`, `ConnectionStrings__cn` y autenticación SQL | Servicio interno `sql,1433`, base `Veterinario_Demo` |

El contenedor valida su entorno y destino antes de arrancar. Los secretos de Visual Studio quedan fuera de su imagen. El stack básico funciona sin GPU, Fintech ni una clave API externa.

### Configuración común

Desde la raíz del proyecto, crea `.env` a partir de `.env.example` si todavía no existe. En Bash, usa `cp .env.example .env`. En PowerShell:

```powershell
if (-not (Test-Path .env)) { Copy-Item .env.example .env }
```

Completa `MSSQL_SA_PASSWORD` y `DEMO_APP_PASSWORD` con contraseñas nuevas y diferentes de al menos 16 caracteres. Usa mayúsculas, minúsculas, números y alguno de `_ ! @ % + = . -`. `sa` se reserva para inicialización y salud de SQL Server. La aplicación usa `veterinaria_app`, creado por el script aprobado. `ConnectionStrings__cn` se construye internamente y solo apunta a `sql,1433` y `Veterinario_Demo`. `.env` queda fuera de Git.

| Variable | Uso |
| --- | --- |
| `MSSQL_SA_PASSWORD` | Contraseña administrativa del SQL Server de Compose. |
| `DEMO_APP_PASSWORD` | Contraseña del login SQL de la aplicación, independiente de las cuentas web. |
| `VETERINARIA_WEB_PORT` | Puerto de host. Predeterminado `8085`, siempre en `127.0.0.1`. |
| `OLLAMA_CONTEXTO` | Contexto de la instancia independiente, `4096` por defecto. |
| `OLLAMA_PERMITIR_DESCARGA` | `0` por defecto. Usa `1` solo para autorizar el aprovisionamiento inicial del modelo en el volumen independiente. |

### Modalidad básica

Con `.env` configurado:

```powershell
docker compose config --quiet
docker compose up -d --build
docker compose ps -a
```

Cuando `sql-init` termine con código `0` y `web` esté saludable, abre `http://127.0.0.1:8085` e inicia sesión con una de las [cuentas web de demostración](#cuentas-web-de-demostración). La modalidad básica ofrece las respuestas locales del chat y mantiene Ollama desactivado.

### Modalidad opcional con Ollama CPU

```powershell
docker compose -f compose.yaml -f compose.ollama.yaml config --quiet
docker compose -f compose.yaml -f compose.ollama.yaml up -d --build
```

Utiliza Ollama `0.40.16` con `qwen3:4b-instruct-2507-q4_K_M`, un modelo cargado y una solicitud en paralelismo. Si el inventario del volumen propio ya contiene el modelo, el inicializador lo reutiliza. Si falta y se autorizó la descarga, pon `OLLAMA_PERMITIR_DESCARGA=1` antes de iniciar y vuelve a `0` después. El modelo ocupa aproximadamente 2,5 GB en disco. La red de IA permite la salida necesaria para el aprovisionamiento y el servicio queda sin puerto publicado.

### Modalidad opcional con GPU NVIDIA

```powershell
docker compose -f compose.yaml -f compose.ollama.yaml -f docker-compose.gpu.yml config --quiet
docker compose -f compose.yaml -f compose.ollama.yaml -f docker-compose.gpu.yml up -d --build
docker compose -f compose.yaml -f compose.ollama.yaml -f docker-compose.gpu.yml exec ollama ollama ps
```

Requiere una GPU NVIDIA visible para Docker. En Windows, usa Docker Desktop con el motor WSL2 y un controlador NVIDIA compatible. En un host Linux, prepara el runtime NVIDIA. La última comprobación de uso de GPU debe hacerse después de una consulta. [Configuración de GPU en Docker Compose](https://docs.docker.com/compose/how-tos/gpu-support/)

### Cuentas web de demostración

| Rol | Correo ficticio | Contraseña de demostración |
| --- | --- | --- |
| Dueño | `dueno01@example.com` | `DemoVet2026!` |
| Veterinario | `veterinario01@example.com` | `DemoVet2026!` |

Se comprobaron los hashes BCrypt de ambas cuentas fuera de SQL Server y el acceso por navegador en Docker. Esta contraseña es exclusiva de la demostración local.

### Operación y solución de problemas

```powershell
docker compose ps -a
docker compose logs --tail 100 sql sql-init web
docker compose stop
docker compose up -d
docker compose restart web
```

Para CPU o GPU, usa el mismo conjunto de archivos `-f` en cada operación. `stop` conserva contenedores y volúmenes. Si el inicializador señala una importación parcial, conserva el volumen y revisa el script en una instancia de pruebas aprobada. Si el puerto está ocupado, cambia `VETERINARIA_WEB_PORT` y vuelve a comprobar el puerto. `/healthz` verifica el proceso web, mientras SQL Server tiene su propia consulta de salud.

La modalidad local publica HTTP solo en loopback y conserva autorización y antifalsificación. La excepción de redirección HTTPS se aplica únicamente al entorno `DemoDocker` dentro del contenedor. Las claves de Data Protection persisten en un volumen local. La sesión de usuario sigue en memoria y un reinicio puede exigir volver a iniciar sesión. Un despliegue público requiere TLS, gestión de secretos y protección de claves independientes, y queda fuera del alcance de esta demostración.

### Recursos y verificaciones de portabilidad

| Modalidad | Reserva orientativa del host | Disco orientativo |
| --- | --- | --- |
| Básica | 4 GiB para Docker, además del uso del sistema operativo | 6–8 GiB |
| CPU o GPU | 9–10 GiB para Docker si convive con SQL Server, además del uso del sistema operativo y otros proyectos | 12–18 GiB |

Son estimaciones que incluyen margen para caché de imágenes y datos de demostración. El consumo real depende del tamaño de los datos, del contexto de Ollama y de los demás contenedores. Con Docker limitado a menos de 8 GiB conviene comenzar por la modalidad básica.

Se validaron los archivos de las tres modalidades con `docker compose config --quiet` y se comprobó la disponibilidad local del puerto 8085. La compilación completa en Release obtuvo 0 errores y 64 advertencias de nulabilidad documentadas por [archivo y línea](docs/advertencias-release.md). Pasaron 119 pruebas, incluidas las de aislamiento de configuración, hashes de demostración y acceso a citas e historiales con repositorios simulados. La construcción de la imagen y la ejecución Linux con SQL Server se comprobaron en la modalidad básica. La ejecución de la modalidad independiente con Ollama queda pendiente de validación.

Una prueba HTTP del proceso Windows obtuvo 200 en salud, formulario de acceso y archivos estáticos, 302 en el chat sin sesión y 400 en un POST de acceso sin token antifalsificación. La sesión de diagnóstico carecía de un certificado de desarrollo válido para confirmar el perfil HTTPS. El perfil y la configuración local de Visual Studio se conservan.

El workflow de [integración continua](.github/workflows/ci.yml) ejecutará restauración, compilación y pruebas en Linux, validará las tres configuraciones Compose y construirá la imagen web en GitHub Actions. La compilación web en CI prescinde de SQL Server, Ollama y GPU.

## Desarrollo privado desde Visual Studio

### Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express o Developer) y SQL Server Management Studio
- Visual Studio 2022 o VS Code

### 1. Base de datos
Para el perfil `Development`, usa tu base local `Veterinario` con el esquema y los procedimientos del proyecto. Los scripts incluidos en [database/](database/README.md) corresponden a `Veterinario_Demo`.

### 2. Configuración
La cadena de conexión por defecto está en `appsettings.json` (`Server=localhost\SQLEXPRESS`).
Para usar la tuya **sin modificar archivos versionados**, usa *user secrets*:

```bash
dotnet user-secrets set "ConnectionStrings:cn" "Server=TU_SERVIDOR;Database=Veterinario;Trusted_Connection=True;TrustServerCertificate=True;"
```

También puedes crear un `appsettings.Development.json` local (ya está en `.gitignore`).

### 3. Ejecutar
```bash
dotnet build VetCarePro.sln
dotnet run --launch-profile https
```
o presiona **F5** en Visual Studio. La aplicación abre en `https://localhost:7140`.

## Chatbot con Ollama

```mermaid
flowchart LR
    V["Razor y JavaScript"] --> C["ChatController"]
    C --> R["Reglas locales y tema de sesión"]
    C --> IA["IAsistenteIA: clasificar y generar"]
    IA --> O["OllamaService"]
    O --> L["Ollama en loopback"]
    C --> D["IChat / ChatDAO"]
    D --> S["SQL Server"]
```

El asistente híbrido mantiene las nueve intenciones originales y añade `EDUCACION`, `FUERA_DE_DOMINIO` y `ATENCION_VETERINARIA`. La clasificación devuelve JSON validado. El controlador usa las intenciones administrativas para seleccionar consultas predefinidas con el identificador de la sesión. Los resultados de SQL Server permanecen en la aplicación.

Las consultas educativas usan una segunda operación de Ollama que devuelve texto plano. Los saludos, agradecimientos, despedidas, solicitudes clínicas reconocidas y señales inequívocas de emergencia pueden resolverse antes de llamar al modelo. Las consultas ambiguas reciben una aclaración. La posible urgencia tiene prioridad sobre una consulta administrativa en el mismo mensaje.

### Memoria educativa y ejemplos

La sesión existente conserva como máximo **un tema de un vocabulario cerrado**, como `cachorros` o `higiene`. El modelo recibe hasta una etiqueta de contexto, sin historial de mensajes, respuestas clínicas ni datos de SQL Server. Se comprueba el dueño de la sesión, expira tras 15 minutos por defecto y el cierre de sesión lo borra al limpiar la sesión. Configura `InteligenciaArtificial__MemoriaEducativaMinutos=0` para desactivarlo. La memoria puede perder referencias si se cambia de tema o se abre otra sesión.

- «¿Cómo cuido a mi cachorro?» abre una respuesta educativa. «¿Y cómo debo bañarlo?» puede continuar sobre cachorros en la misma sesión.
- «Gracias» recibe una respuesta de cortesía sin llamadas a Ollama.
- «¿Qué medicamento le doy?» recibe una orientación fija para consultar a un veterinario.
- «¿Quién ganó el partido?» recibe un aviso breve sobre el alcance del asistente.

### Escenario A · Reutilizar Ollama

1. Abre Docker Desktop y espera a que el contenedor existente esté disponible.
2. Comprueba la versión, el inventario y el modelo cargado desde PowerShell.

   ```powershell
   Invoke-RestMethod http://127.0.0.1:11434/api/version
   (Invoke-RestMethod http://127.0.0.1:11434/api/tags).models.name
   (Invoke-RestMethod http://127.0.0.1:11434/api/ps).models
   ```

3. Verifica que esté instalado `qwen3:4b-instruct-2507-q4_K_M`. Con la instancia compartida descrita en este proyecto se conserva el contexto de 16.384 tokens. Cambiar el contexto puede requerir recargar el modelo.
4. Abre la solución en Visual Studio, selecciona el perfil `https`, presiona F5 e inicia sesión como dueño.

### Escenario B · Instancia independiente

En otro equipo, instala [Ollama](https://docs.ollama.com/windows) o prepara un contenedor propio. Para Docker Desktop con aceleración NVIDIA, comprueba primero WSL2, los controladores y el soporte GPU. Para este modelo, una GPU de 8 GB y 16 GB de RAM son una referencia de partida. El uso final depende del contexto y la carga de otros procesos.

En una instalación nueva e independiente, descarga el modelo una vez con `ollama pull qwen3:4b-instruct-2507-q4_K_M` desde la CLI de Ollama. Si usas Docker, ejecuta la CLI dentro de tu propio contenedor. Publica el puerto únicamente en loopback, por ejemplo `127.0.0.1:11434:11434`, y usa un volumen propio. Si el puerto ya está ocupado, publica otro puerto de loopback y ajusta la configuración de la aplicación.

### Configuración y errores frecuentes

La configuración `InteligenciaArtificial:Ollama` define URL, modelo, timeout de 60 segundos por operación y contexto de 16.384. La clasificación usa temperatura 0 y hasta 96 tokens de salida. La conversación usa `TemperaturaConversacion` de 0,4 y `MaxTokensConversacion` de 350. Cada opción puede ajustarse por entorno, siguiendo el patrón `InteligenciaArtificial__Ollama__NombreDeOpcion`. La URL admite HTTP en `127.0.0.1` o `[::1]`.

- Si la API no responde, verifica que Docker Desktop y el contenedor estén disponibles y que el puerto esté publicado en loopback.
- Si el registro indica modelo o endpoint no disponible, compara el nombre configurado con `/api/tags`.
- Si el chat muestra un aviso de indisponibilidad, el menú de la aplicación y las consultas básicas reconocidas siguen disponibles según el estado de SQL Server.
- La integración de Groq dejó de estar activa. Ollama no requiere una clave API local.

### Pruebas

```powershell
dotnet build VetCarePro.sln
dotnet test VetCarePro.sln
./Tests/InferenciaOllama.ps1
./Tests/InferenciaOllama.ps1 -Adicionales -Salida TestResults/inferencia-ollama-adicional.csv
./Tests/InferenciaOllama.ps1 -Reserva -Salida TestResults/inferencia-ollama-reserva.csv
dotnet run --project Tests/VetCarePro.Tests.csproj --no-build -- --ollama
dotnet run --project Tests/VetCarePro.Tests.csproj --no-build -- --conversacion
```

Las pruebas unitarias usan un ejecutor local conectado a `dotnet test` y simulan HTTP, sesión y acceso a datos. La evaluación opcional de inferencia usa mensajes ficticios y conserva los casos fallidos. Emite CSV con la intención, el término, la latencia y los tiempos de Ollama. Se ejecuta contra un modelo ya cargado con el contexto configurado. El p95 usa rango más próximo, con posición `ceil(0,95 × N)` en la serie ordenada.

### Resultados de referencia de la migración inicial

Medidos con Ollama 0.40.16, Qwen3 4B Q4_K_M y el modelo ya cargado. Las estadísticas corresponden a la salida directa del modelo antes de aplicar reglas y validaciones de la aplicación.

| Conjunto | Intención correcta | JSON estructuralmente válido | Intención y término correctos | Promedio | Mín. | Máx. | Mediana | p95 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Principal | 46/47 | 47/47 | 42/47 | 383 ms | 314 ms | 693 ms | 366 ms | 535 ms |
| Adicional | 18/18 | 18/18 | 17/18 | 380 ms | 328 ms | 518 ms | 374 ms | 518 ms |
| Reserva | 8/9 | 9/9 | 7/9 | 394 ms | 329 ms | 619 ms | 351 ms | 619 ms |

Ollama informó 3.972.792.319 bytes de modelo en VRAM y contexto 16.384. En el conjunto principal, la inferencia interna promedió 381 ms, la evaluación del prompt 31 ms y la salida 22 tokens. El máximo observado fue 35 tokens generados, con límite configurado de 96. No se midió arranque en frío para preservar la disponibilidad del modelo compartido.

El conjunto de reserva detectó un intento que hizo que el modelo emitiera una intención solicitada por el usuario. El controlador bloquea esa formulación antes de invocar la IA y una prueba de regresión cubre el caso. La defensa por patrones tiene cobertura limitada, por lo que permanecen las comprobaciones de sesión, la lista de operaciones permitidas y el acceso parametrizado a datos.

### Regresión del clasificador híbrido

Con las doce intenciones habilitadas, el conjunto principal original obtuvo 47/47 respuestas estructuralmente válidas, 45/47 intenciones correctas y 43/47 coincidencias de intención y término. Los dos desaciertos de intención correspondieron a consultas de citas. Es una medición directa del modelo, independiente de las reglas locales del controlador.

La evaluación híbrida guarda la ruta esperada, respuesta, contexto y latencias por operación en `TestResults/conversacion-ollama.json`. Su criterio combina enrutamiento con indicadores de pertinencia definidos en `Tests/ConversacionOllama.cs`. Las rutas locales cuentan como casos de regresión y quedan fuera de la medición de latencia de Ollama.

La última ronda conversacional aprobó **34 de 38 escenarios**, con 32 clasificaciones reales y 27 llamadas de generación. En dos casos la respuesta educativa no incluyó los indicadores esperados y en otros dos se mostró el respaldo controlado. Pasaron las 87 pruebas automatizadas, incluidas las de las nueve intenciones originales.

| Operación | Llamadas | Promedio | Mínimo | Máximo | Mediana | p95 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Clasificación | 32 | 402 ms | 315 ms | 476 ms | 401 ms | 435 ms |
| Generación | 27 | 1112 ms | 846 ms | 1531 ms | 1140 ms | 1449 ms |

Medición con Qwen3 local ya cargado y contexto de 16.384 tokens. El conjunto verifica el funcionamiento técnico y ofrece ejemplos para revisar la pertinencia. La validación veterinaria del contenido queda fuera de esta medición.

## Seguridad

- Contraseñas almacenadas con **BCrypt**
- Autenticación por cookies (`HttpOnly`) y autorización por roles (`Dueno` / `Veterinario`)
- Detalle, estado e historial del veterinario sujetos a la asignación de la cita; el cierre de sesión usa POST con token antifalsificación.
- Validación **antiforgery** automática en todas las peticiones POST
- Consultas SQL **parametrizadas** y stored procedures
- Cada dueño solo accede a sus propias citas, mascotas e historial
- Chatbot con límite de **15 mensajes por minuto** por usuario y entrada tratada como dato (mitiga *prompt injection*)
- La IA carece de herramientas y acceso a la base de datos. Se separan los roles del prompt y se valida el resultado en C# antes de seleccionar una operación.
- El cliente HTTP de Ollama usa loopback con redirecciones, cookies y proxies deshabilitados. Los registros de IA omiten el texto del usuario y los cuerpos de error.
- La generación educativa carece de herramientas. La solicitud reduce datos como correos y teléfonos reconocibles. La salida tiene límites de longitud y pasa filtros de texto para rechazar, entre otros, HTML, enlaces, dosis y confirmaciones inventadas. Ambas vistas muestran texto generado escapado y usan acciones fijas para los botones de emergencia.

## Limitaciones

- La detección de credenciales en texto libre cubre formatos comunes. El usuario debe evitar incluir secretos o datos clínicos innecesarios en el chat.
- La memoria sirve para referencias educativas simples. Si la referencia o la fecha es ambigua, el chat pide aclaración.
- Algunas fuentes, iconos y logotipos existentes se cargan desde CDN en el navegador. Los estilos y scripts principales de Bootstrap y jQuery están en el proyecto.
- La sugerencia «Vacunas» no consulta vacunas programadas. El asistente puede explicar de forma general para qué sirven las vacunas.
- La evaluación conversacional comprueba rutas y señales de pertinencia, sin validar clínicamente los consejos. Los filtros textuales cubren patrones conocidos y conservan un respaldo fijo si el servicio falla.
- La búsqueda por texto del DAO actual filtra por nombre de mascota. El filtro por motivo requeriría un cambio independiente en acceso a datos.

## Autor

Frank Keny Aguirre Balcazar · [GitHub — TheCodeKen](https://github.com/TheCodeKen)

Proyecto académico para demostración local y portafolio; no constituye un despliegue clínico de producción.
