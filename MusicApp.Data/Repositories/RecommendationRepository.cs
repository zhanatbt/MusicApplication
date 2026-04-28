using System.Collections.Generic;
using System.Data.Entity;          // ← EF6
using System.Linq;
using MusicApp.Data.Context;
using MusicApp.Data.Models;

namespace MusicApp.Data.Repositories
{
    public class RecommendationRepository : BaseRepository<Recommendation>
    {
        public RecommendationRepository(MusicDbContext context) : base(context) { }

        public new IEnumerable<Recommendation> GetAll()
            => _dbSet
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

        public IEnumerable<Recommendation> GetByUser(int userId)
            => _dbSet
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

        public IEnumerable<Recommendation> GetByStatus(string status)
            => _dbSet
                .Include(r => r.User)
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
    }
}