using System.Collections.Generic;

namespace MusicApp.Data.Models
{
    public class Album
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string CoverPath { get; set; }

        public int ArtistId { get; set; }
        public Artist Artist { get; set; }

        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}