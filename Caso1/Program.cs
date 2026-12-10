using Caso1;

Console.WriteLine("=== Caso 1: Singleton - Configuración de la farmacia ===");

var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

Console.WriteLine("\n-- Antes del cambio --");
Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

administracion.CambiarImpuesto(0.15m);

Console.WriteLine("\n-- Después de que administración cambia el impuesto a 15 % --");
Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

Console.WriteLine("\n-- Verificación --");
Console.WriteLine($"¿Todos los módulos usan la misma instancia? " +
    $"{ReferenceEquals(Configuracion.Instancia, Configuracion.Instancia)}");
