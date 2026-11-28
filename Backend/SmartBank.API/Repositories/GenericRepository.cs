
using Microsoft.EntityFrameworkCore;
using SmartBank.API.Data;
using SmartBank.API.Interfaces;

namespace SmartBank.API.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;
    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    // Get all records
    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    // Get record by primary key
    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    // Add new record
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    // Update existing record
    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    // Remove record
    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    // Save pending changes
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
