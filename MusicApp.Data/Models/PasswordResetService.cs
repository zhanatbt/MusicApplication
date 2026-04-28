using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using MusicApp.Data.Context;
using MusicApp.Data.Models;

namespace MusicApp.Data.Services
{
    public class PasswordResetService
    {
        private readonly MusicDbContext _context;

        public PasswordResetService(MusicDbContext context)
        {
            _context = context;
        }

        // Пользователь отправляет заявку
        public (bool ok, string error) SubmitRequest(string username, string email)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username);

            if (user == null)
                return (false, "Пользователь с таким логином не найден.");

            if (user.Email?.ToLower() != email?.ToLower())
                return (false, "Email не совпадает с указанным при регистрации.");

            // Проверяем — нет ли уже активной заявки
            var existing = _context.PasswordResetRequests
                .Any(r => r.UserId == user.Id && r.Status == "Новая");
            if (existing)
                return (false, "У вас уже есть активная заявка на восстановление.");

            _context.PasswordResetRequests.Add(new PasswordResetRequest
            {
                UserId = user.Id,
                Username = username,
                Email = email,
                Status = "Новая"
            });
            _context.SaveChanges();
            return (true, null);
        }

        // Получить все заявки для админа
        public IEnumerable<PasswordResetRequest> GetAll()
            => _context.PasswordResetRequests
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

        // Получить новые заявки
        public IEnumerable<PasswordResetRequest> GetNew()
            => _context.PasswordResetRequests
                .Include(r => r.User)
                .Where(r => r.Status == "Новая")
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

        // Получить заявки конкретного пользователя
        public IEnumerable<PasswordResetRequest> GetByUser(int userId)
            => _context.PasswordResetRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

        // Админ выполняет заявку — устанавливает новый пароль
        public (bool ok, string error) ApproveRequest(int requestId,
            string newPassword, string adminComment)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                return (false, "Пароль должен быть не менее 6 символов.");

            var req = _context.PasswordResetRequests
                .Include(r => r.User)
                .FirstOrDefault(r => r.Id == requestId);

            if (req == null)
                return (false, "Заявка не найдена.");

            // Меняем пароль пользователю
            req.User.PasswordHash = SecurityHelper.HashPassword(newPassword);
            req.Status = "Выполнена";
            req.AdminComment = adminComment;
            req.NewPasswordHash = req.User.PasswordHash;

            _context.SaveChanges();
            return (true, null);
        }

        // Админ отклоняет заявку
        public void RejectRequest(int requestId, string adminComment)
        {
            var req = _context.PasswordResetRequests
                .FirstOrDefault(r => r.Id == requestId);
            if (req == null) return;

            req.Status = "Отклонена";
            req.AdminComment = adminComment;
            _context.SaveChanges();
        }
    }
}