using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Application.Dtos.Empleados;

/// <summary>Criterios de busqueda del listado de empleados (RF-04).</summary>
public class FiltroEmpleadosDto
{
    private int numeroPagina = ConstantesPaginacion.NUMERO_PAGINA_INICIAL;
    private int tamanoPagina = ConstantesPaginacion.TAMANO_PAGINA_POR_DEFECTO;

    /// <summary>Coincidencia parcial sobre primer nombre o apellido paterno.</summary>
    public string? Nombre { get; set; }

    public string? Departamento { get; set; }

    public EstadoEmpleado? Estado { get; set; }

    public string? ClaveTipo { get; set; }

    public int NumeroPagina
    {
        get => numeroPagina;
        set => numeroPagina = value < ConstantesPaginacion.NUMERO_PAGINA_INICIAL
            ? ConstantesPaginacion.NUMERO_PAGINA_INICIAL
            : value;
    }

    public int TamanoPagina
    {
        get => tamanoPagina;
        set => tamanoPagina = value is <= 0 or > ConstantesPaginacion.TAMANO_PAGINA_MAXIMO
            ? ConstantesPaginacion.TAMANO_PAGINA_POR_DEFECTO
            : value;
    }
}
