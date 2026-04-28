using MusicApp.Data.Models;
using MusicApp.Shared;
using System;
using System.Windows.Forms;
using System.Data.Entity; // Не забудьте добавить этот using для работы с Database.SetInitializer

namespace MusicApp.Client
{
    static class Program
    {
        public static User CurrentUser { get; private set; }

        [STAThread]
        static void Main()
        {
            // --- СЮДА ВСТАВЛЯЕМ ИНИЦИАЛИЗАТОР ---
            Database.SetInitializer(new MusicApp.Data.MusicDbInitializer());
            // ------------------------------------

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var login = new FormLogin();
            if (login.ShowDialog() != DialogResult.OK) return;

            if (login.LoggedInUser.Role == "Admin")
            {
                MessageBox.Show("Вы вошли как администратор. Используйте приложение Admin.",
                    "Информация");
                return;
            }

            CurrentUser = login.LoggedInUser;
            Application.Run(new FormClientMain());
        }
    }
}