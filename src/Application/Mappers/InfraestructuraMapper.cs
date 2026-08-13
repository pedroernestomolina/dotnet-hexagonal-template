using Application.DTOs;
using Domain.Models;

namespace Application.Mappers;

public static class InfraestructuraMapper
{
    public static ArchivoGeneradoDto ToDto(this ArchivoGenerado archivo)
    {
        return new ArchivoGeneradoDto
        {
            NombreArchivo = archivo.NombreArchivo,
            MimeType = archivo.MimeType,
            Base64 = archivo.Base64,
            TamanoBytes = archivo.TamanoBytes
        };
    }

    public static ImagenAlmacenadaDto ToDto(this ImagenAlmacenada imagen)
    {
        return new ImagenAlmacenadaDto
        {
            NombreArchivo = imagen.NombreArchivo,
            RutaRelativa = imagen.RutaRelativa,
            UrlPublica = imagen.UrlPublica,
            MimeType = imagen.MimeType,
            TamanoBytes = imagen.TamanoBytes
        };
    }
}
