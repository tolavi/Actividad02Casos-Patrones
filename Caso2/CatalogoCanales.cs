namespace Caso2;

/// Contexto de selección: guarda las estrategias disponibles y entrega la que
/// corresponde al nombre del canal. Si el canal no existe, lanza un error claro.
public class CatalogoCanales
{
    private readonly Dictionary<string, ICanalNotificacion> canales =
        new(StringComparer.OrdinalIgnoreCase);

    public CatalogoCanales(IEnumerable<ICanalNotificacion> disponibles)
    {
        foreach (var canal in disponibles)
            canales[canal.Nombre] = canal;
    }

    public ICanalNotificacion Obtener(string nombre)
    {
        if (canales.TryGetValue(nombre, out var canal))
            return canal;

        throw new CanalNoSoportadoException(nombre, canales.Keys);
    }
}

public class CanalNoSoportadoException : Exception
{
    public CanalNoSoportadoException(string canal, IEnumerable<string> disponibles)
        : base($"El canal \"{canal}\" no existe. Canales disponibles: {string.Join(", ", disponibles)}.")
    { }
}
