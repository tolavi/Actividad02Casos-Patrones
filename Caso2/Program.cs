using Caso2;

Console.WriteLine("=== Caso 2: Strategy - Avisos del consultorio ===\n");

// Raíz de composición: el único lugar donde se crean los canales concretos.
var catalogo = new CatalogoCanales(new ICanalNotificacion[]
{
    new CanalCorreo(),
    new CanalSms(),
    new CanalWhatsApp(),
    new CanalTelegram()   // <- cambio que debe soportar: una línea aquí
});

var servicio = new ServicioCitas(catalogo);
servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

Console.WriteLine("\n-- Canal inexistente --");
try
{
    servicio.ConfirmarCita("Rosa Méndez", "rosa_m", "fax");
}
catch (CanalNoSoportadoException ex)
{
    Console.WriteLine($"ERROR: {ex.Message}");
}
