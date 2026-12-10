namespace Caso2;

/// Ya no contiene if por canal ni "new" de canales concretos:
/// solo arma el mensaje y delega el envío en la estrategia elegida.
public class ServicioCitas
{
    private readonly CatalogoCanales catalogo;

    public ServicioCitas(CatalogoCanales catalogo) => this.catalogo = catalogo;

    public void ConfirmarCita(string paciente, string contacto, string canal)
        => Notificar(canal, contacto, $"Estimado/a {paciente}, su cita fue confirmada.");

    public void CancelarCita(string paciente, string contacto, string canal)
        => Notificar(canal, contacto, $"Estimado/a {paciente}, su cita fue cancelada.");

    private void Notificar(string canal, string contacto, string mensaje)
        => catalogo.Obtener(canal).Enviar(contacto, mensaje);
}
