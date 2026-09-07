using System.Security.Cryptography;
using SB.GestionPagos.Application.Contratos.Seguridad;

namespace SB.GestionPagos.Infrastructure.Seguridad;

/// <summary>
/// Deriva contrasenas con PBKDF2 y SHA-256, usando una sal aleatoria por usuario.
/// La comparacion se hace en tiempo fijo para no filtrar informacion por temporizacion.
/// </summary>
public class ServicioContrasenas : IServicioContrasenas
{
    private const int TAMANO_SAL_EN_BYTES = 16;
    private const int TAMANO_HASH_EN_BYTES = 32;
    private const int CANTIDAD_ITERACIONES = 100000;

    private static readonly HashAlgorithmName ALGORITMO_DERIVACION = HashAlgorithmName.SHA256;

    public (string Hash, string Sal) GenerarHash(string contrasena)
    {
        byte[] sal = RandomNumberGenerator.GetBytes(TAMANO_SAL_EN_BYTES);
        byte[] hash = DerivarClave(contrasena, sal);

        return (Convert.ToBase64String(hash), Convert.ToBase64String(sal));
    }

    public bool VerificarContrasena(string contrasena, string hash, string sal)
    {
        if (string.IsNullOrWhiteSpace(hash) || string.IsNullOrWhiteSpace(sal))
        {
            return false;
        }

        try
        {
            byte[] salDecodificada = Convert.FromBase64String(sal);
            byte[] hashEsperado = Convert.FromBase64String(hash);
            byte[] hashCalculado = DerivarClave(contrasena, salDecodificada);

            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] DerivarClave(string contrasena, byte[] sal) =>
        Rfc2898DeriveBytes.Pbkdf2(
            contrasena,
            sal,
            CANTIDAD_ITERACIONES,
            ALGORITMO_DERIVACION,
            TAMANO_HASH_EN_BYTES);
}
