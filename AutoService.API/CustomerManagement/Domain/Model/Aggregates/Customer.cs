using AutoService.API.CustomerManagement.Domain.Model.Entities;

namespace AutoService.API.CustomerManagement.Domain.Model.Aggregates;

public class Customer
{
    public int Id { get; private set; }
    public string WorkshopId { get; private set; } // Identificador del taller dueño del cliente
    public string FullName { get; private set; }
    public string Dni { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    
    // Un cliente tiene muchos vehículos (Relación de Agregado)
    private readonly List<Vehicle> _vehicles = new();
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.AsReadOnly();

    // Constructor requerido por Entity Framework
    protected Customer() { }

    // Constructor de Negocio (Equivalente al "Create" o Registro)
    public Customer(string workshopId, string fullName, string dni, string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("El nombre es requerido.");
        if (dni.Length != 8) throw new ArgumentException("El DNI peruano debe tener 8 dígitos.");

        WorkshopId = workshopId;
        FullName = fullName;
        Dni = dni;
        Email = email;
        Phone = phone;
    }

    // Comportamiento de negocio: Agregar un vehículo a este cliente
    public void RegisterVehicle(string plate, string brand, string model, string year, string color, string image)
    {
        // Regla: No duplicar placas en el mismo cliente
        if (_vehicles.Any(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Este vehículo ya está registrado para este cliente.");

        var vehicle = new Vehicle(Id, WorkshopId, plate, brand, model, year, color, image);
        _vehicles.Add(vehicle);
    }
    
    // Comportamiento para actualizar datos de contacto
    public void UpdateContactInfo(string fullName, string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("El nombre no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("El email no puede estar vacío.");

        FullName = fullName;
        Email = email;
        Phone = phone;
    }
    
    

}