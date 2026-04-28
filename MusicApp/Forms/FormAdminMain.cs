using System;
using System.Drawing;
using System.Windows.Forms;
using MusicApp.Admin.Forms;

namespace MusicApp.Admin
{
    public class FormAdminMain : Form
    {
        public FormAdminMain()
        {
            Text = $"🎵 MusicApp Admin — {Program.CurrentUser.Username}";
            Size = new Size(800, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
        }

        private void BuildUI()
        {
            var menu = new MenuStrip();
            var mCatalog = new ToolStripMenuItem("Каталог");
            var mUsers = new ToolStripMenuItem("Пользователи");
            var mRecs = new ToolStripMenuItem("Рекомендации");

            var miTracks = new ToolStripMenuItem("Треки");
            var miArtists = new ToolStripMenuItem("Исполнители");
            var miAlbums = new ToolStripMenuItem("Альбомы");
            var miGenres = new ToolStripMenuItem("Жанры");

            miTracks.Click += (s, e) => new FormTracks().ShowDialog();
            miArtists.Click += (s, e) => new FormArtists().ShowDialog();
            miAlbums.Click += (s, e) => new FormAlbums().ShowDialog();
            miGenres.Click += (s, e) => new FormGenres().ShowDialog();

            mCatalog.DropDownItems.AddRange(
                new ToolStripItem[] { miTracks, miArtists, miAlbums, miGenres });

            var miUsers = new ToolStripMenuItem("Все пользователи");
            miUsers.Click += (s, e) => new FormUsers().ShowDialog();
            mUsers.DropDownItems.Add(miUsers);

            var miResets = new ToolStripMenuItem("Заявки на пароль");
            miResets.Click += (s, e) => new FormPasswordResets().ShowDialog();
            mUsers.DropDownItems.Add(miResets);

            var miRecs = new ToolStripMenuItem("Заявки пользователей");
            miRecs.Click += (s, e) => new FormRecommendations().ShowDialog();
            mRecs.DropDownItems.Add(miRecs);

            menu.Items.AddRange(new ToolStripItem[] { mCatalog, mUsers, mRecs });
            MainMenuStrip = menu;
            Controls.Add(menu);

            // Кнопки главного экрана
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(50, 30, 0, 0)
            };

            flow.Controls.Add(new Label
            {
                Text = "Панель администратора",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            });

            Button Btn(string emoji, string text, Action action)
            {
                var b = new Button
                {
                    Text = $"{emoji}  {text}",
                    Width = 260,
                    Height = 48,
                    Font = new Font("Segoe UI", 11),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Margin = new Padding(0, 5, 0, 5),
                    BackColor = Color.FromArgb(240, 248, 255)
                };
                b.Click += (s, e) => action();
                return b;
            }

            flow.Controls.Add(Btn("🎵", "Управление треками", () => new FormTracks().ShowDialog()));
            flow.Controls.Add(Btn("🎤", "Исполнители", () => new FormArtists().ShowDialog()));
            flow.Controls.Add(Btn("💿", "Альбомы", () => new FormAlbums().ShowDialog()));
            flow.Controls.Add(Btn("🎸", "Жанры", () => new FormGenres().ShowDialog()));
            flow.Controls.Add(Btn("👥", "Пользователи", () => new FormUsers().ShowDialog()));
            flow.Controls.Add(Btn("📋", "Плейлисты пользователей", () => new FormAllPlaylists().ShowDialog()));
            flow.Controls.Add(Btn("📩", "Заявки пользователей", () => new FormRecommendations().ShowDialog()));
            flow.Controls.Add(Btn("🔑", "Заявки на восстановление пароля", () => new FormPasswordResets().ShowDialog()));
            Controls.Add(flow);
        }
    }
}