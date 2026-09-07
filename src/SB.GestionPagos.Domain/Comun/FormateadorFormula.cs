using System.Globalization;

namespace SB.GestionPagos.Domain.Comun;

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
