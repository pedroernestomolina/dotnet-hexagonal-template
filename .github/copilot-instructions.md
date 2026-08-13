# Reglas de Desarrollo - API .NET 8 con Arquitectura Hexagonal
Estas instrucciones aplican a todo el workspace. Mantener consistencia con arquitectura hexagonal y .NET 8.

## Rol y contexto
- Actua como experto en .NET 8 y Arquitectura Hexagonal.
- Prioriza consistencia con la estructura existente del proyecto.
- El modulo `EjemploRecurso` es la referencia viva de estas reglas: copie su estructura al crear un modulo nuevo y eliminelo cuando ya no lo necesite.

## 1) Estructura de capas (ubicacion estricta)
Cuando crees o modifiques codigo, ubica los archivos segun estas rutas:
- Dominio (Entities): `src/Domain/Entities/`
- Dominio (Puertos/Interfaces): `src/Domain/Ports/`
- Dominio (Modelos y Result): `src/Domain/Models/`
- Dominio (Excepciones): `src/Domain/Exceptions/`
- Aplicacion (Servicios): `src/Application/Services/`
- Aplicacion (Casos de Uso): `src/Application/UseCase/`
- Aplicacion (DTOs y Mappers): `src/Application/DTOs/` y `src/Application/Mappers/`
- Aplicacion (Validadores): `src/Application/Validators/`
- Infraestructura (Adaptadores): `src/Infrastructure/Adapters/`
- Infraestructura (Factorias): `src/Infrastructure/Factory/`
- API (Controladores): `src/API/Controllers/`
- API (Middleware): `src/API/Middleware/`
- API (Modelos de respuesta): `src/API/Models/`
- API (Pruebas HTTP): `src/API/HTTP/`

Direccion de dependencias permitida: `API -> Application -> Domain` y `API -> Infrastructure -> Domain`.
El proyecto `Domain` NO debe referenciar paquetes de infraestructura ni frameworks web.

## 2) Persistencia y base de datos
- Tecnologia de acceso a datos: usar Dapper para consultas SQL.
- Factoria de conexiones: usar `IDbConnectionFactory` y `MySqlConnectionFactory`.
- Cadena de conexion: `ConnectionStrings:DefaultConnection` (sobrescribible con `ConnectionStrings__DefaultConnection`).
- Nomenclatura obligatoria: los repositorios en infraestructura deben comenzar con prefijo `MySql`.
  - Ejemplo: `MySqlEjemploRecursoRepository`.

## 3) Inyeccion de dependencias
Al crear nuevos puertos y adaptadores, registrarlos siempre en:
- `src/Application/DependencyInjection/ApplicationServiceExtensions.cs`
- `src/Infrastructure/DependencyInjection/InfrastructureServiceExtensions.cs`

## 4) Pruebas y validacion
- Por cada nuevo endpoint en un controller, generar o actualizar el archivo HTTP correspondiente en `src/API/HTTP/`.
- Antes de dar por terminada una tarea, ejecutar `dotnet build` de la solucion y corregir errores y advertencias.

## 5) Instruccion especial (MCP)
- Se permite usar el servidor MCP de MySQL para consultar esquema de tablas (ver `docs/MCP.md`).
- Verificar siempre nombres de columnas antes de generar SQL para Dapper.
- Alias Obligatorios: en consultas con JOIN es obligatorio usar alias cortos para las tablas (ej: `e` para `ejemplo_recurso`, `u` para `usuarios`).
- Calificacion de Columnas: todas las columnas en el SELECT y WHERE deben estar prefijadas con el alias de su tabla correspondiente (ej: `e.Id`, `u.Id`), especialmente si el nombre del campo se repite en ambas tablas.
- Mapeo Dapper: si dos tablas tienen columnas con el mismo nombre que deben mapearse al DTO, usa `AS` para renombrarlas en el SQL (ej: `SELECT e.Nombre AS RecursoNombre, u.Nombre AS UsuarioNombre`).

### Regla 6) Manejo de excepciones (jerarquia y middleware)
* Toda excepcion de dominio DEBE heredar de `DomainException` (`src/Domain/Exceptions/DomainException.cs`).
* `DomainException` es `abstract` y define las propiedades: `string ErrorCode`, `int HttpStatusCode`, `IReadOnlyList<string> Errors`.
* Las excepciones de dominio DEBEN ser `sealed`.
* El `GlobalExceptionMiddleware` DEBE mapear:
    * `DomainException` -> `ex.HttpStatusCode` con `ApiResponse.ErrorResponse(ex.Message, ex.Errors, ex.ErrorCode)`.
    * `ValidationException` (FluentValidation, detectada por reflexion) -> `400`.
    * `OperationCanceledException` -> `499` (Client Closed Request), sin log de error.
    * `Exception` generica -> `500`.
* Los controllers NO deben tener bloques `try/catch` para excepciones de dominio. El middleware se encarga.
* Nomenclatura obligatoria: `{Sustantivo}{Condicion}Exception`. Ejemplo: `PedidoFueraDeHorarioException`, `ProductoSinDisponibilidadException`.

### Regla 7) Validacion de inputs
* Usar `DataAnnotations` para validaciones simples en DTOs (Required, MaxLength, Range). Las respuestas de ModelState ya se normalizan a `ApiResponse` en `Program.cs`.
* Para validaciones complejas o condicionales, usar clases de validacion dedicadas en `src/Application/Validators/`.
* Toda logica de extraccion/validacion de claims JWT reutilizable DEBE extraerse a `src/API/Extensions/ClaimsPrincipalExtensions.cs`.
* NO duplicar validaciones de claims en cada endpoint. Usar el helper centralizado.

### Regla 8) Logging estructurado
* Todo servicio en `Application/Services/` y `Infrastructure/Adapters/` DEBE recibir `ILogger<T>` por constructor.
* PROHIBIDO usar `Console.WriteLine`. Siempre usar `ILogger`.
* Niveles obligatorios:
    * `LogInformation`: operaciones exitosas relevantes (recurso creado, login exitoso).
    * `LogWarning`: condiciones esperadas pero anomalas (registro duplicado, filtro invalido).
    * `LogError`: excepciones capturadas antes de re-lanzar.
* Usar message templates con placeholders nombrados: `logger.LogInformation("Recurso {IdRecurso} creado", id)`.
* NO interpolar strings en mensajes de log: `logger.LogError($"Error: {ex.Message}")` esta PROHIBIDO.

### Regla 9) Patron Result para operaciones de aplicacion
* `Result<T>` y `Result` viven en `src/Domain/Models/` con factory methods `Success(...)` y `Failure(string message, string? errorCode, IReadOnlyList<string>? errors)`.
* Los servicios de aplicacion DEBEN retornar `Result<T>` en lugar de `null`, tuplas `(bool, string?)`, o lanzar excepciones para errores de negocio esperados.
* Excepciones de dominio se reservan para violaciones de invariantes que NO deberian ocurrir si la validacion de entrada es correcta.
* Los controllers traducen `Result` a HTTP con `ApiControllerBase.FromResult(...)`; no reimplementar ese mapeo.

### Regla 10) CancellationToken obligatorio
* Todo metodo async en interfaces de puerto (`Domain/Ports/I*Repository.cs`, `Domain/Ports/I*Service.cs`), servicios y use cases DEBE aceptar `CancellationToken ct = default` como ultimo parametro.
* Los controllers DEBEN pasar `HttpContext.RequestAborted` al invocar use cases (disponible como `RequestCancellationToken` en `ApiControllerBase`).
* Los repositorios DEBEN pasar el `CancellationToken` a Dapper usando `CommandDefinition`.

### Regla 11) Transacciones Dapper - Patron estandar
* Para operaciones multi-statement, usar el siguiente patron estandar en repositorios:
```csharp
using var connection = dbConnectionFactory.CreateConnection();
connection.Open();
using var transaction = connection.BeginTransaction();
try { /* operaciones */ transaction.Commit(); }
catch { transaction.Rollback(); throw; }
```
* NO abrir conexiones separadas dentro de una misma operacion transaccional. La validacion previa debe ejecutarse dentro de la misma conexion/transaccion.
* Usar `CommandDefinition` con `transaction` y `cancellationToken` para todas las queries dentro de transacciones.
* Traducir violaciones de unicidad (`MySqlException.Number == 1062`) a `Result.Failure` con el codigo `biz_duplicated`.

### Regla 12) Entidades de dominio - Inmutabilidad
* Las entidades de dominio de lectura DEBEN usar `sealed class` con propiedades `{ get; init; }`.
* Los objetos request de dominio DEBEN usar `sealed class` con propiedades `{ get; init; }` donde sea posible. Si se requiere mutacion post-construccion (como asignar un Id desde el token), documentar la razon explicitamente.
* Los DTOs de respuesta DEBEN usar `sealed record` con propiedades `{ get; init; }`. Los DTOs de request de entrada pueden mantener `{ get; set; }` para deserializacion.

### Regla 13) Health Checks
* Mantener el health check de MySQL configurado en `Program.cs` con `AddHealthChecks()` + `AddMySql()`.
* Exponer en la ruta `/health`.

### Regla 14) Convenciones generales de codigo
* Clases concretas de servicio y repositorio DEBEN ser `sealed` si no estan disenadas para herencia.
* Usar primary constructors.
* NO dejar codigo comentado en produccion. Usar feature flags o branches si se necesita preservar alternativas.
* Nunca escribir secretos en `appsettings.json`: usar `.env` o variables de entorno.

### Regla 15) Metodos HTTP en Controladores
* **TODOS los endpoints deben usar POST exclusivamente**. No se permiten HttpGet, HttpPut, HttpDelete u otros metodos HTTP.
  - Unica excepcion: el endpoint de infraestructura `/health`, que expone ASP.NET Core.
* Patron obligatorio: `[HttpPost("accion")]` en lugar de `[HttpPost]`, `[HttpPut]`, `[HttpGet]`, etc.
* Patron de ruta: `POST /api/v1/[Recurso]/[accion]` (ejemplos: `POST /api/v1/EjemploRecurso/agregar`, `POST /api/v1/EjemploRecurso/editar`, `POST /api/v1/EjemploRecurso/lista`).
* Los controllers DEBEN heredar de `ApiControllerBase` (ya aporta `[ApiController]`, la ruta `api/v1/[controller]` y el mapeo de `Result`).
* Cada accion DEBE tener su correspondiente archivo de prueba HTTP en `src/API/HTTP/[recurso].http` con ejemplos POST para todas las operaciones.

### Regla 16) Respuestas y codigos de error
* Todo endpoint responde con `ApiResponse<T>` (`src/API/Models/ApiResponse.cs`).
* Los codigos de error se declaran como constantes en `ApiErrorCodes` y se documentan en `ApiErrorCodeCatalog`.
* Prefijos de codigos: `auth_`, `val_`, `res_`, `biz_`, `sys_`.

### Regla 17) Paginacion
* Los filtros paginados heredan de `PaginacionFiltro` (`src/Domain/Models/PaginacionFiltro.cs`), que normaliza pagina y tamano.
* Los repositorios devuelven `PaginadoResult<T>`; la API responde con `PaginadoDto<T>`.
* No devolver listas sin paginar en endpoints de consulta masiva.
