namespace SmartBank.API.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }

    Task<int> SaveChangesAsync();
}