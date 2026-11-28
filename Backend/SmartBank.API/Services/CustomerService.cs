
using Microsoft.EntityFrameworkCore;
using SmartBank.API.Data;
using SmartBank.API.DTOs;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;

namespace SmartBank.API.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _context;

    public CustomerService(ApplicationDbContext context)
    {
        _context = context;
    }

    // CREATE CUSTOMER
    public async Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto)
    {
        string email = dto.Email.Trim();
        string mobile = dto.MobileNumber.Trim();

        bool emailExists = await _context.Customers.AnyAsync(x => x.Email == email);

        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        bool mobileExists = await _context.Customers.AnyAsync(x => x.MobileNumber == mobile);

        if (mobileExists)
        {
            throw new InvalidOperationException("Mobile number already exists.");
        }

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            MobileNumber = mobile,
            DateOfBirth = dto.DateOfBirth,
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = null
        };

        await _context.Customers.AddAsync(customer);

        await _context.SaveChangesAsync();

        return MapToResponseDto(customer);
    }

    // GET ALL ACTIVE CUSTOMERS
    public async Task<CustomerListDto> GetAllAsync(int pageNumber, int pageSize)
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var customerList = customers
            .Select(MapToResponseDto)
            .ToList();

        return new CustomerListDto
        {
            CustomerList = customerList,
            TotalRecords = customerList.Count
        };
    }

    // GET CUSTOMER BY ID
    public async Task<CustomerResponseDto> GetByIdAsync(int id)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

        if (customer == null)
        {
            return null;
        }

        return MapToResponseDto(customer);
    }

    // UPDATE CUSTOMER
    public async Task<CustomerResponseDto?> UpdateAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

        if (customer == null)
        {
            return null;
        }

        string email = dto.Email.Trim();
        string mobile = dto.MobileNumber.Trim();

        bool emailExists = await _context.Customers.AnyAsync(x => x.Email == email && x.Id != id);

        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        bool mobileExists = await _context.Customers.AnyAsync(x => x.MobileNumber == mobile && x.Id != id);

        if (mobileExists)
        {
            throw new InvalidOperationException("Mobile number already exists.");
        }

        customer.FullName = dto.FullName.Trim();
        customer.Email = email;
        customer.MobileNumber = mobile;
        customer.DateOfBirth = dto.DateOfBirth;
        customer.Address = dto.Address;
        customer.City = dto.City;
        customer.State = dto.State;

        customer.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return MapToResponseDto(customer);
    }

    // SOFT DELETE CUSTOMER
    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

        if (customer == null)
        {
            return false;
        }

        customer.IsActive = false;
        customer.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return true;
    }

    // ENTITY TO DTO MAPPING
    private static CustomerResponseDto MapToResponseDto(
        Customer customer)
    {
        return new CustomerResponseDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            MobileNumber = customer.MobileNumber,
            DateOfBirth = customer.DateOfBirth,
            Address = customer.Address,
            City = customer.City,
            State = customer.State,
            IsActive = customer.IsActive,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }
}
