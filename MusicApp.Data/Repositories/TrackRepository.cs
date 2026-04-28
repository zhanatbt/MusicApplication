using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using MusicApp.Data.Context;
using MusicApp.Data.Models;

namespace MusicApp.Data.Repositories
{
    public class TrackRepository : BaseRepository<Track>
    {
        public TrackRepository(MusicDbContext context) : base(context) { }

        public override IEnumerable<Track> GetAll()
            => _dbSet
                .Include(t => t.TrackArtists.Select(ta => ta.Artist))
                .Include(t => t.Album)
                .Include(t => t.Genre)
                .OrderBy(t => t.Title)
                .ToList();

        public Track GetByIdFull(int id)
            => _dbSet
                .Include(t => t.TrackArtists.Select(ta => ta.Artist))
                .Include(t => t.Album)
                .Include(t => t.Genre)
                .FirstOrDefault(t => t.Id == id);

        public IEnumerable<Track> Search(string query, int? genreId,
            int? artistId, int? albumId)
        {
            var q = _dbSet
                .Include(t => t.TrackArtists.Select(ta => ta.Artist))
                .Include(t => t.Album)
                .Include(t => t.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var lower = query.ToLower();
                q = q.Where(t =>
                    t.Title.ToLower().Contains(lower) ||
                    t.TrackArtists.Any(ta =>
                        ta.Artist.Name.ToLower().Contains(lower)) ||
                    (t.Album != null &&
                        t.Album.Title.ToLower().Contains(lower)));
            }

            if (genreId.HasValue)
                q = q.Where(t => t.GenreId == genreId.Value);

            if (artistId.HasValue)
                q = q.Where(t =>
                    t.TrackArtists.Any(ta => ta.ArtistId == artistId.Value));

            if (albumId.HasValue)
                q = q.Where(t => t.AlbumId == albumId.Value);

            return q.OrderBy(t => t.Title).ToList();
        }

        public bool IsUsedInPlaylist(int trackId)
    => _context.Set<PlaylistTrack>()
        .Any(pt => pt.TrackId == trackId);
        // Добавить исполнителя к треку
        public void AddArtist(int trackId, int artistId)
        {
            var exists = _context.Set<TrackArtist>()
                .Any(ta => ta.TrackId == trackId && ta.ArtistId == artistId);
            if (exists) return;

            _context.Set<TrackArtist>().Add(new TrackArtist
            {
                TrackId = trackId,
                ArtistId = artistId
            });
            _context.SaveChanges();
        }

        // Убрать исполнителя из трека
        public void RemoveArtist(int trackId, int artistId)
        {
            var ta = _context.Set<TrackArtist>()
                .FirstOrDefault(x => x.TrackId == trackId
                                  && x.ArtistId == artistId);
            if (ta != null)
            {
                _context.Set<TrackArtist>().Remove(ta);
                _context.SaveChanges();
            }
        }
    }
}