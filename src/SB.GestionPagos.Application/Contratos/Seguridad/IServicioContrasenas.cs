namespace SB.GestionPagos.Application.Contratos.Seguridad;

public interface IServicioContrasenas
{
    (string Hash, string Sal) GenerarHash(string contrasena);

    bool VerificarContrasena(string contrasena, string hash, string sal);
}
