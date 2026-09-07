using SB.GestionPagos.Application.Dtos.Autenticacion;

namespace SB.GestionPagos.Application.Contratos.Servicios;

public interface IServicioAutenticacion
{
    Task<RespuestaInicioSesionDto> IniciarSesionAsync(SolicitudInicioSesionDto solicitud, CancellationToken cancelacion = default);
}
