namespace Domain.Ports;

/// <summary>
/// Puerto de hashing de contraseñas. Implementación por defecto con BCrypt
/// en Application/Services/BcryptPasswordHasher.cs.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string claveEnTextoPlano);

    bool Verificar(string claveEnTextoPlano, string hashAlmacenado);
}
