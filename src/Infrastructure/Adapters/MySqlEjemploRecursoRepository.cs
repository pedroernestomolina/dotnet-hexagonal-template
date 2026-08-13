using System.Text;
using Dapper;
using Domain.Entities;
using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace Infrastructure.Adapters;

/// <summary>
/// Adaptador de persistencia de referencia. Convenciones obligatorias que ilustra:
/// - Prefijo MySql en el nombre de la clase.
/// - Alias corto de tabla (e) y todas las columnas calificadas con el alias.
/// - Renombrado con AS cuando el nombre de columna difiere de la propiedad del modelo.
/// - CommandDefinition con CancellationToken en todas las consultas.
/// - Patrón estándar de transacción para operaciones multi-statement.
/// - MySqlException 1062 traducida a un Result de negocio (duplicado).
///
/// Script de la tabla usada por este ejemplo:
/// CREATE TABLE ejemplo_recurso (
///   id BIGINT AUTO_INCREMENT PRIMARY KEY,
///   codigo VARCHAR(30) NOT NULL UNIQUE,
///   nombre VARCHAR(150) NOT NULL,
///   descripcion VARCHAR(500) NULL,
///   esta_activo TINYINT(1) NOT NULL DEFAULT 1,
///   creado_el DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
///   actualizado_el DATETIME NULL
/// );
/// </summary>
public sealed class MySqlEjemploRecursoRepository(
    IDbConnectionFactory dbConnectionFactory,
    ILogger<MySqlEjemploRecursoRepository> logger) : IEjemploRecursoRepository
{
    private const string SelectBaseSql = """
        SELECT
            CAST(e.id AS SIGNED) AS Id,
            e.codigo AS Codigo,
            e.nombre AS Nombre,
            COALESCE(e.descripcion, '') AS Descripcion,
            e.esta_activo AS Activo,
            e.creado_el AS CreadoEl,
            e.actualizado_el AS ActualizadoEl
        FROM ejemplo_recurso e
        """;

    public async Task<Result<EjemploRecurso>> AgregarAsync(
        string codigo,
        string nombre,
        string? descripcion,
        CancellationToken ct = default)
    {
        const string insertSql = """
            INSERT INTO ejemplo_recurso (codigo, nombre, descripcion, esta_activo, creado_el)
            VALUES (@Codigo, @Nombre, @Descripcion, 1, UTC_TIMESTAMP());
            """;

        var selectSql = $"{SelectBaseSql} WHERE e.id = LAST_INSERT_ID() LIMIT 1;";

        using var connection = dbConnectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            await connection.ExecuteAsync(new CommandDefinition(
                insertSql,
                new { Codigo = codigo, Nombre = nombre, Descripcion = descripcion },
                transaction: transaction,
                cancellationToken: ct));

            var creado = await connection.QueryFirstOrDefaultAsync<EjemploRecurso>(new CommandDefinition(
                selectSql,
                transaction: transaction,
                cancellationToken: ct));

            if (creado is null)
            {
                transaction.Rollback();
                return Result<EjemploRecurso>.Failure(
                    "No se pudo crear el recurso.",
                    "sys_operation_failed");
            }

            transaction.Commit();
            return Result<EjemploRecurso>.Success(creado, "Recurso creado correctamente.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            transaction.Rollback();
            logger.LogWarning(ex, "Código duplicado al crear recurso {Codigo}", codigo);
            return Result<EjemploRecurso>.Failure(
                "Ya existe un recurso con el código indicado.",
                "biz_duplicated",
                ["El código del recurso debe ser único."]);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            logger.LogError(ex, "Error creando recurso {Codigo}", codigo);
            throw;
        }
    }

    public async Task<Result<EjemploRecurso>> EditarAsync(
        long id,
        string nombre,
        string? descripcion,
        CancellationToken ct = default)
    {
        const string updateSql = """
            UPDATE ejemplo_recurso e
            SET e.nombre = @Nombre,
                e.descripcion = @Descripcion,
                e.actualizado_el = UTC_TIMESTAMP()
            WHERE e.id = @Id;
            """;

        var selectSql = $"{SelectBaseSql} WHERE e.id = @Id LIMIT 1;";

        using var connection = dbConnectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var filas = await connection.ExecuteAsync(new CommandDefinition(
                updateSql,
                new { Id = id, Nombre = nombre, Descripcion = descripcion },
                transaction: transaction,
                cancellationToken: ct));

            if (filas == 0)
            {
                transaction.Rollback();
                return Result<EjemploRecurso>.Failure(
                    "No se encontró el recurso solicitado.",
                    "res_not_found");
            }

            var actualizado = await connection.QueryFirstOrDefaultAsync<EjemploRecurso>(new CommandDefinition(
                selectSql,
                new { Id = id },
                transaction: transaction,
                cancellationToken: ct));

            transaction.Commit();
            return actualizado is null
                ? Result<EjemploRecurso>.Failure("No se pudo obtener el recurso actualizado.", "sys_operation_failed")
                : Result<EjemploRecurso>.Success(actualizado, "Recurso actualizado correctamente.");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            logger.LogError(ex, "Error editando recurso {IdRecurso}", id);
            throw;
        }
    }

    public async Task<Result<EjemploRecurso>> CambiarEstadoAsync(
        long id,
        bool activo,
        CancellationToken ct = default)
    {
        const string updateSql = """
            UPDATE ejemplo_recurso e
            SET e.esta_activo = @Activo,
                e.actualizado_el = UTC_TIMESTAMP()
            WHERE e.id = @Id;
            """;

        var selectSql = $"{SelectBaseSql} WHERE e.id = @Id LIMIT 1;";

        using var connection = dbConnectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var filas = await connection.ExecuteAsync(new CommandDefinition(
                updateSql,
                new { Id = id, Activo = activo },
                transaction: transaction,
                cancellationToken: ct));

            if (filas == 0)
            {
                transaction.Rollback();
                return Result<EjemploRecurso>.Failure(
                    "No se encontró el recurso solicitado.",
                    "res_not_found");
            }

            var actualizado = await connection.QueryFirstOrDefaultAsync<EjemploRecurso>(new CommandDefinition(
                selectSql,
                new { Id = id },
                transaction: transaction,
                cancellationToken: ct));

            transaction.Commit();
            return actualizado is null
                ? Result<EjemploRecurso>.Failure("No se pudo obtener el recurso actualizado.", "sys_operation_failed")
                : Result<EjemploRecurso>.Success(actualizado, "Estado del recurso actualizado correctamente.");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            logger.LogError(ex, "Error cambiando estado del recurso {IdRecurso}", id);
            throw;
        }
    }

    public async Task<Result<EjemploRecurso>> ObtenerPorIdAsync(long id, CancellationToken ct = default)
    {
        var sql = $"{SelectBaseSql} WHERE e.id = @Id LIMIT 1;";

        using var connection = dbConnectionFactory.CreateConnection();
        var recurso = await connection.QueryFirstOrDefaultAsync<EjemploRecurso>(new CommandDefinition(
            sql,
            new { Id = id },
            cancellationToken: ct));

        return recurso is null
            ? Result<EjemploRecurso>.Failure("No se encontró el recurso solicitado.", "res_not_found")
            : Result<EjemploRecurso>.Success(recurso);
    }

    public async Task<PaginadoResult<EjemploRecurso>> ObtenerPaginadoAsync(
        EjemploRecursoFiltro filtro,
        CancellationToken ct = default)
    {
        var condiciones = new List<string>();
        var parametros = new DynamicParameters();

        if (filtro.Activo.HasValue)
        {
            condiciones.Add("e.esta_activo = @Activo");
            parametros.Add("Activo", filtro.Activo.Value);
        }

        if (filtro.FechaDesde.HasValue)
        {
            condiciones.Add("e.creado_el >= @FechaDesde");
            parametros.Add("FechaDesde", filtro.FechaDesde.Value);
        }

        if (filtro.FechaHasta.HasValue)
        {
            condiciones.Add("e.creado_el <= @FechaHasta");
            parametros.Add("FechaHasta", filtro.FechaHasta.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtro.TextoBusqueda))
        {
            condiciones.Add("(e.codigo LIKE @TextoBusqueda OR e.nombre LIKE @TextoBusqueda OR e.descripcion LIKE @TextoBusqueda)");
            parametros.Add("TextoBusqueda", $"%{filtro.TextoBusqueda.Trim()}%");
        }

        var whereSql = condiciones.Count > 0
            ? $"WHERE {string.Join(" AND ", condiciones)}"
            : string.Empty;

        var sql = new StringBuilder();
        sql.AppendLine($"SELECT COUNT(1) FROM ejemplo_recurso e {whereSql};");
        sql.AppendLine(SelectBaseSql);
        if (!string.IsNullOrEmpty(whereSql))
        {
            sql.AppendLine(whereSql);
        }

        sql.AppendLine("ORDER BY e.id DESC");
        sql.AppendLine("LIMIT @Take OFFSET @Skip;");

        parametros.Add("Take", filtro.RegistrosPorPagina);
        parametros.Add("Skip", filtro.Offset);

        logger.LogInformation(
            "Consultando recursos paginados. Pagina {Pagina}, Tamaño {Tamano}",
            filtro.Pagina,
            filtro.RegistrosPorPagina);

        using var connection = dbConnectionFactory.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(
            sql.ToString(),
            parametros,
            cancellationToken: ct));

        var totalRegistros = await multi.ReadFirstAsync<int>();
        var items = (await multi.ReadAsync<EjemploRecurso>()).ToList();

        return PaginadoResult<EjemploRecurso>.Crear(
            items,
            totalRegistros,
            filtro.Pagina,
            filtro.RegistrosPorPagina);
    }
}
