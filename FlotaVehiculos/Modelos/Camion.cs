namespace FlotaVehiculos.Modelos;

// Camion hereda de Vehiculo
public class Camion : Vehiculo
{
    public double CapacidadCarga { get; }

    public Camion(string marca, string modelo, int ano, double capacidadCarga)
        : base(marca, modelo, ano)
    {
        CapacidadCarga = capacidadCarga;
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Capacidad de carga: {CapacidadCarga} toneladas");
    }
}