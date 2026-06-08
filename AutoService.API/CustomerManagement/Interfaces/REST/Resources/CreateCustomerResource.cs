namespace AutoService.API.CustomerManagement.Interfaces.REST.Resources;

public record CreateCustomerResource(string WorkshopId, string FullName, string Dni, string Email, string Phone);