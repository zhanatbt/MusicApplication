using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Services;

namespace MusicApp.Admin.Forms
{
    public class FormUsers : Form
    {
        private DataGridView dgv;
        private Button btnBlock, btnUnblock, btnDelete, btnResetPwd, btnRefresh;
        private int _selectedId = -1;
        private string _selectedRole = "";

        public FormUsers()
        {
            Text = "👥 Пользователи";
            Size = new Size(800, 500);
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
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                _selectedRole = row.Cells["Role"].Value?.ToString();
                bool blocked = Convert.ToBoolean(row.Cells["IsBlocked"].Value);

                btnBlock.Enabled = !blocked && _selectedRole != "Admin";
                btnUnblock.Enabled = blocked && _selectedRole != "Admin";
                btnDelete.Enabled = _selectedRole != "Admin";
                btnResetPwd.Enabled = _selectedRole != "Admin";
            };

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                Padding = new Padding(5)
            };

            btnBlock = new Button { Text = "🔒 Заблокировать", Width = 150, Height = 34, BackColor = Color.FromArgb(255, 235, 156), Enabled = false };
            btnUnblock = new Button { Text = "🔓 Разблокировать", Width = 155, Height = 34, BackColor = Color.FromArgb(198, 239, 206), Enabled = false };
            btnDelete = new Button { Text = "🗑 Удалить", Width = 110, Height = 34, BackColor = Color.FromArgb(255, 199, 206), Enabled = false };
            btnResetPwd = new Button { Text = "🔑 Сбросить пароль", Width = 155, Height = 34, Enabled = false };
            btnRefresh = new Button { Text = "🔄 Обновить", Width = 110, Height = 34 };

            btnBlock.Click += (s, e) => SetBlocked(true);
            btnUnblock.Click += (s, e) => SetBlocked(false);
            btnDelete.Click += (s, e) => DeleteUser();
            btnResetPwd.Click += (s, e) => ResetPassword();
            btnRefresh.Click += (s, e) => LoadData();

            btnPanel.Controls.AddRange(new Control[]
                { btnBlock, btnUnblock, btnDelete, btnResetPwd, btnRefresh });

            Controls.Add(dgv);
            Controls.Add(btnPanel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            var svc = new UserService(ctx);
            dgv.DataSource = svc.GetAll().Select(u => new {
                u.Id,
                u.Username,
                u.Email,
                u.Role,
                u.IsBlocked,
                Статус = u.IsBlocked ? "🔒 Заблокирован" : "✓ Активен",
                Плейлистов = u.Playlists.Count,
                Заявок = u.Recommendations.Count
            }).ToList();

            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
            if (dgv.Columns.Contains("IsBlocked")) dgv.Columns["IsBlocked"].Visible = false;
            if (dgv.Columns.Contains("Role")) dgv.Columns["Role"].HeaderText = "Роль";

            // Подсветка заблокированных
            foreach (DataGridViewRow row in dgv.Rows)
            {
                bool blocked = row.Cells["Статус"].Value?.ToString()
                    .Contains("Заблокирован") == true;
                if (blocked)
                    row.DefaultCellStyle.ForeColor = Color.Gray;
            }

            _selectedId = -1;
            btnBlock.Enabled = btnUnblock.Enabled =
            btnDelete.Enabled = btnResetPwd.Enabled = false;
        }

        private void SetBlocked(bool block)
        {
            if (_selectedId < 0) return;
            string action = block ? "заблокировать" : "разблокировать";
            if (MessageBox.Show($"Вы уверены что хотите {action} пользователя?",
                "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using var ctx = DbContextFactory.Create();
            new UserService(ctx).SetBlocked(_selectedId, block);
            LoadData();
        }

        private void DeleteUser()
        {
            if (_selectedId < 0) return;
            if (MessageBox.Show(
                "Удалить пользователя? Все его плейлисты и заявки тоже удалятся.",
                "Подтверждение", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes) return;

            using var ctx = DbContextFactory.Create();
            var (ok, error) = new UserService(ctx).Delete(_selectedId);
            if (!ok) MessageBox.Show(error, "Ошибка");
            LoadData();
        }

        private void ResetPassword()
        {
            if (_selectedId < 0) return;
            string newPwd = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новый пароль для пользователя (мин. 6 символов):",
                "Сброс пароля", "");

            if (string.IsNullOrWhiteSpace(newPwd)) return;
            if (newPwd.Length < 6)
            {
                MessageBox.Show("Пароль слишком короткий (минимум 6 символов).");
                return;
            }

            using var ctx = DbContextFactory.Create();
            new UserService(ctx).ResetPassword(_selectedId, newPwd);
            MessageBox.Show("✓ Пароль успешно изменён.", "Готово");
        }
    }
}