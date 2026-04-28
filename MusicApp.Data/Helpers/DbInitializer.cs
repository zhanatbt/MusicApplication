using System.Data.Entity;
using MusicApp.Data.Context;
using MusicApp.Data.Models;

namespace MusicApp.Data
{
    // Вызвать один раз при старте приложения:
    // Database.SetInitializer(new MusicDbInitializer());
    // DbContextFactory.Create().Database.Initialize(false);
    public class MusicDbInitializer
        : CreateDatabaseIfNotExists<MusicDbContext>
    {
        protected override void Seed(MusicDbContext ctx)
        {
            ctx.Genres.AddRange(new[]
            {
                new Genre { Name = "Pop" },
                new Genre { Name = "Rock" },
                new Genre { Name = "Jazz" },
                new Genre { Name = "Classical" },
                new Genre { Name = "Hip-Hop" },
                new Genre { Name = "Electronic" }
            });

            ctx.Users.Add(new User
            {
                Username = "admin",
                PasswordHash = SecurityHelper.HashPassword("admin123"),
                Role = "Admin",
                Email = "admin@musicapp.com"
            });

            ctx.SaveChanges();
        }
    }
}