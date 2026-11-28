using SmartBank.API.DTOs;

namespace SmartBank.API.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto> CreateAsync(CreateCustomerDto customerDto);

        Task<CustomerListDto> GetAllAsync(int pageNumber, int pageSize);

        Task<CustomerResponseDto> UpdateAsync(int id, UpdateCustomerDto customerDto);

        Task<CustomerResponseDto> GetByIdAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}