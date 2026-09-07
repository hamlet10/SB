namespace SB.GestionPagos.Application.Comun;

/// <summary>Nombres de roles y de claims utilizados por el modulo de seguridad.</summary>
public static class ConstantesSeguridad
{
    public const string ROL_ADMINISTRADOR = "Administrador";
    public const string ROL_USUARIO = "Usuario";
    public const string CLAIM_IDENTIFICADOR_USUARIO = "identificadorUsuario";
    public const string CLAIM_NOMBRE_USUARIO = "nombreUsuario";
    public const string CLAIM_NOMBRE_COMPLETO = "nombreCompleto";
}
