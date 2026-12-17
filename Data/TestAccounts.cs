using FSD_Assignment2.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FSD_Assignment2.Data;

public static class TestAccounts
{
    public static async Task SeedAsync(AppDBContext database, IConfiguration config, IPasswordHasher<AppUser> hasher)
    {
        await SeedAsync("tester1@example.test", config["TestAccounts:Password1"]);
        await SeedAsync("tester2@example.test", config["TestAccounts:Password2"]);
        await database.SaveChangesAsync();

        async Task SeedAsync(string email, string? password)
        {
            if (string.IsNullOrWhiteSpace(password) || await database.Users.AnyAsync(user => user.Email == email))
            {
                return;
            }

            var user = new AppUser { Id = Guid.NewGuid().ToString(), Email = email, PasswordHash = "" };
            user.PasswordHash = hasher.HashPassword(user, password);
            database.Users.Add(user);
        }
    }
}
