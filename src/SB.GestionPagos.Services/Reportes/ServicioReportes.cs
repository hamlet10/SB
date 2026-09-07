using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Application.Dtos.Reportes;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.ObjetosValor;
using SB.GestionPagos.Services.Mapeadores;

namespace SB.GestionPagos.Services.Reportes;

/// <summary>
/// Genera el reporte semanal de pagos con el desglose del calculo de cada
/// empleado segun su tipo de contrato (RF-06).
/// </summary>
public class ServicioReportes : IServicioReportes
{
    private const int CANTIDAD_DIAS_SEMANA = 7;
    private const string FORMATO_FECHA_ARCHIVO = "yyyy-MM-dd";
    private const string PREFIJO_NOMBRE_ARCHIVO = "reporte-semanal-pagos-";
    private const string EXTENSION_ARCHIVO = ".csv";
    private const char SEPARADOR_COLUMNAS = ';';
    private const string FORMATO_MONTO_EXPORTACION = "0.00";

    private readonly IRepositorioEmpleados repositorioEmpleados;
    private readonly IRegistroTiposEmpleado registroTiposEmpleado;
    private readonly IProveedorFechaHora proveedorFechaHora;
    private readonly ILogger<ServicioReportes> registrador;

    public ServicioReportes(
        IRepositorioEmpleados repositorioEmpleados,
        IRegistroTiposEmpleado registroTiposEmpleado,
        IProveedorFechaHora proveedorFechaHora,
        ILogger<ServicioReportes> registrador)
    {
        this.repositorioEmpleados = repositorioEmpleados;
        this.registroTiposEmpleado = registroTiposEmpleado;
        this.proveedorFechaHora = proveedorFechaHora;
        this.registrador = registrador;
    }

    public async Task<ReporteSemanalDto> GenerarReporteSemanalAsync(
        FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion = default)
    {
        DateTime fechaReferencia = filtro.FechaReferencia ?? proveedorFechaHora.AhoraUtc;
        DateTime fechaInicioSemana = ObtenerLunesDeLaSemana(fechaReferencia);
        DateTime fechaFinSemana = fechaInicioSemana.AddDays(CANTIDAD_DIAS_SEMANA - 1);

        IReadOnlyList<Empleado> empleados = await repositorioEmpleados.ListarParaReporteAsync(
            filtro.Departamento,
            filtro.Estado,
            filtro.ClaveTipo,
            cancelacion);

        var lineas = new List<LineaReporteSemanalDto>(empleados.Count);

        foreach (Empleado empleado in empleados)
        {
            DetallePagoSemanal detallePago = empleado.CalcularPagoSemanal();

            lineas.Add(new LineaReporteSemanalDto
            {
                IdentificadorEmpleado = empleado.Id,
                NombreCompleto = empleado.ObtenerNombreCompleto(),
                NumeroSeguroSocial = empleado.NumeroSeguroSocial,
                Departamento = empleado.Departamento,
                ClaveTipo = empleado.ClaveTipo,
                NombreTipo = empleado.NombreTipo,
                ConceptosPago = MapeadorEmpleados.ConvertirConceptos(detallePago),
                PagoSemanal = detallePago.Total
            });
        }

        List<ResumenTipoEmpleadoDto> resumenPorTipo = lineas
            .GroupBy(linea => new { linea.ClaveTipo, linea.NombreTipo })
            .Select(grupo => new ResumenTipoEmpleadoDto
            {
                ClaveTipo = grupo.Key.ClaveTipo,
                NombreTipo = grupo.Key.NombreTipo,
                CantidadEmpleados = grupo.Count(),
                TotalPagado = grupo.Sum(linea => linea.PagoSemanal)
            })
            .OrderBy(resumen => resumen.NombreTipo, StringComparer.Ordinal)
            .ToList();

        registrador.LogInformation(
            "Reporte semanal generado. Semana={FechaInicio} a {FechaFin} Empleados={Cantidad}",
            fechaInicioSemana,
            fechaFinSemana,
            lineas.Count);

        return new ReporteSemanalDto
        {
            FechaInicioSemana = fechaInicioSemana,
            FechaFinSemana = fechaFinSemana,
            FechaGeneracion = proveedorFechaHora.AhoraUtc,
            CantidadEmpleados = lineas.Count,
            TotalGeneral = Math.Round(
                lineas.Sum(linea => linea.PagoSemanal),
                ConstantesCalculoPago.DECIMALES_MONTO_MONETARIO,
                MidpointRounding.AwayFromZero),
            ResumenPorTipo = resumenPorTipo,
            Lineas = lineas
        };
    }

    public async Task<(string NombreArchivo, byte[] Contenido)> ExportarReporteSemanalAsync(
        FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion = default)
    {
        ReporteSemanalDto reporte = await GenerarReporteSemanalAsync(filtro, cancelacion);

        var contenido = new StringBuilder();
        contenido.AppendLine(string.Join(
            SEPARADOR_COLUMNAS,
            "Identificador",
            "Empleado",
            "Numero de seguro social",
            "Departamento",
            "Tipo de contrato",
            "Concepto",
            "Detalle del calculo",
            "Monto del concepto",
            "Pago semanal"));

        foreach (LineaReporteSemanalDto linea in reporte.Lineas)
        {
            foreach (ConceptoPagoDto concepto in linea.ConceptosPago)
            {
                contenido.AppendLine(string.Join(
                    SEPARADOR_COLUMNAS,
                    linea.IdentificadorEmpleado.ToString(CultureInfo.InvariantCulture),
                    EscaparColumna(linea.NombreCompleto),
                    EscaparColumna(linea.NumeroSeguroSocial),
                    EscaparColumna(linea.Departamento),
                    EscaparColumna(linea.NombreTipo),
                    EscaparColumna(concepto.Descripcion),
                    EscaparColumna(concepto.Formula),
                    FormatearMontoExportacion(concepto.Monto),
                    FormatearMontoExportacion(linea.PagoSemanal)));
            }
        }

        contenido.AppendLine();
        contenido.AppendLine(string.Join(
            SEPARADOR_COLUMNAS,
            "Total general",
            FormatearMontoExportacion(reporte.TotalGeneral)));

        string nombreArchivo = string.Concat(
            PREFIJO_NOMBRE_ARCHIVO,
            reporte.FechaInicioSemana.ToString(FORMATO_FECHA_ARCHIVO, CultureInfo.InvariantCulture),
            EXTENSION_ARCHIVO);

        registrador.LogInformation("Reporte semanal exportado. Archivo={NombreArchivo}", nombreArchivo);

        return (nombreArchivo, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetBytes(contenido.ToString()));
    }

    /// <summary>
    /// Devuelve el lunes de la semana a la que pertenece la fecha indicada.
    /// El resultado se marca como fecha sin zona horaria porque representa un dia
    /// del calendario, no un instante: asi el cliente lo muestra tal cual, sin
    /// desplazarlo un dia al convertirlo a la hora local.
    /// </summary>
    private static DateTime ObtenerLunesDeLaSemana(DateTime fecha)
    {
        int diferenciaDias = ((int)fecha.DayOfWeek + (CANTIDAD_DIAS_SEMANA - (int)DayOfWeek.Monday)) % CANTIDAD_DIAS_SEMANA;
        return DateTime.SpecifyKind(fecha.Date.AddDays(-diferenciaDias), DateTimeKind.Unspecified);
    }

    /// <summary>Los montos se exportan en formato invariante para que cualquier hoja de calculo los interprete como numero.</summary>
    private static string FormatearMontoExportacion(decimal monto) =>
        monto.ToString(FORMATO_MONTO_EXPORTACION, CultureInfo.InvariantCulture);

    private static string EscaparColumna(string valor) =>
        valor.Replace(SEPARADOR_COLUMNAS.ToString(), " ").Replace(Environment.NewLine, " ");
}
