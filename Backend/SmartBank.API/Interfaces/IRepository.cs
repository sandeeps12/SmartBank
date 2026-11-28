
namespace SmartBank.API.Interfaces;

public interface IRepository<T> where T : class
{
    // Retrieve all records
    Task<List<T>> GetAllAsync();

    // Retrieve record by ID
    Task<T> GetByIdAsync(int id);

    // Add new record
    Task AddAsync(T entity);

    // Update existing record
    void Update(T entity);

    // Remove record
    void Remove(T entity);

    // Save database changes
    Task<int> SaveChangesAsync();
}
