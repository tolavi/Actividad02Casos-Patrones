namespace Caso2;

public class CanalCorreo : ICanalNotificacion
{
    public string Nombre => "correo";

    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor de correo...");
        Console.WriteLine($"Correo a {contacto}: {mensaje}");
    }
}

public class CanalSms : ICanalNotificacion
{
    private const int LargoMaximo = 40;
    public string Nombre => "sms";

    public void Enviar(string contacto, string mensaje)
    {
        string corto = mensaje.Length > LargoMaximo ? mensaje.Substring(0, LargoMaximo) : mensaje;
        Console.WriteLine($"SMS a {contacto}: {corto}");
    }
}

public class CanalWhatsApp : ICanalNotificacion
{
    public string Nombre => "whatsapp";

    public void Enviar(string contacto, string mensaje)
        => Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
}
