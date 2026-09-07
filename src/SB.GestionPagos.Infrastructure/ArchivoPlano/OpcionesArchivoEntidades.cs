namespace SB.GestionPagos.Infrastructure.ArchivoPlano;

/// <summary>
/// Configuracion del almacen de texto plano del mantenimiento de entidades
/// gubernamentales. La ruta se resuelve dentro del propio proyecto (RF-07).
/// </summary>
public class OpcionesArchivoEntidades
{
    public const string NOMBRE_SECCION = "AlmacenEntidadesGubernamentales";

    /// <summary>Ruta relativa al directorio de ejecucion donde reside el archivo.</summary>
    public string RutaArchivo { get; set; } = Path.Combine("Data", "entidades-gubernamentales.json");
}
