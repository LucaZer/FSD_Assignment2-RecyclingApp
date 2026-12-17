using FSD_Assignment2.Domain;

namespace FSD_Assignment2.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetUserByEmailAsync(string email, CancellationToken token);
}
