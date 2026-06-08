namespace AutoService.API.CustomerManagement.Domain.Model.Commands;

public record RegisterVehicleCommand(
    int CustomerId,
    string WorkshopId,
    string Plate,
    string Brand,
    string Model,
    string Year,
    string Color,
    string Image);