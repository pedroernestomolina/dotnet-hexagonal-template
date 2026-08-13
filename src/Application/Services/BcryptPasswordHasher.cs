using Domain.Ports;

namespace Application.Services;

/// <summary>
/// Implementación de <see cref="IPasswordHasher"/> con BCrypt.
/// </summary>
public sealed class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string claveEnTextoPlano)
        => BCrypt.Net.BCrypt.HashPassword(claveEnTextoPlano, WorkFactor);

    public bool Verificar(string claveEnTextoPlano, string hashAlmacenado)
    {
        if (string.IsNullOrWhiteSpace(claveEnTextoPlano) || string.IsNullOrWhiteSpace(hashAlmacenado))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(claveEnTextoPlano, hashAlmacenado);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Hash almacenado con formato inválido: se trata como credencial incorrecta.
            return false;
        }
    }
}
