namespace Caso1;

public class ModuloVentas
{
    private readonly Configuracion config = Configuracion.Instancia;

    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private readonly Configuracion config = Configuracion.Instancia;

    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private readonly Configuracion config = Configuracion.Instancia;

    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}
