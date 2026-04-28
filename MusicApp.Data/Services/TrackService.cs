using System.Collections.Generic;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Data.Services
{
    public class TrackService
    {
        private readonly TrackRepository _trackRepo;

        public TrackService(TrackRepository trackRepo)
        {
            _trackRepo = trackRepo;
        }

        public IEnumerable<Track> GetAll() => _trackRepo.GetAll();

        public IEnumerable<Track> Search(string query, int? genreId, int? artistId, int? albumId)
            => _trackRepo.Search(query, genreId, artistId, albumId);

        public Track GetById(int id) => _trackRepo.GetByIdFull(id);

        public void AddTrack(Track track)
        {
            _trackRepo.Add(track);
            _trackRepo.SaveChanges();
        }

        public void UpdateTrack(Track track)
        {
            _trackRepo.Update(track);
            _trackRepo.SaveChanges();
        }

        public (bool ok, string error) DeleteTrack(Track track)
        {
            // Проверяем — используется ли трек в чьём-то плейлисте
            bool usedInPlaylist = track.PlaylistTracks != null && track.PlaylistTracks.Count > 0;
            if (usedInPlaylist)
                return (false,
                    "Нельзя удалить трек — он используется в плейлистах пользователей.");

            _trackRepo.Delete(track);
            _trackRepo.SaveChanges();
            return (true, null);
        }
    }
}