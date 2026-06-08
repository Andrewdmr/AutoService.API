namespace AutoService.API.CustomerManagement.Domain.Model.Commands;

public record CreateCustomerCommand(
    string WorkshopId, 
    string FullName, 
    string Dni, 
    string Email, 
    string Phone
    );