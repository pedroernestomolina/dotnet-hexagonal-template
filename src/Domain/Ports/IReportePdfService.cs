using Domain.Models;

namespace Domain.Ports;

/// <summary>
/// Puerto de generación de PDF. La implementación por defecto usa QuestPDF.
/// Trabaja sobre <see cref="ReporteTabular"/> para no acoplar el dominio a la librería.
/// </summary>
public interface IReportePdfService
{
    Task<ArchivoGenerado> GenerarReporteTabularAsync(
        ReporteTabular reporte,
        CancellationToken ct = default);
}
