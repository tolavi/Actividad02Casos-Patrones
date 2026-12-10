namespace Caso2;

/// Cambio que debe soportar: canal nuevo agregado como una clase nueva.
/// No se modificó ConfirmarCita ni CancelarCita.
public class CanalTelegram : ICanalNotificacion
{
    public string Nombre => "telegram";

    public void Enviar(string contacto, string mensaje)
        => Console.WriteLine($"Telegram a @{contacto}: {mensaje}");
}
