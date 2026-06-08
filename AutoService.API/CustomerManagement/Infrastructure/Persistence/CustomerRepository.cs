using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Domain.Repositories;
using AutoService.API.Shared.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AutoService.API.CustomerManagement.Infrastructure.Persistence;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(Customer customer) => await _context.Customers.AddAsync(customer);

    public async Task<Customer?> GetByIdAsync(int id) => 
        await _context.Customers.Include(c => c.Vehicles).FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<Customer>> GetByWorkshopIdAsync(string workshopId) =>
        await _context.Customers.Include(c => c.Vehicles).Where(c => c.WorkshopId == workshopId).ToListAsync();

    public void Update(Customer customer) => _context.Customers.Update(customer);

    public void Delete(Customer customer) => _context.Customers.Remove(customer);
}