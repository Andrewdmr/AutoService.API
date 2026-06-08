using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Domain.Model.Queries;
using AutoService.API.CustomerManagement.Domain.Repositories;

namespace AutoService.API.CustomerManagement.Application.Internal.QueryServices;

public class CustomerQueryService : ICustomerQueryService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerQueryService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<Customer?> HandleAsync(GetCustomerByIdQuery query)
    {
        return await _customerRepository.GetByIdAsync(query.Id);
    }

    public async Task<IEnumerable<Customer>> HandleAsync(GetAllCustomersByWorkshopIdQuery query)
    {
        return await _customerRepository.GetByWorkshopIdAsync(query.WorkshopId);
    }

}