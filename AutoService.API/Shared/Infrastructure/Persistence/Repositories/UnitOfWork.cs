using AutoService.API.Shared.Domain.Repositories;
using AutoService.API.Shared.Infrastructure.Persistence.Contexts;

namespace AutoService.API.Shared.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context) => _context = context;

    public async Task CompleteAsync() => await _context.SaveChangesAsync();
}