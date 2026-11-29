namespace SmartBank.API.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    IApplicationUserRepository Users { get; }
    Task<int> SaveChangesAsync();
}