using AuthenticationExample.Model;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationExample
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> User 
        { 
            get; set;
        }
        public DbSet<Product> Product
        {
            get; set;

        }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}

