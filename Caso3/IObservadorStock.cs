namespace Caso3;

/// Observador: quien quiera enterarse del stock bajo implementa esta interfaz.
public interface IObservadorStock
{
    void StockBajo(Producto producto);
}
