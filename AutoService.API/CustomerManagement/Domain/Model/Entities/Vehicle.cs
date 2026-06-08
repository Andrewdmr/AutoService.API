namespace AutoService.API.CustomerManagement.Domain.Model.Entities;

public class Vehicle
{
    public int Id { get; private set; }
    public int CustomerId { get; private set; } // Llave foránea interna del agregado
    public string WorkshopId { get; private set; }
    public string Plate { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public string Year { get; private set; }
    public string Color { get; private set; }
    public string Status { get; private set; } // "En Taller", "Listo", etc.
    public string Image { get; private set; }

    protected Vehicle() { }

    internal Vehicle(int customerId, string workshopId, string plate, string brand, string model, string year, string color, string image)
    {
        CustomerId = customerId;
        WorkshopId = workshopId;
        Plate = plate;
        Brand = brand;
        Model = model;
        Year = year;
        Color = color;
        Image = image;
        Status = "En Taller"; // Estado inicial por defecto del negocio
    }

    // Acción específica de negocio en lugar de un "Update" genérico
    public void MarkAsReady()
    {
        Status = "Listo";
    }
}