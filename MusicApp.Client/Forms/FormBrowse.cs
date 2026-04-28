using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MusicApp.Client
{
    public class FormBrowse : Form
    {
        private DataGridView dgv;
        private Button btnPlay, btnAddToPlaylist;
        private int _selectedTrackId = -1;

        public FormBrowse()
        {
            Text = "🎵 Все треки"; Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI(); LoadData();
        }

        private void BuildUI()
        {
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count > 0)
                    _selectedTrackId = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            };
            dgv.CellDoubleClick += (s, e) => Play();

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(5) };
            btnPlay = new Button { Text = "▶ Воспроизвести", Width = 145, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnAddToPlaylist = new Button { Text = "➕ В плейлист", Width = 125, Height = 30 };
            btnPlay.Click += (s, e) => Play();
            btnAddToPlaylist.Click += (s, e) => AddToPlaylist();
            panel.Controls.AddRange(new Control[] { btnPlay, btnAddToPlaylist });

            Controls.Add(dgv); Controls.Add(panel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            var tracks = new TrackService(new TrackRepository(ctx)).GetAll();

            // LINQ SelectMany — разворачиваем каждого исполнителя
            // в отдельную строку
            var rows = tracks
                .SelectMany(t => t.TrackArtists.Any()
                    // Если есть исполнители — создаём строку для каждого
                    ? t.TrackArtists.Select(ta => new
                    {
                        t.Id,
                        Название = t.Title,
                        Исполнитель = ta.Artist.Name,   // ← каждый отдельно
                        Альбом = t.Album?.Title,
                        Жанр = t.Genre?.Name,
                        Длительность = t.DurationFormatted
                    })
                    // Если исполнителей нет — одна строка с пустым полем
                    : new[] { new
            {
                t.Id,
                Название     = t.Title,
                Исполнитель  = "(не указан)",
                Альбом       = t.Album?.Title,
                Жанр         = t.Genre?.Name,
                Длительность = t.DurationFormatted
            }})
                .OrderBy(r => r.Название)
                .ThenBy(r => r.Исполнитель)   // ← LINQ сортировка
                .ToList();

            dgv.DataSource = rows;
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;
        }

        private void Play()
        {
            if (_selectedTrackId < 0) return;
            using var ctx = DbContextFactory.Create();
            var t = new TrackService(new TrackRepository(ctx)).GetById(_selectedTrackId);
            if (t == null || string.IsNullOrEmpty(t.FilePath)) { MessageBox.Show("Файл не указан."); return; }
            new FormPlayer(t).Show();
        }

        private void AddToPlaylist()
        {
            if (_selectedTrackId < 0) return;
            using var ctx = DbContextFactory.Create();
            var playlists = new PlaylistService(new PlaylistRepository(ctx))
                .GetUserPlaylists(Program.CurrentUser.Id).ToList();
            if (!playlists.Any()) { MessageBox.Show("Создайте плейлист сначала."); return; }
            var picker = new FormPickPlaylist(playlists);
            if (picker.ShowDialog() == DialogResult.OK && picker.SelectedPlaylistId > 0)
            {
                new PlaylistService(new PlaylistRepository(DbContextFactory.Create()))
                    .AddTrack(picker.SelectedPlaylistId, _selectedTrackId);
                MessageBox.Show("Добавлено!");
            }
        }
    }
}