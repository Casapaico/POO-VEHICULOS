namespace FlotaVehiculos.Modelos;

// Automovil hereda de Vehiculo
public class Automovil : Vehiculo
{
    public string Combustible { get; }

    // Constructor: Lo heredado + lo propio de Automovil
    public Automovil(string marca, string modelo, int ano, string combustible)
        : base(marca, modelo, ano)
    {
        Combustible = combustible;
    }

    // Se sobrescribe el comportamiento del método virtual de Vehiculo y reutiliza la lógica de la clase padre 
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Combustible: {Combustible}");
    }
}