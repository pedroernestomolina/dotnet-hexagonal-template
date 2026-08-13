using System.Data;
using Domain.Exceptions;
using Domain.Ports;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace Infrastructure.Factory;

/// <summary>
/// Fábrica de conexiones MySQL. Se registra como Singleton porque no mantiene estado:
/// cada llamada devuelve una conexión nueva que el llamador debe liberar con using.
///
/// La cadena de conexión se resuelve desde ConnectionStrings:DefaultConnection y puede
/// sobrescribirse por variable de entorno ConnectionStrings__DefaultConnection.
/// </summary>
public sealed class MySqlConnectionFactory : IDbConnectionFactory
{
    public const string NombreConexion = "DefaultConnection";

    private readonly string _connectionString;

    public MySqlConnectionFactory(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(NombreConexion);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ConfiguracionFaltanteException($"ConnectionStrings:{NombreConexion}");
        }

        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
}
