using FSD_Assignment2.Domain;
using Microsoft.EntityFrameworkCore;

namespace FSD_Assignment2.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<RecyclingApp> RecyclingApp { get; set; }
    }
}
