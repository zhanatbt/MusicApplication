using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;

namespace MusicApp.Client
{
    public class FormPlaylists : Form
    {
        private ListBox lstPlaylists;
        private DataGridView dgvTracks;
        private Button btnCreate, btnRename, btnDelete, btnRemoveTrack, btnPlay;
        private int _selectedPlaylistId = -1;
        private int _selectedTrackId = -1;

        public FormPlaylists()
        {
            Text = "📋 Мои плейлисты"; Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI(); LoadPlaylists();
        }

        private void BuildUI()
        {
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 250
            };

            // Левая панель — список плейлистов
            var leftPanel = new Panel { Dock = DockStyle.Fill };
            var lblPl = new Label
            {
                Text = "Мои плейлисты",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 28
            };

            lstPlaylists = new ListBox { Dock = DockStyle.Fill };
            lstPlaylists.SelectedIndexChanged += LstPlaylists_Changed;

            var plBtnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36 };
            btnCreate = new Button { Text = "➕", Width = 40, Height = 28, BackColor = Color.FromArgb(198, 239, 206) };
            btnRename = new Button { Text = "✏", Width = 40, Height = 28 };
            btnDelete = new Button { Text = "🗑", Width = 40, Height = 28, BackColor = Color.FromArgb(255, 199, 206) };
            btnCreate.Click += (s, e) => CreatePlaylist();
            btnRename.Click += (s, e) => RenamePlaylist();
            btnDelete.Click += (s, e) => DeletePlaylist();
            plBtnPanel.Controls.AddRange(new Control[] { btnCreate, btnRename, btnDelete });

            leftPanel.Controls.Add(lstPlaylists);
            leftPanel.Controls.Add(plBtnPanel);
            leftPanel.Controls.Add(lblPl);

            // Правая панель — треки плейлиста
            var rightPanel = new Panel { Dock = DockStyle.Fill };
            var lblTr = new Label
            {
                Text = "Треки плейлиста",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 28
            };

            dgvTracks = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvTracks.SelectionChanged += (s, e) => {
                if (dgvTracks.SelectedRows.Count > 0)
                    _selectedTrackId = Convert.ToInt32(dgvTracks.SelectedRows[0].Cells["Id"].Value);
            };
            dgvTracks.CellDoubleClick += (s, e) => PlayTrack();

            var trBtnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(5) };
            btnPlay = new Button { Text = "▶ Играть", Width = 100, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnRemoveTrack = new Button { Text = "🗑 Убрать", Width = 100, Height = 30, BackColor = Color.FromArgb(255, 199, 206) };
            btnPlay.Click += (s, e) => PlayTrack();
            btnRemoveTrack.Click += (s, e) => RemoveTrack();
            trBtnPanel.Controls.AddRange(new Control[] { btnPlay, btnRemoveTrack });

            rightPanel.Controls.Add(dgvTracks);
            rightPanel.Controls.Add(trBtnPanel);
            rightPanel.Controls.Add(lblTr);

            split.Panel1.Controls.Add(leftPanel);
            split.Panel2.Controls.Add(rightPanel);
            Controls.Add(split);
        }

        private void LoadPlaylists()
        {
            using var ctx = DbContextFactory.Create();
            var playlists = new PlaylistService(new PlaylistRepository(ctx))
                .GetUserPlaylists(Program.CurrentUser.Id).ToList();

            lstPlaylists.DisplayMember = "Name";
            lstPlaylists.ValueMember = "Id";
            lstPlaylists.DataSource = playlists;
            lstPlaylists.SelectedIndexChanged -= LstPlaylists_Changed;
            lstPlaylists.DataSource = playlists;
            // установить DisplayMember/ValueMember при необходимости
            lstPlaylists.SelectedIndexChanged += LstPlaylists_Changed;
        }

        private void LstPlaylists_Changed(object sender, EventArgs e)
        {
            if (lstPlaylists.SelectedValue == null) return;

            if (lstPlaylists.SelectedValue is int id)
            {
                _selectedPlaylistId = id;
            }
            else if (lstPlaylists.SelectedValue is MusicApp.Data.Models.Playlist pl)
            {
                _selectedPlaylistId = pl.Id;
            }
            else return;

            LoadTracks(_selectedPlaylistId);
        }

        private void LoadTracks(int playlistId)
        {
            using var ctx = DbContextFactory.Create();
            var pl = new PlaylistService(new PlaylistRepository(ctx))
                .GetById(playlistId);
            if (pl == null) return;

            // LINQ SelectMany для плейлиста
            var rows = pl.PlaylistTracks
                .OrderBy(pt => pt.Order)
                .SelectMany(pt => pt.Track.TrackArtists.Any()
                    ? pt.Track.TrackArtists.Select(ta => new
                    {
                        Id = pt.Track.Id,
                        Название = pt.Track.Title,
                        Исполнитель = ta.Artist.Name,
                        Альбом = pt.Track.Album?.Title,
                        Жанр = pt.Track.Genre?.Name,
                        Длительность = pt.Track.DurationFormatted,
                        Порядок = pt.Order
                    })
                    : new[] { new
            {
                Id           = pt.Track.Id,
                Название     = pt.Track.Title,
                Исполнитель  = "(не указан)",
                Альбом       = pt.Track.Album?.Title,
                Жанр         = pt.Track.Genre?.Name,
                Длительность = pt.Track.DurationFormatted,
                Порядок      = pt.Order
            }})
                .ToList();

            dgvTracks.DataSource = rows;
            if (dgvTracks.Columns.Contains("Id"))
                dgvTracks.Columns["Id"].Visible = false;
        }

        private void CreatePlaylist()
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название нового плейлиста:", "Создать плейлист", "");
            if (string.IsNullOrWhiteSpace(name)) return;

            using var ctx = DbContextFactory.Create();
            var (ok, error) = new PlaylistService(new PlaylistRepository(ctx))
                .Create(name.Trim(), Program.CurrentUser.Id);

            if (!ok)
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            LoadPlaylists();
        }

        private void RenamePlaylist()
        {
            if (_selectedPlaylistId < 0) return;
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Новое название:", "Переименовать", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            using var ctx = DbContextFactory.Create();
            var svc = new PlaylistService(new PlaylistRepository(ctx));
            var pl = svc.GetById(_selectedPlaylistId);
            svc.Rename(pl, name.Trim());
            LoadPlaylists();
        }

        private void DeletePlaylist()
        {
            if (_selectedPlaylistId < 0) return;
            if (MessageBox.Show("Удалить плейлист?", "", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using var ctx = DbContextFactory.Create();
            var svc = new PlaylistService(new PlaylistRepository(ctx));
            svc.Delete(svc.GetById(_selectedPlaylistId));
            _selectedPlaylistId = -1;
            dgvTracks.DataSource = null;
            LoadPlaylists();
        }

        private void RemoveTrack()
        {
            if (_selectedPlaylistId < 0 || _selectedTrackId < 0) return;
            using var ctx = DbContextFactory.Create();
            new PlaylistService(new PlaylistRepository(ctx))
                .RemoveTrack(_selectedPlaylistId, _selectedTrackId);
            LoadTracks(_selectedPlaylistId);
        }

        private void PlayTrack()
        {
            if (_selectedTrackId < 0) return;
            using var ctx = DbContextFactory.Create();
            var t = new TrackService(new TrackRepository(ctx)).GetById(_selectedTrackId);
            if (t == null || string.IsNullOrEmpty(t.FilePath)) { MessageBox.Show("Файл не указан."); return; }
            new FormPlayer(t).Show();
        }
    }
}