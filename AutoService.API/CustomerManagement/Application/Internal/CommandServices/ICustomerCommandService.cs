using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Domain.Model.Commands;

namespace AutoService.API.CustomerManagement.Application.Internal.CommandServices;

public interface ICustomerCommandService
{
    Task<Customer?> HandleAsync(CreateCustomerCommand command);
    Task<Customer?> HandleAsync(RegisterVehicleCommand command);
    
    Task<Customer?> HandleAsync(UpdateCustomerCommand command);
    Task HandleAsync(DeleteCustomerCommand command);
    
}