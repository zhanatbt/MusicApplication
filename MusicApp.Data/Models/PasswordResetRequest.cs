using System;

namespace MusicApp.Data.Models
{
    public class PasswordResetRequest
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Status { get; set; } = "Новая"; // Новая / Выполнена / Отклонена
        public string NewPasswordHash { get; set; }   // заполняет админ
        public string AdminComment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public User User { get; set; }
    }
}