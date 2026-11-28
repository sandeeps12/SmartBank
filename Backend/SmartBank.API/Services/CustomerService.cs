
using SmartBank.API.DTOs;
using SmartBank.API.Exceptions;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;

namespace SmartBank.API.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    public CustomerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto)
    {
        string email = dto.Email.Trim();
        string mobile = dto.MobileNumber.Trim();

        // Check duplicate email
        bool emailExists = await _unitOfWork.Customers.EmailExistsAsync(email);

        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        // Check duplicate mobile
        bool mobileExists = await _unitOfWork.Customers.MobileNumberExistsAsync(mobile);

        if (mobileExists)
        {
            throw new InvalidOperationException( "Mobile number already exists.");
        }

        // Create customer entity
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

        // Add through repository
        await _unitOfWork.Customers.AddAsync(customer);

        // Save through Unit of Work
        await _unitOfWork.SaveChangesAsync();

        return MapToResponseDto(customer);
    }

    public async Task<CustomerListDto> GetAllAsync( int pageNumber,int pageSize)
    {
        var (customers, totalRecords) =await _unitOfWork.Customers.GetActiveCustomersAsync( pageNumber, pageSize);

        var customerList = customers
            .Select(MapToResponseDto)
            .ToList();

        return new CustomerListDto
        {
            CustomerList = customerList,
            TotalRecords = totalRecords
        };
    }

    public async Task<CustomerResponseDto> GetByIdAsync(int id)
    {
        var customer = await _unitOfWork.Customers.GetActiveCustomerByIdAsync(id);

        if (customer == null)
        {
            return null;
        }

        return MapToResponseDto(customer);
    }

    public async Task<CustomerResponseDto> UpdateAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _unitOfWork.Customers.GetActiveCustomerByIdAsync(id);

        if (customer == null)
        {
            return null;
        }

        string email = dto.Email.Trim();
        string mobile = dto.MobileNumber.Trim();

        // Check duplicate email, excluding current customer
        bool emailExists = await _unitOfWork.Customers.EmailExistsAsync(email, id);

        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        // Check duplicate mobile, excluding current customer
        bool mobileExists = await _unitOfWork.Customers.MobileNumberExistsAsync( mobile, id);

        if (mobileExists)
        {
            throw new InvalidOperationException( "Mobile number already exists.");
        }

        // Update customer properties
        customer.FullName = dto.FullName.Trim();
        customer.Email = email;
        customer.MobileNumber = mobile;
        customer.DateOfBirth = dto.DateOfBirth;
        customer.Address = dto.Address;
        customer.City = dto.City;
        customer.State = dto.State;

        customer.UpdatedAt = DateTime.Now;

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync();
        return MapToResponseDto(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer =await _unitOfWork.Customers.GetActiveCustomerByIdAsync(id);

        if (customer == null)
        {
            throw new NotFoundException($"Customer with ID {id} was not found.");
        }

        // Soft delete
        customer.IsActive = false;
        customer.UpdatedAt = DateTime.Now;

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    
    private static CustomerResponseDto MapToResponseDto(Customer customer)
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
