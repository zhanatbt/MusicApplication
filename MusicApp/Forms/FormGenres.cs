using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Admin.Forms
{
    public class FormGenres : Form
    {
        private DataGridView dgv;
        private TextBox txtName;
        private Button btnAdd, btnUpdate, btnDelete;
        private int _selectedId = -1;

        public FormGenres()
        {
            Text = "🎸 Жанры"; Size = new Size(400, 400);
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
                if (dgv.SelectedRows.Count == 0) return;
                _selectedId = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                txtName.Text = dgv.SelectedRows[0].Cells["Name"].Value?.ToString();
            };

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(5) };
            txtName = new TextBox { Width = 160 };
            btnAdd = new Button { Text = "Добавить", Width = 90, Height = 28, BackColor = Color.FromArgb(198, 239, 206) };
            btnUpdate = new Button { Text = "Изменить", Width = 90, Height = 28 };
            btnDelete = new Button { Text = "Удалить", Width = 90, Height = 28, BackColor = Color.FromArgb(255, 199, 206) };
            btnAdd.Click += (s, e) => Save(false);
            btnUpdate.Click += (s, e) => Save(true);
            btnDelete.Click += (s, e) => Delete();
            panel.Controls.AddRange(new Control[] {
                new Label { Text="Жанр:", AutoSize=true, Margin=new Padding(0,6,3,0) },
                txtName, btnAdd, btnUpdate, btnDelete
            });
            Controls.Add(dgv); Controls.Add(panel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            dgv.DataSource = ctx.Genres.OrderBy(g => g.Name)
                .Select(g => new { g.Id, g.Name }).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
        }

        private void Save(bool update)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) return;
            using var ctx = DbContextFactory.Create();
            var repo = new BaseRepository<Genre>(ctx);
            if (update)
            {
                if (_selectedId < 0) return;
                var g = repo.GetById(_selectedId);
                g.Name = txtName.Text.Trim(); repo.Update(g);
            }
            else repo.Add(new Genre { Name = txtName.Text.Trim() });
            repo.SaveChanges(); LoadData();
        }

        private void Delete()
        {
            if (_selectedId < 0) return;
            if (MessageBox.Show("Удалить жанр?", "", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using var ctx = DbContextFactory.Create();
            var repo = new BaseRepository<Genre>(ctx);
            try { repo.Delete(repo.GetById(_selectedId)); repo.SaveChanges(); }
            catch { MessageBox.Show("Нельзя удалить — есть треки с этим жанром."); }
            LoadData(); _selectedId = -1;
        }
    }
}