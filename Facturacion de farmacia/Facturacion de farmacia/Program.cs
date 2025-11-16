using Facturacion_de_farmacia;


List<Cliente> clientes = new List<Cliente>();
bool continuar = true;
Console.WriteLine("FARMACIA");
while (continuar)
{
    Console.WriteLine("Menu principal");
    Console.WriteLine("1.Agregar un cliente");
    Console.WriteLine("2.Agregar un medicamento");
    Console.WriteLine("Mostrar factura");
    Console.WriteLine("5.Salir");
    Console.WriteLine("Seleccione una opcion");
    int opcion=int.Parse(Console.ReadLine());
    
    if( opcion == 1)
    {
       Console.WriteLine("Nuevo Cliente");
       
        Console.WriteLine("Nombre del cliente");
        string nombre= Console.ReadLine();
       
        Console.WriteLine("ID");
        int identificacion=int.Parse(Console.ReadLine());
      
        Console.WriteLine("Direccion");
        string direccion = Console.ReadLine();
      
        Console.WriteLine("Telefono");
        int telefono = int.Parse(Console.ReadLine());
       
        Console.WriteLine("Efectivo");
        double dinero= double.Parse(Console.ReadLine());

    }if (opcion == 2)

        Console.WriteLine(" INFORMACION DE MEDICAMENTOS ");

    Console.WriteLine(" Nombre del medicamento");
    string nombremedicamento = Console.ReadLine();

    Console.WriteLine("Tipo de medicamento");
    string tipo= Console.ReadLine();

    Console.WriteLine("Precio");
    double precio = double.Parse(Console.ReadLine());

    Console.WriteLine("Stock disponible: ");
    int stock = int.Parse(Console.ReadLine());

    Console.WriteLine("Fecha de vencimiento: ");
    String fechadevencimientos=Console.ReadLine();

    if (opcion == 3)
    {
        Console.WriteLine("MOSTRAR FACTURA");
        Console.WriteLine("numero de factura");
        int numerofactura = int.Parse(Console.ReadLine());

        Console.WriteLine("Fecha");
        DateTime fecha = DateTime.Parse(Console.ReadLine());

        Console.WriteLine("Exento");
        double exento = double.Parse(Console.ReadLine());

        Console.WriteLine("Gravado");
        double gravado = double.Parse(Console.ReadLine());
    }

    {
        
    }
}

Console.WriteLine();

Cliente cliente1 = new Cliente("Angela Rodriguez", 14012005, "El Paraiso de Copan", 88521897, 1000);
Medicamento medicamento1 = new Medicamento("Tetracyn", "tetraciclina",100, 8,new DateTime(2027,12,10) );

cliente1.MostrarCliente();
medicamento1.MostrarMedicamento();
Factura factura1 = new Factura(10,new DateTime(10/10/25), 45, 1.15, 0.15 );
factura1.MostrarFactura();
Console.WriteLine("Preciona cualquier tecla...");
Console.ReadKey();
