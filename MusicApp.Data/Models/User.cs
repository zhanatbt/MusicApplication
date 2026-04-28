using System.Collections.Generic;

namespace MusicApp.Data.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public bool IsBlocked { get; set; } = false; // ← блокировка

        public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
        public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
        public ICollection<PasswordResetRequest> PasswordResetRequests { get; set; }
            = new List<PasswordResetRequest>();
    }
}