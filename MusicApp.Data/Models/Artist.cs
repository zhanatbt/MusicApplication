using System.Collections.Generic;

namespace MusicApp.Data.Models
{
    public class Artist
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public string Country { get; set; }

        public ICollection<Album> Albums { get; set; } = new List<Album>();

        // Заменяем Tracks на TrackArtists
        public ICollection<TrackArtist> TrackArtists { get; set; }
            = new List<TrackArtist>();
    }
}