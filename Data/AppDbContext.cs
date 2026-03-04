using Microsoft.EntityFrameworkCore;
using backend.models;

namespace backend.data
{
    public class AppDbContext : DbContext
    {
       public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<User> User { get; set;}
        public DbSet<Product> Product { get; set;}
    }
}

