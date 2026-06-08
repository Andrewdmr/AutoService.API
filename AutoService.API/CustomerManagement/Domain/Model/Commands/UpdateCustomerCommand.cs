namespace AutoService.API.CustomerManagement.Domain.Model.Commands;

public record UpdateCustomerCommand(int Id, string FullName, string Email, string Phone);