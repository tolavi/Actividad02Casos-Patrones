namespace Caso2;

/// Estrategia: cada canal sabe cómo enviar un mensaje.
public interface ICanalNotificacion
{
    string Nombre { get; }
    void Enviar(string contacto, string mensaje);
}
