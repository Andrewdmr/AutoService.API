using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Domain.Model.Queries;

namespace AutoService.API.CustomerManagement.Application.Internal.QueryServices;

public interface ICustomerQueryService
{
    Task<Customer?> HandleAsync(GetCustomerByIdQuery query);
    Task<IEnumerable<Customer>> HandleAsync(GetAllCustomersByWorkshopIdQuery query);
}