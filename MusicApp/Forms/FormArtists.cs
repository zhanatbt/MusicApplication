using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Admin.Forms
{
    public class FormArtists : Form
    {
        private DataGridView dgv;
        private TextBox txtName, txtBio, txtCountry;
        private Button btnAdd, btnUpdate, btnDelete;
        private int _selectedId = -1;

        public FormArtists()
        {
            Text = "🎤 Исполнители";
            Size = new Size(750, 520);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI();
            LoadData();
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
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtBio.Text = row.Cells["Bio"].Value?.ToString();
                txtCountry.Text = row.Cells["Country"].Value?.ToString();
            };

            var editPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 120,
                ColumnCount = 2,
                Padding = new Padding(5)
            };
            editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtName = new TextBox { Dock = DockStyle.Fill };
            txtBio = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 50 };
            txtCountry = new TextBox { Dock = DockStyle.Fill };

            Label Lbl(string t) => new Label
            {
                Text = t,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };

            editPanel.Controls.Add(Lbl("Имя:")); editPanel.Controls.Add(txtName);
            editPanel.Controls.Add(Lbl("Страна:")); editPanel.Controls.Add(txtCountry);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(5) };
            btnAdd = new Button { Text = "Добавить", Width = 100, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnUpdate = new Button { Text = "Изменить", Width = 100, Height = 30 };
            btnDelete = new Button { Text = "Удалить", Width = 100, Height = 30, BackColor = Color.FromArgb(255, 199, 206) };
            btnAdd.Click += (s, e) => Save(false);
            btnUpdate.Click += (s, e) => Save(true);
            btnDelete.Click += (s, e) => Delete();
            btnPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });

            Controls.Add(dgv);
            Controls.Add(editPanel);
            Controls.Add(btnPanel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            dgv.DataSource = ctx.Artists
                .OrderBy(a => a.Name)
                .Select(a => new { a.Id, a.Name, a.Country, a.Bio })
                .ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
        }

        private void Save(bool update)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) return;
            using var ctx = DbContextFactory.Create();
            var repo = new BaseRepository<Artist>(ctx);
            if (update)
            {
                if (_selectedId < 0) return;
                var a = repo.GetById(_selectedId);
                a.Name = txtName.Text.Trim(); a.Country = txtCountry.Text.Trim(); a.Bio = txtBio.Text.Trim();
                repo.Update(a);
            }
            else
                repo.Add(new Artist { Name = txtName.Text.Trim(), Country = txtCountry.Text.Trim(), Bio = txtBio.Text.Trim() });
            repo.SaveChanges();
            LoadData();
        }

        private void Delete()
        {
            if (_selectedId < 0) return;
            if (MessageBox.Show("Удалить исполнителя?", "", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            using var ctx = DbContextFactory.Create();
            var repo = new BaseRepository<Artist>(ctx);
            repo.Delete(repo.GetById(_selectedId));
            repo.SaveChanges();
            LoadData(); _selectedId = -1;
        }
    }
}