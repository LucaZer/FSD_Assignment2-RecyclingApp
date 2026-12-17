using FSD_Assignment2.Data;
using FSD_Assignment2.Domain;
using Microsoft.EntityFrameworkCore;

namespace FSD_Assignment2.Repositories;

public class UserRepository(AppDBContext database) : IUserRepository
{
    public Task<AppUser?> GetUserByEmailAsync(string email, CancellationToken token) =>
        database.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Email == email, token);
}
