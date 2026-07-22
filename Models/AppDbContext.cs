using Microsoft.EntityFrameworkCore;

namespace WebApplication7.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

        public DbSet<Product> myProducts { get; set; }
        public DbSet<User> myUsers { get; set; }
        
    }
}
