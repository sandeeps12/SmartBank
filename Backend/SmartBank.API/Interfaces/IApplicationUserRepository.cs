
using SmartBank.API.Models;

namespace SmartBank.API.Interfaces;

public interface IApplicationUserRepository: IRepository<ApplicationUser>
{
    Task<bool> EmailExistsAsync(string email);

    Task<bool> UserNameExistsAsync(string userName);

    Task<bool> CustomerAccountExistsAsync(int customerId);

    Task<ApplicationUser> GetByEmailAsync(string email);
}
