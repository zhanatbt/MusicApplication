using System.Data.Entity;          // ← EF6 (нужен для .Any() на DbSet)
using System.Linq;
using MusicApp.Data.Context;
using MusicApp.Data.Models;

namespace MusicApp.Data.Repositories
{
    public class UserRepository : BaseRepository<User>
    {
        public UserRepository(MusicDbContext context) : base(context) { }

        public User GetByUsername(string username)
            => _dbSet.FirstOrDefault(u => u.Username == username);

        public bool UsernameExists(string username)
            => _dbSet.Any(u => u.Username == username);
    }
}