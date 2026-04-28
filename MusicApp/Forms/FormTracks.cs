using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;
using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;

namespace MusicApp.Admin.Forms
{
    public class FormTracks : Form
    {
        private DataGridView dgv;
        private TextBox txtTitle, txtFile, txtDuration;
        private CheckedListBox clbArtists;
        private ComboBox cmbAlbum, cmbGenre;
        private Button btnAdd, btnUpdate, btnDelete, btnBrowse;
        private int _selectedId = -1;

        public FormTracks()
        {
            Text = "🎵 Управление треками";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterParent;

            BuildUI();
            LoadCombos();
            LoadData();
        }

        // ... BuildUI и LoadCombos остаются без изменений (они у вас верные) ...

        private void BuildUI()
        {
            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
            dgv.SelectionChanged += Dgv_SelectionChanged;
            var editPanel = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 250, ColumnCount = 4, Padding = new Padding(10) };
            editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            txtTitle = new TextBox { Dock = DockStyle.Fill };
            txtDuration = new TextBox { Dock = DockStyle.Fill };
            txtFile = new TextBox { Dock = DockStyle.Fill };
            clbArtists = new CheckedListBox { Dock = DockStyle.Fill, CheckOnClick = true, BorderStyle = BorderStyle.FixedSingle };
            cmbAlbum = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGenre = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            btnBrowse = new Button { Text = "📁 Обзор...", Dock = DockStyle.Fill };
            btnBrowse.Click += BtnBrowse_Click;

            Label Lbl(string t) => new Label { Text = t, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            editPanel.Controls.Add(Lbl("Название:"), 0, 0); editPanel.Controls.Add(txtTitle, 1, 0);
            editPanel.Controls.Add(Lbl("Длительность (сек):"), 2, 0); editPanel.Controls.Add(txtDuration, 3, 0);
            editPanel.Controls.Add(Lbl("Исполнители:"), 0, 1); editPanel.Controls.Add(clbArtists, 1, 1); editPanel.SetRowSpan(clbArtists, 2);
            editPanel.Controls.Add(Lbl("Жанр:"), 2, 1); editPanel.Controls.Add(cmbGenre, 3, 1);
            editPanel.Controls.Add(Lbl("Альбом:"), 2, 2); editPanel.Controls.Add(cmbAlbum, 3, 2);
            editPanel.Controls.Add(Lbl("Файл:"), 0, 3); editPanel.Controls.Add(txtFile, 1, 3);
            editPanel.Controls.Add(btnBrowse, 2, 3);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(10), BackColor = Color.FromArgb(240, 240, 240) };
            btnAdd = new Button { Text = "Добавить", Width = 110, Height = 30, BackColor = Color.LightGreen };
            btnUpdate = new Button { Text = "Изменить", Width = 110, Height = 30 };
            btnDelete = new Button { Text = "Удалить", Width = 110, Height = 30, BackColor = Color.LightCoral };
            btnAdd.Click += (s, e) => AddTrack(); btnUpdate.Click += (s, e) => UpdateTrack(); btnDelete.Click += (s, e) => DeleteTrack();
            btnPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });

            Controls.Add(dgv); Controls.Add(editPanel); Controls.Add(btnPanel);
        }

        private void LoadCombos()
        {
            using var ctx = DbContextFactory.Create();
            clbArtists.DataSource = ctx.Artists.OrderBy(a => a.Name).ToList();
            clbArtists.DisplayMember = "Name"; clbArtists.ValueMember = "Id";
            cmbGenre.DataSource = ctx.Genres.OrderBy(g => g.Name).ToList();
            cmbGenre.DisplayMember = "Name"; cmbGenre.ValueMember = "Id";
            cmbAlbum.DataSource = ctx.Albums.OrderBy(a => a.Title).ToList();
            cmbAlbum.DisplayMember = "Title"; cmbAlbum.ValueMember = "Id";
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            var tracks = ctx.Tracks
                .Include(t => t.TrackArtists.Select(ta => ta.Artist))
                .Include(t => t.Album)
                .Include(t => t.Genre)
                .ToList()
                .Select(t => new {
                    t.Id,
                    Название = t.Title,
                    Исполнители = t.ArtistsDisplay, // Используем ваше свойство из модели
                    Альбом = t.Album?.Title ?? "—",
                    Жанр = t.Genre?.Name ?? "—",
                    Длительность = TimeSpan.FromSeconds(t.DurationSeconds).ToString(@"mm\:ss"),
                    t.FilePath
                }).ToList();

            dgv.DataSource = tracks;
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
            if (dgv.Columns.Contains("FilePath")) dgv.Columns["FilePath"].Visible = false;
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            _selectedId = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);

            using var ctx = DbContextFactory.Create();
            var t = ctx.Tracks.Include(tr => tr.TrackArtists).FirstOrDefault(tr => tr.Id == _selectedId);
            if (t == null) return;

            txtTitle.Text = t.Title;
            txtDuration.Text = t.DurationSeconds.ToString();
            txtFile.Text = t.FilePath;
            cmbGenre.SelectedValue = t.GenreId;
            cmbAlbum.SelectedValue = t.AlbumId ?? -1;

            for (int i = 0; i < clbArtists.Items.Count; i++)
            {
                var artist = (Artist)clbArtists.Items[i];
                clbArtists.SetItemChecked(i, t.TrackArtists.Any(ta => ta.ArtistId == artist.Id));
            }
        }

        private void AddTrack()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || clbArtists.CheckedItems.Count == 0) return;
            int.TryParse(txtDuration.Text, out int dur);

            try
            {
                using var ctx = DbContextFactory.Create();
                var track = new Track
                {
                    Title = txtTitle.Text.Trim(),
                    DurationSeconds = dur,
                    FilePath = txtFile.Text.Trim(),
                    GenreId = (int)cmbGenre.SelectedValue,
                    AlbumId = cmbAlbum.SelectedValue as int?,
                    TrackArtists = new List<TrackArtist>() // Используем вашу сущность
                };

                foreach (Artist selectedArtist in clbArtists.CheckedItems)
                {
                    track.TrackArtists.Add(new TrackArtist { ArtistId = selectedArtist.Id });
                }

                ctx.Tracks.Add(track);
                ctx.SaveChanges();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void UpdateTrack()
        {
            if (_selectedId < 0) return;
            try
            {
                using var ctx = DbContextFactory.Create();
                var existing = ctx.Tracks.Include(t => t.TrackArtists).FirstOrDefault(t => t.Id == _selectedId);
                if (existing == null) return;

                existing.Title = txtTitle.Text.Trim();
                int.TryParse(txtDuration.Text, out int dur);
                existing.DurationSeconds = dur;
                existing.FilePath = txtFile.Text.Trim();
                existing.GenreId = (int)cmbGenre.SelectedValue;
                existing.AlbumId = cmbAlbum.SelectedValue as int?;

                // Обновление связей многие-ко-многим через TrackArtists
                ctx.Set<TrackArtist>().RemoveRange(existing.TrackArtists);

                foreach (Artist selectedArtist in clbArtists.CheckedItems)
                {
                    existing.TrackArtists.Add(new TrackArtist { TrackId = existing.Id, ArtistId = selectedArtist.Id });
                }

                ctx.SaveChanges();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void DeleteTrack()
        {
            if (_selectedId < 0) return;
            if (MessageBox.Show("Удалить трек?", "Подтверждение",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using var ctx = DbContextFactory.Create();
                var svc = new TrackService(new TrackRepository(ctx));
                var track = svc.GetById(_selectedId);

                var (ok, error) = svc.DeleteTrack(track);
                if (!ok)
                {
                    MessageBox.Show(error, "Удаление невозможно",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoadData();
                _selectedId = -1;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Аудиофайлы|*.mp3;*.wav;*.flac;*.m4a|Все файлы|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK) txtFile.Text = ofd.FileName;
        }
    }
}