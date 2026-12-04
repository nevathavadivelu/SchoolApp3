using Microsoft.EntityFrameworkCore;
using SchoolApi.Models;

namespace SchoolApi.Data;

public class UserRepository : IUserRepository
{
    private readonly SchoolDbContext _db;
    public UserRepository(SchoolDbContext db) => _db = db;

    public Task<AppUser?> GetByEmailAsync(string email) =>
        _db.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

    public async Task<AppUser> AddAsync(AppUser user)
    {
        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}
