using System.Data;

namespace Domain.Ports;

/// <summary>
/// Fábrica de conexiones de base de datos. La implementación concreta vive en
/// Infrastructure/Factory/MySqlConnectionFactory.cs.
/// </summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
