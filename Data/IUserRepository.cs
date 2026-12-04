using SchoolApi.Models;

namespace SchoolApi.Data;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email);
    Task<AppUser> AddAsync(AppUser user);
}
