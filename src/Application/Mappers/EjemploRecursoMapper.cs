using Application.DTOs;
using Domain.Entities;
using Domain.Models;

namespace Application.Mappers;

/// <summary>
/// Mapeo manual entidad -> DTO. Se prefiere mapeo explícito sobre librerías de mapeo
/// para mantener el control del contrato expuesto al frontend.
/// </summary>
public static class EjemploRecursoMapper
{
    public static EjemploRecursoResponseDto ToDto(this EjemploRecurso entidad)
    {
        return new EjemploRecursoResponseDto
        {
            Id = entidad.Id,
            Codigo = entidad.Codigo,
            Nombre = entidad.Nombre,
            Descripcion = entidad.Descripcion,
            Activo = entidad.Activo,
            CreadoEl = entidad.CreadoEl,
            ActualizadoEl = entidad.ActualizadoEl
        };
    }

    public static EjemploRecursoFiltro ToFiltro(this ListarEjemploRecursoDto request)
    {
        return new EjemploRecursoFiltro
        {
            Pagina = request.Pagina,
            RegistrosPorPagina = request.RegistrosPorPagina,
            TextoBusqueda = request.TextoBusqueda,
            Activo = request.Activo,
            FechaDesde = request.FechaDesde,
            FechaHasta = request.FechaHasta
        };
    }

    public static PaginadoDto<EjemploRecursoResponseDto> ToPaginadoDto(
        this PaginadoResult<EjemploRecurso> resultado)
        => PaginadoDto<EjemploRecursoResponseDto>.Desde(resultado, item => item.ToDto());
}
