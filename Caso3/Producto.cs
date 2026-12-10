namespace Caso3;

/// Sujeto observable. Solo conoce la interfaz IObservadorStock,
/// no a las áreas concretas que reciben el aviso.
public class Producto
{
    private readonly List<IObservadorStock> observadores = new();

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Suscribir(IObservadorStock observador)
    {
        if (!observadores.Contains(observador))
            observadores.Add(observador);
    }

    public void Desuscribir(IObservadorStock observador) => observadores.Remove(observador);

    public void Vender(int cantidad)
    {
        Stock -= cantidad;
        Console.WriteLine($"Venta de {cantidad} -> {Nombre}: stock {Stock}");

        if (Stock < StockMinimo)
            Notificar();
    }

    private void Notificar()
    {
        // Se recorre una copia por si un observador se desuscribe durante el aviso.
        foreach (var observador in observadores.ToList())
            observador.StockBajo(this);
    }
}
