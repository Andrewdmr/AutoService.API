namespace AutoService.API.CustomerManagement.Interfaces.REST.Resources;

public record RegisterVehicleResource(
    string WorkshopId,
    string Plate,
    string Brand,
    string Model,
    string Year,
    string Color,
    string Image);