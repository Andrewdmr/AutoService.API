namespace AutoService.API.CustomerManagement.Interfaces.REST.Resources;

public record CustomerResource(
    int Id, 
    string WorkshopId, 
    string FullName, 
    string Dni, 
    string Email, 
    string Phone,
    IEnumerable<VehicleResource> Vehicles);
    
public record VehicleResource(int Id, string Plate, string Brand, string Model, string Year, string Color, string Status, string Image);