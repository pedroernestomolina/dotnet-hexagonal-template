# HexApiBase
API Web en .NET 8 con arquitectura hexagonal, Dapper sobre MySQL y la infraestructura
transversal ya resuelta (respuestas estandarizadas, errores, paginación, JWT, SignalR,
correo, PDF, imágenes y health checks).

## Requisitos
- SDK de .NET 8
- MySQL 5.7+ / MariaDB
- Node.js (opcional, solo si usa el servidor MCP)

## Puesta en marcha
1. Configure las variables de entorno. El proyecto ya incluye un `.env` con placeholders
   (copia de `.env.example`): reemplace la cadena de conexión, la clave JWT y los datos de Resend.
   ```bash
   # mínimo indispensable en .env
   ConnectionStrings__DefaultConnection=Server=localhost;Port=3306;Database=mi_bd;Uid=mi_usuario;Pwd=mi_clave;
   Jwt__Key=una_clave_de_al_menos_32_caracteres
   ```
2. Restaure y compile:
   ```bash
   dotnet restore
   dotnet build
   ```
3. Ejecute la API:
   ```bash
   dotnet run --project src/API
   ```
4. Verifique:
   - Swagger: `http://localhost:5080/swagger`
   - Health check: `http://localhost:5080/health`
   - Ping: `POST http://localhost:5080/api/v1/Diagnostico/ping`

## Estructura
```
src
├── Domain          Entidades, puertos (interfaces), modelos (Result, paginación) y excepciones
├── Application     DTOs, mappers, servicios, casos de uso, validadores y DI
├── Infrastructure  Adaptadores (MySQL, Resend, QuestPDF, storage, SignalR, JWT), factorías y DI
└── API             Controllers, middleware, modelos de respuesta, extensiones y pruebas .http
```

Dirección de dependencias: `API → Application → Domain` y `API → Infrastructure → Domain`.
El proyecto `Domain` no depende de ningún framework externo.

## Convenciones obligatorias
Las reglas completas están en `.github/copilot-instructions.md`. Resumen:
- **Todos los endpoints son POST**: `POST /api/v1/[Recurso]/[accion]` (excepción: `/health`).
- Los controllers heredan de `ApiControllerBase` y devuelven `ApiResponse<T>`.
- Repositorios MySQL con prefijo `MySql`, SQL con alias de tabla y `CommandDefinition` con `CancellationToken`.
- `Result<T>` para errores de negocio esperados; `DomainException` sellada para invariantes.
- `ILogger<T>` con message templates. `Console.WriteLine` está prohibido.
- Todo servicio, caso de uso y adaptador nuevo se registra en los archivos de `DependencyInjection`.
- Cada endpoint nuevo requiere su archivo de prueba en `src/API/HTTP/`.
- Los secretos van en `.env` o variables de entorno, nunca en `appsettings.json`.

## Módulo de ejemplo
Si generó el proyecto con el módulo de ejemplo, `EjemploRecurso` es un slice vertical completo
que documenta todas las convenciones. Cree la tabla y pruébelo:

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

Cuando ya no lo necesite, elimine estos archivos:
`src/Domain/Entities/EjemploRecurso.cs`, `src/Domain/Models/EjemploRecursoFiltro.cs`,
`src/Domain/Ports/IEjemploRecurso*.cs`, `src/Application/DTOs/EjemploRecursoDtos.cs`,
`src/Application/Mappers/EjemploRecursoMapper.cs`, `src/Application/Services/EjemploRecursoService.cs`,
`src/Application/UseCase/EjemploRecursoUseCases.cs`, `src/Application/Validators/EjemploRecursoValidator.cs`,
`src/Infrastructure/Adapters/MySqlEjemploRecursoRepository.cs`,
`src/API/Controllers/EjemploRecursoController.cs`, `src/API/HTTP/ejemplo_recurso.http`
y sus registros en los dos archivos de `DependencyInjection`.

## Cómo agregar un módulo nuevo
1. `src/Domain/Entities/MiRecurso.cs` — entidad `sealed` con `{ get; init; }`.
2. `src/Domain/Models/MiRecursoFiltro.cs` — hereda de `PaginacionFiltro` si necesita paginar.
3. `src/Domain/Ports/IMiRecursoRepository.cs` y `IMiRecursoService.cs`.
4. `src/Application/DTOs/MiRecursoDtos.cs` — request con DataAnnotations, response `sealed record`.
5. `src/Application/Mappers/MiRecursoMapper.cs`.
6. `src/Application/Services/MiRecursoService.cs` — validaciones + `Result<T>` + `ILogger<T>`.
7. `src/Application/UseCase/MiRecursoUseCases.cs` — un caso de uso por acción.
8. `src/Infrastructure/Adapters/MySqlMiRecursoRepository.cs` — Dapper con alias y transacciones.
9. Registre todo en `ApplicationServiceExtensions` e `InfrastructureServiceExtensions`.
10. `src/API/Controllers/MiRecursoController.cs` — hereda de `ApiControllerBase`, solo POST.
11. `src/API/HTTP/mi_recurso.http` — ejemplos de todas las acciones.

## Módulos de infraestructura disponibles
| Módulo | Puerto (Domain) | Adaptador | Endpoint de ejemplo |
| --- | --- | --- | --- |
| Correo / OTP | `IEmailSender`, `IPasswordRecoveryEmailSender` | `ResendEmailSender` | `POST /api/v1/Cuenta/recuperar-clave` |
| Reportes PDF | `IReportePdfService` | `QuestPdfReportePdfService` | `POST /api/v1/Reporte/ejemplo-pdf` |
| Imágenes | `IImagenProcesadorService`, `IImagenStorageService` | `LocalFileImagenStorageService` | `POST /api/v1/Archivo/guardar-imagen` |
| Tiempo real | `INotificacionTiempoRealNotifier` | `NotificacionesHub` + `SignalRNotificacionNotifier` | `POST /api/v1/Notificacion/emitir` |
| Seguridad | `IJwtTokenGenerator`, `IPasswordHasher` | `JwtTokenGenerator`, `BcryptPasswordHasher` | — |
| Diagnóstico | — | — | `POST /api/v1/Diagnostico/codigos-error` |

Cada módulo tiene marcada la lógica pendiente con el comentario `PENDIENTE DE NEGOCIO`.

## Tiempo real (SignalR)
- Hub: `/hub/notificaciones`
- Métodos del cliente: `UnirseAGrupo(grupo)`, `SalirDeGrupo(grupo)`
- Autenticación: envíe el token en el header `Authorization` o como query string `?access_token=...`

## Contrato de respuesta
Todos los endpoints responden con la misma envoltura:
```json
{
  "success": true,
  "message": "Operacion Exitosa",
  "errorCode": null,
  "data": {},
  "errors": []
}
```
En caso de error, `errorCode` trae un código del catálogo consultable en
`POST /api/v1/Diagnostico/codigos-error`. Los errores 500 incluyen el header `X-Trace-Id`
para correlacionar con los logs.
