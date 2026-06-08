public class SimuladorTarifa
{
    public static void Main(String[] args)
    {
        Console.WriteLine("------------------------------------------------");
        Console.WriteLine("----------INDRIVE SIMULADOR DE TARIFA-----------");
        Console.WriteLine("------------------------------------------------");
        // ENTRADA DE DATOS
        Console.WriteLine("Nombre del pasajero: ");
        string nombre = Console.ReadLine();

        Console.WriteLine("Ingrese distancia del viaje: ");
        double distancia = double.Parse(Console.ReadLine());

        Console.WriteLine("Hora de salida (0 hrs - 23 hrs): ");
        int hora = int.Parse(Console.ReadLine());

        Console.WriteLine("\nTipo de vehiculo: ");
        Console.WriteLine("1. Economico");
        Console.WriteLine("2. Confort");
        Console.WriteLine("3. Premium");
        Console.WriteLine("4. Moto");
        Console.WriteLine("Ingrese la opción: ");
        int tipo_vehiculo = int.Parse(Console.ReadLine());
        // PROCESO

        // SALIDA
    }
}