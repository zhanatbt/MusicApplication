using System.Collections.Generic;
using System.Data.Entity;          // ← EF6
using System.Linq;
using MusicApp.Data.Context;
using MusicApp.Data.Models;

namespace MusicApp.Data.Repositories
{
    public class PlaylistRepository : BaseRepository<Playlist>
    {
        public PlaylistRepository(MusicDbContext context) : base(context) { }

        public IEnumerable<Playlist> GetByUser(int userId)
            => _dbSet
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.TrackArtists.Select(ta => ta.Artist)))
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.Genre))
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Name)
                .ToList();

        public Playlist GetByIdFull(int id)
            => _dbSet
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.TrackArtists.Select(ta => ta.Artist)))
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.Album))
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.Genre))
                .FirstOrDefault(p => p.Id == id);

        public void AddTrack(int playlistId, int trackId)
        {
            var exists = _context.Set<PlaylistTrack>()
                .Any(pt => pt.PlaylistId == playlistId && pt.TrackId == trackId);
            if (exists) return;

            var maxOrder = _context.Set<PlaylistTrack>()
                .Where(pt => pt.PlaylistId == playlistId)
                .Select(pt => (int?)pt.Order)
                .Max() ?? 0;

            _context.Set<PlaylistTrack>().Add(new PlaylistTrack
            {
                PlaylistId = playlistId,
                TrackId = trackId,
                Order = maxOrder + 1
            });
            _context.SaveChanges();
        }

        public bool ExistsForUser(int userId, string name)
    => _dbSet.Any(p =>
        p.UserId == userId &&
        p.Name.ToLower() == name.ToLower());

        public void RemoveTrack(int playlistId, int trackId)
        {
            var pt = _context.Set<PlaylistTrack>()
                .FirstOrDefault(x => x.PlaylistId == playlistId
                                  && x.TrackId == trackId);
            if (pt != null)
            {
                _context.Set<PlaylistTrack>().Remove(pt);
                _context.SaveChanges();
            }
        }
    }
}