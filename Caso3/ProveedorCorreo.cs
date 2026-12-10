namespace Caso3;

/// Cambio que debe soportar: nuevo observador agregado sin modificar Producto.
public class ProveedorCorreo : IObservadorStock
{
    private readonly string correo;

    public ProveedorCorreo(string correo) => this.correo = correo;

    public void StockBajo(Producto p)
        => Console.WriteLine($"[Proveedor] Correo a {correo}: enviar {p.Nombre}, quedan {p.Stock}");
}
