using Microsoft.EntityFrameworkCore;
using Data.Models;

namespace Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Registeration> Registerations { get; set; }
        public DbSet<Event> Events { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure naming to snake_case for Postgres compatibility
            modelBuilder.UseSnakeCaseNamingConvention();
        }
    }
}