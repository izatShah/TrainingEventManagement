using System;
using System.Linq;
using Data.Models;

namespace Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Ensure database created (migrate already called)
            if (context.Users.Any() || context.Events.Any() || context.Registerations.Any())
            {
                // Already seeded
                return;
            }

            // Seed users
            var users = new[]
            {
                new User { Id = Guid.NewGuid(), Username = "admin", Email = "admin@example.com", PasswordHash = "adminhash", Role = "Admin", CreatedAt = DateTime.UtcNow },
                new User { Id = Guid.NewGuid(), Username = "user1", Email = "user1@example.com", PasswordHash = "userhash", Role = "User", CreatedAt = DateTime.UtcNow }
            };
            context.Users.AddRange(users);

            // Seed events
            var events = new[]
            {
                new Event { Id = Guid.NewGuid(), Title = "Intro to ASP.NET Core", Description = "A beginner event.", EventDate = DateTime.UtcNow.AddDays(30), Location = "Main Hall", IsActive = true },
                new Event { Id = Guid.NewGuid(), Title = "Advanced EF Core", Description = "An advanced session.", EventDate = DateTime.UtcNow.AddDays(60), Location = "Conference Room B", IsActive = true }
            };
            context.Events.AddRange(events);

            // Seed registrations
            var registrations = new[]
            {
                new Registeration { Id = Guid.NewGuid(), Name = "Alice", Email = "alice@example.com", PhoneNumber = "+10000000001", RegisteredAt = DateTime.UtcNow, IsActive = true, Status = "Confirmed" },
                new Registeration { Id = Guid.NewGuid(), Name = "Bob", Email = "bob@example.com", PhoneNumber = "+10000000002", RegisteredAt = DateTime.UtcNow, IsActive = true, Status = "Confirmed" }
            };
            context.Registerations.AddRange(registrations);

            context.SaveChanges();
        }
    }
}
