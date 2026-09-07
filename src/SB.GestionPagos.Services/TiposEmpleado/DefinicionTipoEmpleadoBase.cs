using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>
/// Base comun de las definiciones de tipo de empleado: resuelve la creacion de la
/// instancia de dominio y la validacion de los valores recibidos, de modo que cada
/// definicion concreta solo declare sus campos y su asignacion.
/// </summary>
public abstract class DefinicionTipoEmpleadoBase<TEmpleado> : IDefinicionTipoEmpleado
    where TEmpleado : Empleado, new()
{
    public abstract string ClaveTipo { get; }

    public abstract string Nombre { get; }

    public abstract string DescripcionFormula { get; }

    public abstract IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; }

    public Empleado CrearInstancia() => new TEmpleado();

    public void AsignarValores(Empleado empleado, IReadOnlyDictionary<string, decimal> valores)
    {
        TEmpleado empleadoTipado = ConvertirOFallar(empleado);
        var errores = new Dictionary<string, string[]>();

        foreach (CampoTipoEmpleadoDto campo in Campos)
        {
            if (!valores.TryGetValue(campo.Clave, out decimal valor))
            {
                errores[campo.Clave] = new[] { $"El campo '{campo.Etiqueta}' es obligatorio para el tipo {Nombre}." };
                continue;
            }

            if (valor < campo.ValorMinimo)
            {
                errores[campo.Clave] = new[]
                {
                    $"El campo '{campo.Etiqueta}' no puede ser menor que {FormateadorFormula.FormatearNumero(campo.ValorMinimo)}."
                };
                continue;
            }

            if (campo.ValorMaximo.HasValue && valor > campo.ValorMaximo.Value)
            {
                errores[campo.Clave] = new[]
                {
                    $"El campo '{campo.Etiqueta}' no puede ser mayor que {FormateadorFormula.FormatearNumero(campo.ValorMaximo.Value)}."
                };
            }
        }

        if (errores.Count > 0)
        {
            throw new ExcepcionValidacion("Los valores especificos del tipo de empleado no son validos.", errores);
        }

        AsignarValoresTipados(empleadoTipado, valores);
    }

    public IDictionary<string, decimal> ObtenerValores(Empleado empleado) =>
        ObtenerValoresTipados(ConvertirOFallar(empleado));

    protected abstract void AsignarValoresTipados(TEmpleado empleado, IReadOnlyDictionary<string, decimal> valores);

    protected abstract IDictionary<string, decimal> ObtenerValoresTipados(TEmpleado empleado);

    private static TEmpleado ConvertirOFallar(Empleado empleado)
    {
        if (empleado is TEmpleado empleadoTipado)
        {
            return empleadoTipado;
        }

        throw new ExcepcionValidacion(
            $"El empleado recibido no corresponde al tipo {typeof(TEmpleado).Name}.");
    }
}
