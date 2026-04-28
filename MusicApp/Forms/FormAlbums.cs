using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Admin.Forms
{
    public class FormAlbums : Form
    {
        private DataGridView dgv;
        private TextBox txtTitle, txtYear;
        private ComboBox cmbArtist;
        private Button btnAdd, btnUpdate, btnDelete;
        private int _selectedId = -1;

        public FormAlbums()
        {
            Text = "💿 Альбомы";
            Size = new Size(750, 500);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI(); LoadCombos(); LoadData();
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
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtTitle.Text = row.Cells["Title"].Value?.ToString();
                txtYear.Text = row.Cells["Year"].Value?.ToString();
                var artId = row.Cells["ArtistId"].Value;
                if (artId != null) cmbArtist.SelectedValue = artId;
            };

            var editPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(5) };
            txtTitle = new TextBox { Width = 180 };
            txtYear = new TextBox { Width = 60 };
            cmbArtist = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            btnAdd = new Button { Text = "Добавить", Width = 90, Height = 28, BackColor = Color.FromArgb(198, 239, 206) };
            btnUpdate = new Button { Text = "Изменить", Width = 90, Height = 28 };
            btnDelete = new Button { Text = "Удалить", Width = 90, Height = 28, BackColor = Color.FromArgb(255, 199, 206) };
            btnAdd.Click += (s, e) => Save(false);
            btnUpdate.Click += (s, e) => Save(true);
            btnDelete.Click += (s, e) => Delete();

            editPanel.Controls.AddRange(new Control[] {
                new Label { Text="Название:", AutoSize=true, Margin=new Padding(0,6,3,0) }, txtTitle,
                new Label { Text="Год:",      AutoSize=true, Margin=new Padding(5,6,3,0) }, txtYear,
                new Label { Text="Исполнитель:", AutoSize=true, Margin=new Padding(5,6,3,0) }, cmbArtist,
                btnAdd, btnUpdate, btnDelete
            });

            Controls.Add(dgv); Controls.Add(editPanel);
        }

        private void LoadCombos()
        {
            using var ctx = DbContextFactory.Create();
            cmbArtist.DataSource = ctx.Artists.OrderBy(a => a.Name).ToList();
            cmbArtist.DisplayMember = "Name"; cmbArtist.ValueMember = "Id";
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            dgv.DataSource = ctx.Albums
                .Select(a => new { a.Id, a.Title, a.Year, ArtistId = a.ArtistId, Исполнитель = a.Artist.Name })
                .OrderBy(a => a.Исполнитель).ThenBy(a => a.Year).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
            if (dgv.Columns.Contains("ArtistId")) dgv.Columns["ArtistId"].Visible = false;
        }

        private void Save(bool update)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbArtist.SelectedValue == null) return;
            int.TryParse(txtYear.Text, out int year);
            using var ctx = DbContextFactory.Create();
            var repo = new BaseRepository<Album>(ctx);
            if (update)
            {
                if (_selectedId < 0) return;
                var a = repo.GetById(_selectedId);
                a.Title = txtTitle.Text.Trim(); a.Year = year;
                a.ArtistId = (int)cmbArtist.SelectedValue;
                repo.Update(a);
            }
            else
                repo.Add(new Album { Title = txtTitle.Text.Trim(), Year = year, ArtistId = (int)cmbArtist.SelectedValue });
            repo.SaveChanges(); LoadData();
        }

        private void Delete()
        {
            if (_selectedId < 0) return;
            if (MessageBox.Show("Удалить альбом?", "", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using var ctx = DbContextFactory.Create();
            var repo = new BaseRepository<Album>(ctx);
            repo.Delete(repo.GetById(_selectedId)); repo.SaveChanges();
            LoadData(); _selectedId = -1;
        }
    }
}