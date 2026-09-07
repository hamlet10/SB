namespace SB.GestionPagos.Application.Contratos.Seguridad;

/// <summary>Derivacion y verificacion de contrasenas. Nunca se almacena la contrasena en claro.</summary>
public interface IServicioContrasenas
{
    (string Hash, string Sal) GenerarHash(string contrasena);

    bool VerificarContrasena(string contrasena, string hash, string sal);
}
