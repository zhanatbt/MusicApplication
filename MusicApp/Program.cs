using System;
using System.Windows.Forms;
using System.Data.Entity; // Обязательно добавляем для работы с базой
using MusicApp.Data.Models;
using MusicApp.Shared;

namespace MusicApp.Admin
{
    static class Program
    {
        public static User CurrentUser { get; private set; }

        [STAThread]
        static void Main()
        {
            // 1. Настройка инициализатора БД (самым первым делом)
            // Это гарантирует, что база создастся или обновится до начала работы
            Database.SetInitializer(new MusicApp.Data.MusicDbInitializer());

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 2. Показ окна авторизации
            var login = new FormLogin();
            if (login.ShowDialog() != DialogResult.OK) return;

            // 3. Проверка прав администратора
            if (login.LoggedInUser.Role != "Admin")
            {
                MessageBox.Show("Доступ запрещён. Это приложение только для администраторов.",
                    "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Сохранение текущего пользователя и запуск главной формы админки
            CurrentUser = login.LoggedInUser;
            Application.Run(new FormAdminMain());
        }
    }
}