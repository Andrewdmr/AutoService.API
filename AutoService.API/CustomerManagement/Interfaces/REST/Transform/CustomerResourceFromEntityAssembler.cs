using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Interfaces.REST.Resources;

namespace AutoService.API.CustomerManagement.Interfaces.REST.Transform;

public static class CustomerResourceFromEntityAssembler
{
    public static CustomerResource ToResourceFromEntity(Customer entity)
    {
        var vehicleResources = entity.Vehicles?.Select(v => new VehicleResource(
            v.Id, v.Plate, v.Brand, v.Model, v.Year, v.Color, v.Status, v.Image
        )) ?? Array.Empty<VehicleResource>();

        return new CustomerResource(
            entity.Id, 
            entity.WorkshopId, 
            entity.FullName, 
            entity.Dni, 
            entity.Email, 
            entity.Phone,
            vehicleResources
        );
    }
}