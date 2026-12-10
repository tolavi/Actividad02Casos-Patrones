using Caso3;

Console.WriteLine("=== Caso 3: Observer - Stock de la ferretería ===\n");

var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);

var compras = new AreaCompras();
var panel = new PanelGerente();
var bitacora = new Bitacora();
var proveedor = new ProveedorCorreo("ventas@cementosur.com"); // nuevo, sin tocar Producto

cemento.Suscribir(compras);
cemento.Suscribir(panel);
cemento.Suscribir(bitacora);
cemento.Suscribir(proveedor);

cemento.Vender(1);   // queda 11: no hay aviso
cemento.Vender(3);   // queda 8: avisa a los cuatro observadores

Console.WriteLine("\n-- El panel del gerente deja de recibir avisos (en ejecución) --");
cemento.Desuscribir(panel);

cemento.Vender(2);   // queda 6: avisa a todos menos al panel
