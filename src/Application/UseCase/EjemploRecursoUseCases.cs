using Application.DTOs;
using Application.Mappers;
using Application.Validators;
using Domain.Models;
using Domain.Ports;

namespace Application.UseCase;

/// <summary>
/// Casos de uso del módulo de ejemplo. Un caso de uso por acción del controller.
/// Cada uno recibe el DTO de entrada, valida, delega en el servicio y devuelve DTOs.
/// </summary>
public sealed class AgregarEjemploRecursoUseCase(IEjemploRecursoService service)
{
    public async Task<Result<EjemploRecursoResponseDto>> ExecuteAsync(
        CrearEjemploRecursoDto request,
        CancellationToken ct = default)
    {
        var errores = EjemploRecursoValidator.Validar(request);
        if (errores.Count > 0)
        {
            return Result<EjemploRecursoResponseDto>.Failure(
                "Se encontraron errores de validación.",
                "validation_error",
                errores);
        }

        var result = await service.AgregarAsync(request.Codigo, request.Nombre, request.Descripcion, ct);
        return result.IsSuccess && result.Data is not null
            ? Result<EjemploRecursoResponseDto>.Success(result.Data.ToDto(), result.Message)
            : Result<EjemploRecursoResponseDto>.Failure(result.Message, result.ErrorCode, result.Errors);
    }
}

public sealed class EditarEjemploRecursoUseCase(IEjemploRecursoService service)
{
    public async Task<Result<EjemploRecursoResponseDto>> ExecuteAsync(
        EditarEjemploRecursoDto request,
        CancellationToken ct = default)
    {
        var result = await service.EditarAsync(request.Id, request.Nombre, request.Descripcion, ct);
        return result.IsSuccess && result.Data is not null
            ? Result<EjemploRecursoResponseDto>.Success(result.Data.ToDto(), result.Message)
            : Result<EjemploRecursoResponseDto>.Failure(result.Message, result.ErrorCode, result.Errors);
    }
}

public sealed class CambiarEstadoEjemploRecursoUseCase(IEjemploRecursoService service)
{
    public async Task<Result<EjemploRecursoResponseDto>> ExecuteAsync(
        CambiarEstadoEjemploRecursoDto request,
        CancellationToken ct = default)
    {
        var result = await service.CambiarEstadoAsync(request.Id, request.Activo, ct);
        return result.IsSuccess && result.Data is not null
            ? Result<EjemploRecursoResponseDto>.Success(result.Data.ToDto(), result.Message)
            : Result<EjemploRecursoResponseDto>.Failure(result.Message, result.ErrorCode, result.Errors);
    }
}

public sealed class ObtenerEjemploRecursoUseCase(IEjemploRecursoService service)
{
    public async Task<Result<EjemploRecursoResponseDto>> ExecuteAsync(
        ObtenerEjemploRecursoDto request,
        CancellationToken ct = default)
    {
        var result = await service.ObtenerPorIdAsync(request.Id, ct);
        return result.IsSuccess && result.Data is not null
            ? Result<EjemploRecursoResponseDto>.Success(result.Data.ToDto(), result.Message)
            : Result<EjemploRecursoResponseDto>.Failure(result.Message, result.ErrorCode, result.Errors);
    }
}

public sealed class ListarEjemploRecursoUseCase(IEjemploRecursoService service)
{
    public async Task<Result<PaginadoDto<EjemploRecursoResponseDto>>> ExecuteAsync(
        ListarEjemploRecursoDto request,
        CancellationToken ct = default)
    {
        var errores = EjemploRecursoValidator.Validar(request);
        if (errores.Count > 0)
        {
            return Result<PaginadoDto<EjemploRecursoResponseDto>>.Failure(
                "Se encontraron errores de validación.",
                "validation_error",
                errores);
        }

        var result = await service.ListarPaginadoAsync(request.ToFiltro(), ct);
        return result.IsSuccess && result.Data is not null
            ? Result<PaginadoDto<EjemploRecursoResponseDto>>.Success(
                result.Data.ToPaginadoDto(),
                result.Message)
            : Result<PaginadoDto<EjemploRecursoResponseDto>>.Failure(
                result.Message,
                result.ErrorCode,
                result.Errors);
    }
}
