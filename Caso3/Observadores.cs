namespace Caso3;

public class AreaCompras : IObservadorStock
{
    public void StockBajo(Producto p)
        => Console.WriteLine($"[Compras] Pedir reposición de {p.Nombre} (quedan {p.Stock})");
}

public class PanelGerente : IObservadorStock
{
    public void StockBajo(Producto p)
        => Console.WriteLine($"[Panel] Alerta: {p.Nombre} con stock {p.Stock}");
}

public class Bitacora : IObservadorStock
{
    public void StockBajo(Producto p)
        => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} Stock bajo de {p.Nombre}: {p.Stock}");
}
