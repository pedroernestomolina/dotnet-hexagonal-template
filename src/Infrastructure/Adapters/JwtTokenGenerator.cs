using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Domain.Exceptions;
using Domain.Models;
using Domain.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Adapters;

/// <summary>
/// Emisión de tokens JWT firmados con HMAC-SHA256.
///
/// Configuración requerida (appsettings o variables Jwt__*):
///   Jwt:Key (mínimo 32 caracteres), Jwt:Issuer, Jwt:Audience, Jwt:ExpireMinutes
/// </summary>
public sealed class JwtTokenGenerator(IConfiguration configuration) : IJwtTokenGenerator
{
    private const int ExpiracionMinutosDefecto = 120;

    public TokenGenerado Generar(
        IReadOnlyDictionary<string, string> claims,
        TimeSpan? duracion = null)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new ConfiguracionFaltanteException("Jwt:Key");
        var issuer = configuration["Jwt:Issuer"]
            ?? throw new ConfiguracionFaltanteException("Jwt:Issuer");
        var audience = configuration["Jwt:Audience"]
            ?? throw new ConfiguracionFaltanteException("Jwt:Audience");

        var minutos = int.TryParse(configuration["Jwt:ExpireMinutes"], out var minutosConfigurados)
            && minutosConfigurados > 0
                ? minutosConfigurados
                : ExpiracionMinutosDefecto;

        var expiraEnUtc = DateTime.UtcNow.Add(duracion ?? TimeSpan.FromMinutes(minutos));

        var listaClaims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        listaClaims.AddRange(claims.Select(claim => new Claim(claim.Key, claim.Value)));

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: listaClaims,
            notBefore: DateTime.UtcNow,
            expires: expiraEnUtc,
            signingCredentials: credenciales);

        return new TokenGenerado
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEnUtc = expiraEnUtc
        };
    }

    private static class JwtRegisteredClaimNames
    {
        public const string Jti = "jti";
    }
}
