using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Services.Mapeadores;

/// <summary>Traduce entidades de dominio a los objetos de transferencia de la API.</summary>
public static class MapeadorEmpleados
{
    public static EmpleadoDto ConvertirADto(Empleado empleado, IDefinicionTipoEmpleado definicion)
    {
        DetallePagoSemanal detallePago = empleado.CalcularPagoSemanal();

        return new EmpleadoDto
        {
            Id = empleado.Id,
            ClaveTipo = empleado.ClaveTipo,
            NombreTipo = empleado.NombreTipo,
            PrimerNombre = empleado.PrimerNombre,
            ApellidoPaterno = empleado.ApellidoPaterno,
            NombreCompleto = empleado.ObtenerNombreCompleto(),
            NumeroSeguroSocial = empleado.NumeroSeguroSocial,
            Departamento = empleado.Departamento,
            Estado = empleado.Estado,
            ValoresEspecificos = definicion.ObtenerValores(empleado),
            PagoSemanal = detallePago.Total,
            ConceptosPago = ConvertirConceptos(detallePago),
            FechaCreacion = empleado.FechaCreacion,
            FechaActualizacion = empleado.FechaActualizacion
        };
    }

    public static IReadOnlyList<ConceptoPagoDto> ConvertirConceptos(DetallePagoSemanal detallePago) =>
        detallePago.Conceptos
            .Select(concepto => new ConceptoPagoDto
            {
                Descripcion = concepto.Descripcion,
                Formula = concepto.Formula,
                Monto = concepto.Monto
            })
            .ToList();
}
