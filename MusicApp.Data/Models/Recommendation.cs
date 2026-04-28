using System;

namespace MusicApp.Data.Models
{
    public class Recommendation
    {
        public int Id { get; set; }
        public string TrackTitle { get; set; }
        public string ArtistName { get; set; }
        public string AlbumName { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; } = "Новая"; // Новая / Принята / Отклонена
        public string AdminComment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public User User { get; set; }
    }
}