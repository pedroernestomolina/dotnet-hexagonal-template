using Domain.Models;
using Domain.Ports;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infrastructure.Adapters;

/// <summary>
/// Generador de reportes PDF con QuestPDF.
/// Recibe un <see cref="ReporteTabular"/> genérico, por lo que sirve para cualquier
/// reporte tabular sin modificar esta clase.
///
/// Nota: la licencia Community de QuestPDF se configura una sola vez en Program.cs.
/// </summary>
public sealed class QuestPdfReportePdfService : IReportePdfService
{
    public Task<ArchivoGenerado> GenerarReporteTabularAsync(
        ReporteTabular reporte,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var stream = new MemoryStream();

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.DefaultTextStyle(text => text.FontSize(10));

                page.Header().Element(header => ComponerEncabezado(header, reporte));
                page.Content().Element(content => ComponerContenido(content, reporte));
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span(reporte.PieDePagina ?? string.Empty);
                    text.Span("  |  Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf(stream);

        var nombreArchivo = $"{NormalizarNombre(reporte.Titulo)}-{DateTime.Now:yyyyMMddHHmmss}.pdf";
        return Task.FromResult(ArchivoGenerado.Desde(stream.ToArray(), nombreArchivo, "application/pdf"));
    }

    private static void ComponerEncabezado(IContainer container, ReporteTabular reporte)
    {
        container.Column(column =>
        {
            column.Spacing(6);
            column.Item().Text(reporte.Titulo)
                .FontSize(20)
                .SemiBold()
                .FontColor(Colors.Blue.Darken2);

            if (!string.IsNullOrWhiteSpace(reporte.Subtitulo))
            {
                column.Item().Text(reporte.Subtitulo).FontSize(11).FontColor(Colors.Grey.Darken1);
            }

            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
        });
    }

    private static void ComponerContenido(IContainer container, ReporteTabular reporte)
    {
        container.PaddingVertical(10).Column(column =>
        {
            column.Spacing(14);

            if (reporte.Encabezados.Count == 0)
            {
                column.Item().Text("Sin columnas definidas para el reporte.");
                return;
            }

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var _ in reporte.Encabezados)
                    {
                        columns.RelativeColumn();
                    }
                });

                table.Header(header =>
                {
                    foreach (var encabezado in reporte.Encabezados)
                    {
                        header.Cell().Element(EstiloCeldaEncabezado).Text(encabezado).SemiBold();
                    }
                });

                foreach (var fila in reporte.Filas)
                {
                    for (var i = 0; i < reporte.Encabezados.Count; i++)
                    {
                        var valor = i < fila.Count ? fila[i] : string.Empty;
                        table.Cell().Element(EstiloCeldaCuerpo).Text(valor);
                    }
                }
            });

            if (reporte.Totales.Count > 0)
            {
                column.Item().AlignRight().Column(totales =>
                {
                    totales.Spacing(2);
                    foreach (var total in reporte.Totales)
                    {
                        totales.Item().Text($"{total.Key}: {total.Value}").SemiBold();
                    }
                });
            }
        });
    }

    private static IContainer EstiloCeldaEncabezado(IContainer container)
        => container
            .Background(Colors.Grey.Lighten3)
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Medium)
            .PaddingVertical(5)
            .PaddingHorizontal(4);

    private static IContainer EstiloCeldaCuerpo(IContainer container)
        => container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .PaddingVertical(4)
            .PaddingHorizontal(4);

    private static string NormalizarNombre(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            return "reporte";
        }

        var caracteres = titulo
            .Trim()
            .ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-')
            .ToArray();

        return new string(caracteres).Trim('-');
    }
}
