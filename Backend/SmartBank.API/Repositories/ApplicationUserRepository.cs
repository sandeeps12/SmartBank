
using Microsoft.EntityFrameworkCore;
using SmartBank.API.Data;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;

namespace SmartBank.API.Repositories;

public class ApplicationUserRepository: GenericRepository<ApplicationUser>,IApplicationUserRepository
{
    public ApplicationUserRepository(ApplicationDbContext context): base(context)
    {
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.ApplicationUsers
            .AsNoTracking()
            .AnyAsync(x => x.Email == email);
    }

    public async Task<bool> UserNameExistsAsync(string userName)
    {
        return await _context.ApplicationUsers
            .AsNoTracking()
            .AnyAsync(x => x.UserName == userName);
    }

    public async Task<bool> CustomerAccountExistsAsync(int customerId)
    {
        return await _context.ApplicationUsers
            .AsNoTracking()
            .AnyAsync(x => x.CustomerId == customerId);
    }

    public async Task<ApplicationUser> GetByEmailAsync(string email)
    {
        return await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Email == email);
    }
}
