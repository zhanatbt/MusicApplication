using System.Collections.Generic;

namespace MusicApp.Data.Models
{
    public class Track
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int DurationSeconds { get; set; }
        public string FilePath { get; set; }

        // Убираем ArtistId и Artist — заменяем на коллекцию
        public int? AlbumId { get; set; }
        public Album Album { get; set; }

        public int GenreId { get; set; }
        public Genre Genre { get; set; }

        public ICollection<TrackArtist> TrackArtists { get; set; }
            = new List<TrackArtist>();
        public ICollection<PlaylistTrack> PlaylistTracks { get; set; }
            = new List<PlaylistTrack>();

        public string DurationFormatted =>
            $"{DurationSeconds / 60}:{DurationSeconds % 60:D2}";

        // Удобное свойство для отображения всех исполнителей
        public string ArtistsDisplay =>
    string.Join("\n",
        System.Linq.Enumerable.Select(TrackArtists, ta => ta.Artist?.Name));
    }
}