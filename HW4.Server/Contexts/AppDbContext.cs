using HW4.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace HW4.Server.Contexts
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) => Database.EnsureCreated();
    }
}
