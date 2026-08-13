# HexApiBase — Plantilla base de API Web .NET 8 (Arquitectura Hexagonal)
Plantilla reutilizable `dotnet new` para crear APIs Web en .NET 8 con arquitectura hexagonal,
Dapper sobre MySQL y toda la infraestructura transversal ya resuelta: solo falta agregar
la lógica de negocio del nuevo proyecto.

## Contenido de la plantilla
- **Arquitectura hexagonal** en 4 proyectos: `Domain`, `Application`, `Infrastructure`, `API`.
- **Persistencia** con Dapper + `IDbConnectionFactory` / `MySqlConnectionFactory`, patrón estándar de transacciones y traducción de duplicados (error 1062).
- **Respuestas estandarizadas** con `ApiResponse<T>` y catálogo unificado de códigos de error (`ApiErrorCodes` + `ApiErrorCodeCatalog`).
- **Middleware global** de excepciones con logging estructurado y `TraceId` en la respuesta (`X-Trace-Id`).
- **Patrón Result** (`Result<T>` y `Result`) para errores de negocio esperados.
- **Paginación reutilizable**: `PaginacionFiltro` → `PaginadoResult<T>` → `PaginadoDto<T>`.
- **JWT** configurado con respuestas 401/403 en el mismo contrato de la API y soporte de token por query string para SignalR.
- **SignalR** con hub base en `/hub/notificaciones`, soporte de grupos y puerto de dominio para notificar.
- **Correo transaccional** con Resend (`IEmailSender` / `IPasswordRecoveryEmailSender`) y plantilla HTML de OTP para reseteo de clave.
- **Reportes PDF** con QuestPDF a partir de un modelo genérico `ReporteTabular`.
- **Imágenes**: validación por firma binaria (JPEG/PNG/WEBP), límite de tamaño, coherencia MIME y almacenamiento en carpeta pública `/upload`.
- **Health check** de MySQL en `/health`.
- **Integración MCP** de MySQL en modo solo lectura (ver `docs/MCP.md`).
- **Reglas de arquitectura** para agentes de IA en `.github/copilot-instructions.md`.
- **Módulo de ejemplo** `EjemploRecurso`: slice vertical completo que documenta todas las convenciones.

## Requisitos
- SDK de .NET 8
- MySQL 5.7+ / MariaDB
- Node.js (opcional, solo para el servidor MCP)

## Instalar la plantilla
Desde la raíz de `template-base`:

```bash
# Linux / macOS
chmod +x scripts/pack-install-template.sh
./scripts/pack-install-template.sh            # valida, empaqueta e instala
./scripts/pack-install-template.sh --local    # instala directo desde la carpeta
./scripts/pack-install-template.sh --test     # además genera y compila un proyecto de prueba
```

```powershell
# Windows
./scripts/pack-install-template.ps1
./scripts/pack-install-template.ps1 -Local
./scripts/pack-install-template.ps1 -Test
```

Instalación manual equivalente:
```bash
dotnet pack HexApiBase.Templates.csproj -o ./artifacts
dotnet new install ./artifacts/HexApiBase.Templates.1.0.0.nupkg
```

Desinstalar:
```bash
dotnet new uninstall HexApiBase.Templates
```

## Crear un proyecto nuevo
```bash
dotnet new hexapi8 -n MiNuevoProyecto
cd MiNuevoProyecto
```

Opciones disponibles:

- `--incluirModuloEjemplo` (bool, por defecto `true`): incluye el módulo `EjemploRecurso`.
- `--incluirMcp` (bool, por defecto `true`): incluye `.mcp.json`, `.vscode/mcp.json` y `docs/MCP.md`.
- `--incluirReglasIa` (bool, por defecto `true`): incluye `.github/copilot-instructions.md`.
- `--puertoHttp` (texto, por defecto `5080`) y `--puertoHttps` (texto, por defecto `7080`).

Ejemplo mínimo, sin módulo de ejemplo ni MCP:
```bash
dotnet new hexapi8 -n MiNuevoProyecto --incluirModuloEjemplo false --incluirMcp false
```

Ver todas las opciones: `dotnet new hexapi8 --help`

## Primeros pasos en el proyecto generado
1. Configure el entorno: el proyecto ya incluye un `.env` con placeholders (copia de `.env.example`). Reemplace los valores de conexión, JWT y Resend.
2. Restaure y compile:
   ```bash
   dotnet restore
   dotnet build
   ```
3. Cree la tabla del módulo de ejemplo (o elimine el módulo). El script está documentado en `src/Infrastructure/Adapters/MySqlEjemploRecursoRepository.cs`:
   ```sql
   CREATE TABLE ejemplo_recurso (
     id BIGINT AUTO_INCREMENT PRIMARY KEY,
     codigo VARCHAR(30) NOT NULL UNIQUE,
     nombre VARCHAR(150) NOT NULL,
     descripcion VARCHAR(500) NULL,
     esta_activo TINYINT(1) NOT NULL DEFAULT 1,
     creado_el DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
     actualizado_el DATETIME NULL
   );
   ```
4. Ejecute la API:
   ```bash
   dotnet run --project src/API
   ```
5. Abra Swagger en `http://localhost:5080/swagger` y verifique `http://localhost:5080/health`.
6. Pruebe los endpoints con los archivos de `src/API/HTTP/`.

## Cómo agregar un módulo nuevo
Siga el mismo orden del módulo de ejemplo:
1. `src/Domain/Entities/MiRecurso.cs` — entidad `sealed` con `{ get; init; }`.
2. `src/Domain/Models/MiRecursoFiltro.cs` — filtro que hereda de `PaginacionFiltro` (si necesita paginar).
3. `src/Domain/Ports/IMiRecursoRepository.cs` y `IMiRecursoService.cs` — puertos con `CancellationToken ct = default`.
4. `src/Application/DTOs/MiRecursoDtos.cs` — request con DataAnnotations, response como `sealed record`.
5. `src/Application/Mappers/MiRecursoMapper.cs` — mapeo explícito entidad ↔ DTO.
6. `src/Application/Services/MiRecursoService.cs` — validaciones y `Result<T>`, con `ILogger<T>`.
7. `src/Application/UseCase/MiRecursoUseCases.cs` — un caso de uso por acción.
8. `src/Infrastructure/Adapters/MySqlMiRecursoRepository.cs` — Dapper con alias, `CommandDefinition` y transacciones.
9. Registre servicio, casos de uso y repositorio en los dos archivos de `DependencyInjection`.
10. `src/API/Controllers/MiRecursoController.cs` — hereda de `ApiControllerBase`, solo `[HttpPost("accion")]`.
11. `src/API/HTTP/mi_recurso.http` — ejemplos POST de todas las acciones.

## Módulos de infraestructura listos para usar
| Módulo | Puerto (Domain) | Adaptador (Infrastructure) | Endpoint de ejemplo |
| --- | --- | --- | --- |
| Correo / OTP | `IEmailSender`, `IPasswordRecoveryEmailSender` | `ResendEmailSender` | `POST /api/v1/Cuenta/recuperar-clave` |
| Reportes PDF | `IReportePdfService` | `QuestPdfReportePdfService` | `POST /api/v1/Reporte/ejemplo-pdf` |
| Imágenes | `IImagenProcesadorService`, `IImagenStorageService` | `LocalFileImagenStorageService` | `POST /api/v1/Archivo/guardar-imagen` |
| Tiempo real | `INotificacionTiempoRealNotifier` | `NotificacionesHub` + `SignalRNotificacionNotifier` | `POST /api/v1/Notificacion/emitir` |
| Seguridad | `IJwtTokenGenerator`, `IPasswordHasher` | `JwtTokenGenerator`, `BcryptPasswordHasher` | — |
| Diagnóstico | — | — | `POST /api/v1/Diagnostico/codigos-error`, `GET /health` |

Cada módulo trae la interfaz, el DTO, el servicio, el registro en DI y un endpoint de ejemplo:
solo debe reemplazar el origen de datos o la plantilla por la lógica de su negocio.

## Convenciones obligatorias
Las reglas completas están en `.github/copilot-instructions.md`. Resumen:
- Todos los endpoints son **POST** con la forma `POST /api/v1/[Recurso]/[accion]` (excepto `/health`).
- Repositorios MySQL con prefijo `MySql` y SQL con alias de tabla.
- `Result<T>` para errores esperados; `DomainException` sellada para invariantes.
- `CancellationToken` en todos los métodos async.
- `ILogger<T>` con message templates; `Console.WriteLine` está prohibido.
- Registro obligatorio en los dos archivos de `DependencyInjection`.
- Secretos solo en `.env` o variables de entorno.

## Estructura
```
.
├── .github/copilot-instructions.md   Reglas de arquitectura para agentes de IA
├── .template.config/template.json    Definición de la plantilla dotnet new
├── .mcp.json / .vscode/mcp.json      Configuración del MCP de MySQL
├── .env / .env.example               Variables de entorno
├── docs/MCP.md                       Guía del MCP
├── scripts/                          Empaquetado e instalación (bash y PowerShell)
├── HexApiBase.sln
├── HexApiBase.Templates.csproj       Proyecto de empaquetado NuGet de la plantilla
└── src
    ├── Domain          Entidades, puertos, modelos (Result, paginación) y excepciones
    ├── Application     DTOs, mappers, servicios, casos de uso, validadores y DI
    ├── Infrastructure  Adaptadores (MySQL, Resend, QuestPDF, storage, SignalR, JWT), factorías y DI
    └── API             Controllers, middleware, modelos de respuesta, extensiones y pruebas .http
```

## Pendiente para una fase posterior
Los artefactos de despliegue (`Dockerfile`, `.dockerignore`, `docker-compose.yml`) no forman
parte de esta versión de la plantilla y se agregarán más adelante.
