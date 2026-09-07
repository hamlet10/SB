using System.Globalization;

namespace SB.GestionPagos.Domain.Comun;

/// <summary>
/// Da formato a los valores que aparecen en el texto explicativo de cada concepto
/// de pago. Se usa cultura invariante para que el desglose sea estable e independiente
/// de la configuracion regional del servidor.
/// </summary>
public static class FormateadorFormula
{
    private const string FORMATO_DECIMAL = "N2";
    private const string SIMBOLO_MONEDA = "RD$";

    public static string FormatearNumero(decimal valor) =>
        valor.ToString(FORMATO_DECIMAL, CultureInfo.InvariantCulture);

    public static string FormatearMoneda(decimal valor) =>
        $"{SIMBOLO_MONEDA} {FormatearNumero(valor)}";

    public static string FormatearPorcentaje(decimal proporcion) =>
        $"{FormatearNumero(proporcion * 100m)} %";
}
