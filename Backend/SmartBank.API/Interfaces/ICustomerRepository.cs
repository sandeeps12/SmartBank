
using SmartBank.API.Models;

namespace SmartBank.API.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<bool> EmailExistsAsync(string email,int? excludeCustomerId = null);

    Task<bool> MobileNumberExistsAsync(string mobileNumber,int? excludeCustomerId = null);

    Task<Customer> GetActiveCustomerByIdAsync(int id);

    Task<(List<Customer> Customers, int TotalRecords)>GetActiveCustomersAsync(int pageNumber, int pageSize);

    Task<Customer> GetActiveCustomerByEmailAndMobileAsync( string email,string mobileNumber);
}
