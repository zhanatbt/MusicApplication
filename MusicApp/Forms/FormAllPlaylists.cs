using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;

namespace MusicApp.Admin.Forms
{
    public class FormAllPlaylists : Form
    {
        private ComboBox cmbUser;
        private DataGridView dgvPlaylists, dgvTracks;
        private int _selectedPlaylistId = -1;

        public FormAllPlaylists()
        {
            Text = "📋 Плейлисты пользователей";
            Size = new Size(950, 580);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI();
            LoadUsers();
        }

        private void BuildUI()
        {
            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(5)
            };

            cmbUser = new ComboBox
            {
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUser.SelectedIndexChanged += (s, e) => LoadPlaylists();

            topPanel.Controls.AddRange(new Control[] {
                new Label {
                    Text = "Пользователь:",
                    AutoSize = true,
                    Margin = new Padding(0, 8, 5, 0)
                },
                cmbUser
            });

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };

            // Левая — плейлисты
            dgvPlaylists = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvPlaylists.SelectionChanged += (s, e) =>
            {
                if (dgvPlaylists.SelectedRows.Count == 0) return;
                _selectedPlaylistId = Convert.ToInt32(
                    dgvPlaylists.SelectedRows[0].Cells["Id"].Value);
                LoadTracks(_selectedPlaylistId);
            };

            // Правая — треки плейлиста
            dgvTracks = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            var lblLeft = new Label
            {
                Text = "Плейлисты",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 24
            };
            var lblRight = new Label
            {
                Text = "Треки плейлиста",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 24
            };

            var leftPanel = new Panel { Dock = DockStyle.Fill };
            var rightPanel = new Panel { Dock = DockStyle.Fill };

            leftPanel.Controls.Add(dgvPlaylists);
            leftPanel.Controls.Add(lblLeft);
            rightPanel.Controls.Add(dgvTracks);
            rightPanel.Controls.Add(lblRight);

            split.Panel1.Controls.Add(leftPanel);
            split.Panel2.Controls.Add(rightPanel);

            Controls.Add(split);
            Controls.Add(topPanel);
        }

        private void LoadUsers()
        {
            using var ctx = DbContextFactory.Create();
            var users = ctx.Users
                .Where(u => u.Role == "User")
                .OrderBy(u => u.Username)
                .ToList();
            cmbUser.DisplayMember = "Username";
cmbUser.ValueMember = "Id";
cmbUser.DataSource = users;
        }

        private void LoadPlaylists()
        {
            if (cmbUser.SelectedValue == null) return;
            var sel = cmbUser.SelectedValue;
            int userId = sel switch
            {
                int i => i,
                MusicApp.Data.Models.User u => u.Id,
                _ => -1
            };
            if (userId <= 0) return;

            using var ctx = DbContextFactory.Create();
            dgvPlaylists.DataSource = ctx.Playlists
                .Where(p => p.UserId == userId)
                .Select(p => new {
                    p.Id,
                    p.Name,
                    Треков = p.PlaylistTracks.Count,
                    p.CreatedAt
                })
                .OrderBy(p => p.Name)
                .ToList();

            if (dgvPlaylists.Columns.Contains("Id"))
                dgvPlaylists.Columns["Id"].Visible = false;

            dgvTracks.DataSource = null;
        }

        private void LoadTracks(int playlistId)
        {
            using var ctx = DbContextFactory.Create();
            var pl = ctx.Playlists
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.Genre))
                .Include(p => p.PlaylistTracks.Select(pt => pt.Track.Album))
                .FirstOrDefault(p => p.Id == playlistId);

            if (pl == null) return;

            dgvTracks.DataSource = pl.PlaylistTracks
                .OrderBy(pt => pt.Order)
                .Select(pt => new {
                    Название = pt.Track.Title,
                    Альбом = pt.Track.Album?.Title,
                    Жанр = pt.Track.Genre?.Name,
                    Длительность = pt.Track.DurationFormatted
                }).ToList();
        }
    }
}