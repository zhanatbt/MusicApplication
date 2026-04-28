using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;

namespace MusicApp.Client
{
    public class FormSearch : Form
    {
        private TextBox txtQuery;
        private ComboBox cmbGenre, cmbArtist, cmbAlbum;
        private Button btnSearch, btnAddToPlaylist, btnPlay;
        private DataGridView dgv;
        private int _selectedTrackId = -1;

        public FormSearch()
        {
            Text = "🔍 Поиск треков"; Size = new Size(950, 580);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI(); LoadFilters();
        }

        private void BuildUI()
        {
            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(5)
            };

            txtQuery = new TextBox { Width = 220, Height = 28 };
            cmbGenre = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArtist = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAlbum = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            btnSearch = new Button { Text = "🔍 Найти", Width = 90, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnSearch.Click += (s, e) => DoSearch();

            topPanel.Controls.AddRange(new Control[] {
                new Label { Text="Поиск:", AutoSize=true, Margin=new Padding(0,8,3,0) }, txtQuery,
                new Label { Text="Жанр:",  AutoSize=true, Margin=new Padding(8,8,3,0) }, cmbGenre,
                new Label { Text="Исп.:",  AutoSize=true, Margin=new Padding(8,8,3,0) }, cmbArtist,
                new Label { Text="Альбом:",AutoSize=true, Margin=new Padding(8,8,3,0) }, cmbAlbum,
                btnSearch
            });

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
            dgv.CellDoubleClick += (s, e) => PlaySelected();

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                Padding = new Padding(5)
            };
            btnAddToPlaylist = new Button { Text = "➕ В плейлист", Width = 130, Height = 30 };
            btnPlay = new Button { Text = "▶ Воспроизвести", Width = 140, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnAddToPlaylist.Click += (s, e) => AddToPlaylist();
            btnPlay.Click += (s, e) => PlaySelected();
            btnPanel.Controls.AddRange(new Control[] { btnPlay, btnAddToPlaylist });

            Controls.Add(dgv);
            Controls.Add(btnPanel);
            Controls.Add(topPanel);
        }

        private void LoadFilters()
        {
            using var ctx = DbContextFactory.Create();

            var genres = ctx.Genres.OrderBy(g => g.Name).ToList();
            genres.Insert(0, new Data.Models.Genre { Id = 0, Name = "(все)" });
            cmbGenre.DataSource = genres; cmbGenre.DisplayMember = "Name"; cmbGenre.ValueMember = "Id";

            var artists = ctx.Artists.OrderBy(a => a.Name).ToList();
            artists.Insert(0, new Data.Models.Artist { Id = 0, Name = "(все)" });
            cmbArtist.DataSource = artists; cmbArtist.DisplayMember = "Name"; cmbArtist.ValueMember = "Id";

            var albums = ctx.Albums.OrderBy(a => a.Title).ToList();
            albums.Insert(0, new Data.Models.Album { Id = 0, Title = "(все)" });
            cmbAlbum.DataSource = albums; cmbAlbum.DisplayMember = "Title"; cmbAlbum.ValueMember = "Id";

            DoSearch();
        }

        private void DoSearch()
        {
            using var ctx = DbContextFactory.Create();
            var svc = new TrackService(new TrackRepository(ctx));

            int? genreId = (int)cmbGenre.SelectedValue == 0
                            ? null : (int?)((int)cmbGenre.SelectedValue);
            int? artistId = (int)cmbArtist.SelectedValue == 0
                            ? null : (int?)((int)cmbArtist.SelectedValue);
            int? albumId = (int)cmbAlbum.SelectedValue == 0
                            ? null : (int?)((int)cmbAlbum.SelectedValue);

            var tracks = svc.Search(txtQuery.Text, genreId, artistId, albumId);

            // LINQ SelectMany — каждый исполнитель в отдельной строке
            var rows = tracks
                .SelectMany(t => t.TrackArtists.Any()
                    ? t.TrackArtists.Select(ta => new
                    {
                        t.Id,
                        Название = t.Title,
                        Исполнитель = ta.Artist.Name,
                        Альбом = t.Album?.Title,
                        Жанр = t.Genre?.Name,
                        Длительность = t.DurationFormatted
                    })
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
                .ThenBy(r => r.Исполнитель)
                .ToList();

            dgv.DataSource = rows;
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;
        }

        private void AddToPlaylist()
        {
            if (_selectedTrackId < 0) return;
            using var ctx = DbContextFactory.Create();
            var playlists = new PlaylistService(new PlaylistRepository(ctx))
                .GetUserPlaylists(Program.CurrentUser.Id).ToList();

            if (!playlists.Any())
            {
                MessageBox.Show("У вас нет плейлистов. Создайте плейлист в разделе 'Мои плейлисты'.");
                return;
            }

            var picker = new FormPickPlaylist(playlists);
            if (picker.ShowDialog() == DialogResult.OK && picker.SelectedPlaylistId > 0)
            {
                new PlaylistService(new PlaylistRepository(
                    DbContextFactory.Create()))
                    .AddTrack(picker.SelectedPlaylistId, _selectedTrackId);
                MessageBox.Show("Трек добавлен в плейлист!");
            }
        }

        private void PlaySelected()
        {
            if (_selectedTrackId < 0) return;
            using var ctx = DbContextFactory.Create();
            var track = new TrackService(new TrackRepository(ctx)).GetById(_selectedTrackId);
            if (track == null || string.IsNullOrEmpty(track.FilePath))
            {
                MessageBox.Show("Файл трека не указан."); return;
            }
            new FormPlayer(track).Show();
        }
    }
}