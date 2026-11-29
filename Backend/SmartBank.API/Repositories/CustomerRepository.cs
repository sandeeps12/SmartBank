
using Microsoft.EntityFrameworkCore;
using SmartBank.API.Data;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;

namespace SmartBank.API.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context)
    {
    }

    // Check whether email already exists
    public async Task<bool> EmailExistsAsync(string email, int? excludeCustomerId=null)
    {
        return await _context.Customers
            .AsNoTracking()
            .AnyAsync(x => x.Email == email && (!excludeCustomerId.HasValue || x.Id != excludeCustomerId.Value));
    }

    // Check whether mobile number already exists
    public async Task<bool> MobileNumberExistsAsync(string mobileNumber, int? excludeCustomerId = null)
    {
        return await _context.Customers
            .AsNoTracking()
            .AnyAsync(x => x.MobileNumber == mobileNumber && (!excludeCustomerId.HasValue || x.Id != excludeCustomerId.Value));
    }

    // Get active customer by ID
    public async Task<Customer> GetActiveCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x =>
                x.Id == id && x.IsActive);

        if (customer == null)
        {
            throw new InvalidOperationException("Customer not found or inactive.");
        }

        return customer;
    }

    // Get active customers with pagination
    public async Task<(List<Customer> Customers, int TotalRecords)> GetActiveCustomersAsync(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            pageNumber = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 10;
        }

        if (pageSize > 100)
        {
            pageSize = 100;
        }

        var query = _context.Customers
            .AsNoTracking()
            .Where(x => x.IsActive);

        int totalRecords = await query.CountAsync();

        var customers = await query
            .OrderByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (customers, totalRecords);

    }

    public async Task<Customer> GetActiveCustomerByEmailAndMobileAsync(string email, string mobileNumber)
    {
        return await _context.Customers.FirstOrDefaultAsync(x =>x.Email == email && x.MobileNumber == mobileNumber && x.IsActive);
    }

}
