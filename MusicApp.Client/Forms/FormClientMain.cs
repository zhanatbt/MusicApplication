using System;
using System.Drawing;
using System.Windows.Forms;

namespace MusicApp.Client
{
    public class FormClientMain : Form
    {
        public FormClientMain()
        {
            Text = $"🎵 MusicApp — {Program.CurrentUser.Username}";
            Size = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
        }

        private void BuildUI()
        {
            var menu = new MenuStrip();
            var mMusic = new ToolStripMenuItem("Музыка");
            var mPlaylist = new ToolStripMenuItem("Плейлисты");
            var mAccount = new ToolStripMenuItem("Аккаунт");

            var miSearch = new ToolStripMenuItem("Поиск треков");
            var miBrowse = new ToolStripMenuItem("Все треки");
            miSearch.Click += (s, e) => new FormSearch().ShowDialog();
            miBrowse.Click += (s, e) => new FormBrowse().ShowDialog();
            mMusic.DropDownItems.AddRange(new ToolStripItem[] { miSearch, miBrowse });

            var miPlaylists = new ToolStripMenuItem("Мои плейлисты");
            miPlaylists.Click += (s, e) => new FormPlaylists().ShowDialog();
            mPlaylist.DropDownItems.Add(miPlaylists);

            var miRecs = new ToolStripMenuItem("Мои рекомендации");
            miRecs.Click += (s, e) => new FormMyRecommendations().ShowDialog();
            mAccount.DropDownItems.Add(miRecs);

            menu.Items.AddRange(new ToolStripItem[] { mMusic, mPlaylist, mAccount });
            MainMenuStrip = menu;
            Controls.Add(menu);

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(50, 30, 0, 0)
            };

            flow.Controls.Add(new Label
            {
                Text = $"Добро пожаловать, {Program.CurrentUser.Username}!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            });

            Button Btn(string emoji, string text, Action action)
            {
                var b = new Button
                {
                    Text = $"{emoji}  {text}",
                    Width = 280,
                    Height = 50,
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

            flow.Controls.Add(Btn("🔍", "Поиск треков", () => new FormSearch().ShowDialog()));
            flow.Controls.Add(Btn("🎵", "Все треки", () => new FormBrowse().ShowDialog()));
            flow.Controls.Add(Btn("📋", "Мои плейлисты", () => new FormPlaylists().ShowDialog()));
            flow.Controls.Add(Btn("📩", "Мои рекомендации", () => new FormMyRecommendations().ShowDialog()));

            Controls.Add(flow);
        }
    }
}