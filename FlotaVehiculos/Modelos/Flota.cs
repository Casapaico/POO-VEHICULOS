namespace FlotaVehiculos.Modelos;

// La clase "Flota" contiene una colección de Vehiculo
// Gracias al polimorfismo, no importa si cada elemento es Automovil o Camion
// Todos responden a MostrarInformacion()
// con su propia versión sobrescrita.
public class Flota
{
    private readonly List<Vehiculo> _vehiculos = [];

    public void Agregar(Vehiculo vehiculo)
    {
        _vehiculos.Add(vehiculo);
    }

    public void MostrarFlota()
    {
        foreach (var vehiculo in _vehiculos)
        {
            vehiculo.MostrarInformacion();
            Console.WriteLine("---------------------");
        }
    }
}