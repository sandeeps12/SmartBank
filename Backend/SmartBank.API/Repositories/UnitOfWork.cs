using SmartBank.API.Data;
using SmartBank.API.Interfaces;

namespace SmartBank.API.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public ICustomerRepository Customers { get; }
    public IApplicationUserRepository Users { get; }
    public IRefreshTokenRepository RefreshTokens { get; }

    public UnitOfWork(ApplicationDbContext context, ICustomerRepository customerRepository, IApplicationUserRepository userRepository, IRefreshTokenRepository refreshTokens)
    {
        _context = context;
        Customers = customerRepository;
        Users = userRepository;
        RefreshTokens = refreshTokens;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}