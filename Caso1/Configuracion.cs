namespace Caso1;

/// Patrón Singleton: existe una sola instancia de la configuración
/// y un único punto de acceso global a ella (Configuracion.Instancia).
public sealed class Configuracion
{
    // Lazy<T> garantiza creación diferida y segura ante varios hilos.
    private static readonly Lazy<Configuracion> instancia =
        new(() => new Configuracion());

    public static Configuracion Instancia => instancia.Value;

    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    // Constructor privado: nadie fuera de la clase puede hacer "new Configuracion()".
    private Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}
