using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories; // Добавьте этот using, если интерфейс находится в этом пространстве имен

public class AuthService
{
    private readonly UserRepository _userRepo;

    public AuthService(UserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public User Login(string username, string password)
    {
        var user = _userRepo.GetByUsername(username);
        if (user == null) return null;
        if (!SecurityHelper.VerifyPassword(password, user.PasswordHash)) return null;

        // Проверяем блокировку
        if (user.IsBlocked) return null;

        return user;
    }

    // Добавь отдельный метод что бы показать правильное сообщение
    public string GetLoginError(string username, string password)
    {
        var user = _userRepo.GetByUsername(username);
        if (user == null) return "Пользователь не найден.";
        if (!SecurityHelper.VerifyPassword(password, user.PasswordHash))
            return "Неверный пароль.";
        if (user.IsBlocked)
            return "Ваш аккаунт заблокирован. Обратитесь к администратору.";
        return null;
    }
}