using AutoService.API.CustomerManagement.Domain.Model.Aggregates;

namespace AutoService.API.CustomerManagement.Domain.Repositories;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer);
    Task<Customer?> GetByIdAsync(int id);
    Task<IEnumerable<Customer>> GetByWorkshopIdAsync(string workshopId);
    void Update(Customer customer);
    void Delete(Customer customer);
}