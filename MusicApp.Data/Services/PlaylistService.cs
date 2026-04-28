using System.Collections.Generic;
using System.Linq; 
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Data.Services
{
    public class PlaylistService
    {
        private readonly PlaylistRepository _playlistRepo;

        public PlaylistService(PlaylistRepository playlistRepo)
        {
            _playlistRepo = playlistRepo;
        }

        public IEnumerable<Playlist> GetUserPlaylists(int userId)
            => _playlistRepo.GetByUser(userId);

        public Playlist GetById(int id) => _playlistRepo.GetByIdFull(id);

        public (bool ok, string error) Create(string name, int userId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Название плейлиста не может быть пустым.");

            // Проверка дубликата у того же пользователя
            bool exists = _playlistRepo
                .Find(p => p.UserId == userId && p.Name == name.Trim())
                .Any();
            if (exists)
                return (false,
                    $"У вас уже есть плейлист с названием '{name.Trim()}'.");

            _playlistRepo.Add(new Playlist
            {
                Name = name.Trim(),
                UserId = userId
            });
            _playlistRepo.SaveChanges();
            return (true, null);
        }

        public void Rename(Playlist playlist, string newName)
        {
            playlist.Name = newName;
            _playlistRepo.Update(playlist);
            _playlistRepo.SaveChanges();
        }

        public void Delete(Playlist playlist)
        {
            _playlistRepo.Delete(playlist);
            _playlistRepo.SaveChanges();
        }

        public void AddTrack(int playlistId, int trackId)
            => _playlistRepo.AddTrack(playlistId, trackId);

        public void RemoveTrack(int playlistId, int trackId)
            => _playlistRepo.RemoveTrack(playlistId, trackId);
    }
}