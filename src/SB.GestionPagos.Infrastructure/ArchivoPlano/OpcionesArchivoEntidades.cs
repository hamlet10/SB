namespace SB.GestionPagos.Infrastructure.ArchivoPlano;

public class OpcionesArchivoEntidades
{
    public const string NOMBRE_SECCION = "AlmacenEntidadesGubernamentales";

    public string RutaArchivo { get; set; } = Path.Combine("Data", "entidades-gubernamentales.json");
}
