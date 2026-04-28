using System.Collections.Generic;
using System.Linq;
using MusicApp.Data.Context;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Data.Services
{
    public class UserService
    {
        private readonly MusicDbContext _context;
        private readonly UserRepository _userRepo;

        public UserService(MusicDbContext context)
        {
            _context = context;
            _userRepo = new UserRepository(context);
        }

        public IEnumerable<User> GetAll()
            => _context.Users.OrderBy(u => u.Username).ToList();

        // Блокировка / разблокировка
        public void SetBlocked(int userId, bool blocked)
        {
            var user = _userRepo.GetById(userId);
            if (user == null) return;
            user.IsBlocked = blocked;
            _userRepo.Update(user);
            _userRepo.SaveChanges();
        }

        // Удаление пользователя
        public (bool ok, string error) Delete(int userId)
        {
            var user = _userRepo.GetById(userId);
            if (user == null)
                return (false, "Пользователь не найден.");
            if (user.Role == "Admin")
                return (false, "Нельзя удалить администратора.");

            _userRepo.Delete(user);
            _userRepo.SaveChanges();
            return (true, null);
        }

        // Сброс пароля администратором
        public void ResetPassword(int userId, string newPassword)
        {
            var user = _userRepo.GetById(userId);
            if (user == null) return;
            user.PasswordHash = SecurityHelper.HashPassword(newPassword);
            _userRepo.Update(user);
            _userRepo.SaveChanges();
        }
    }
}