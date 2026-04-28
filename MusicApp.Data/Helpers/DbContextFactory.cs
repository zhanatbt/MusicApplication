using MusicApp.Data.Context;
using MusicApp.Data.Models;
using System.Linq;

namespace MusicApp.Data
{
    public static class DbContextFactory
    {
        private static string _connectionString;

        public static void Configure(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static MusicDbContext Create()
            => new MusicDbContext(_connectionString);

        /// <summary>
        /// Создаёт БД если не существует и добавляет админа по умолчанию
        /// </summary>
        public static void InitializeDatabase()
        {
            using var ctx = Create();

            ctx.Database.CreateIfNotExists();

            if (!ctx.Users.Any(u => u.Role == "Admin"))
            {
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
}