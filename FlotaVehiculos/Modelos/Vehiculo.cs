namespace FlotaVehiculos.Modelos;

// Clase base
public class Vehiculo
{
    public string Marca { get; }
    public string Modelo { get; }
    public int Ano { get; }

    // Constructor
    public Vehiculo(string marca, string modelo, int ano)
    {
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
    }

    // polimorfismo
    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"Marca: {Marca} | Modelo: {Modelo} | Año: {Ano}");
    }
}