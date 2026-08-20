using FlotaVehiculos.Modelos;

namespace FlotaVehiculos;

class Program
{
    static void Main(string[] args)
    {
        // Se crea Automovil, Camion, Flota, agregar y mostrar
        var auto1 = new Automovil("Toyota", "Corolla", 2022, "Gasolina");
        var camion1 = new Camion("Volvo", "AXL3", 2020, 15.5);

        var flota = new Flota();
        flota.Agregar(auto1);
        flota.Agregar(camion1);

        Console.WriteLine("=== Información inicial de la flota ===");
        flota.MostrarFlota();

        // Lista de tipo Vehiculo llamada 'vehiculos'
        List<Vehiculo> vehiculos = new List<Vehiculo>();

        // Agregar Automovil y Camion a la lista 'vehiculos'
        vehiculos.Add(auto1);
        vehiculos.Add(camion1);

        // Menú de opciones
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine();
            Console.WriteLine("===== MENÚ FLOTA DE VEHÍCULOS =====");
            Console.WriteLine("1. Mostrar información de vehículos");
            Console.WriteLine("2. Calcular costo de viaje");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            string? opcion = Console.ReadLine();

            // Realizar la acción seleccionada
            switch (opcion)
            {
                case "1":
                    MostrarVehiculos(vehiculos);
                    break;
                case "2":
                    CalcularCostoViaje(vehiculos);
                    break;
                case "3":
                    salir = true;
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    break;
            }
        }
    }

    static void MostrarVehiculos(List<Vehiculo> vehiculos)
    {
        Console.WriteLine("\n--- Información de vehículos ---");
        foreach (var v in vehiculos)
        {
            v.MostrarInformacion();
            Console.WriteLine("--------------------------");
        }
    }

    // Calcular costo de viaje (elegir vehículo + pedir distancia)
    static void CalcularCostoViaje(List<Vehiculo> vehiculos)
    {
        Console.WriteLine("\n--- Calcular costo de viaje ---");
        for (int i = 0; i < vehiculos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {vehiculos[i].Marca} {vehiculos[i].Modelo}");
        }

        Console.Write("Elija un vehículo (número): ");
        if (!int.TryParse(Console.ReadLine(), out int indice) ||
            indice < 1 || indice > vehiculos.Count)
        {
            Console.WriteLine("Selección inválida.");
            return;
        }

        Console.Write("Ingrese la distancia del viaje (km): ");
        if (!double.TryParse(Console.ReadLine(), out double distancia) || distancia < 0)
        {
            Console.WriteLine("Distancia inválida.");
            return;
        }

        var vehiculoSeleccionado = vehiculos[indice - 1];

        // El costo depende del TIPO REAL del objeto en tiempo de ejecución
        double costo = vehiculoSeleccionado switch
        {
            Automovil => distancia * 0.5,
            Camion camion => distancia * 1.2 + (camion.CapacidadCarga * 2),
            _ => distancia * 0.3
        };

        Console.WriteLine($"Costo estimado del viaje: S/ {costo:F2}");
    }
}