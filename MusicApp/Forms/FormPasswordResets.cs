using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Services;

namespace MusicApp.Admin.Forms
{
    public class FormPasswordResets : Form
    {
        private DataGridView dgv;
        private TextBox txtNewPassword, txtAdminComment;
        private Button btnApprove, btnReject, btnRefresh;
        private Label lblDetail;

        public FormPasswordResets()
        {
            Text = "🔑 Заявки на восстановление пароля";
            Size = new Size(900, 550);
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
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                lblDetail.Text =
                    $"Логин: {row.Cells["Username"].Value}  |  " +
                    $"Email: {row.Cells["Email"].Value}  |  " +
                    $"Статус: {row.Cells["Status"].Value}  |  " +
                    $"Дата: {row.Cells["CreatedAt"].Value}";
            };

            lblDetail = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                ForeColor = Color.DarkBlue,
                Padding = new Padding(5, 5, 0, 0)
            };

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(5)
            };

            txtNewPassword = new TextBox { Width = 160, Height = 30 };
            txtAdminComment = new TextBox { Width = 200, Height = 30 };

            btnApprove = new Button
            {
                Text = "✅ Выполнить",
                Width = 120,
                Height = 36,
                BackColor = Color.FromArgb(198, 239, 206)
            };
            btnReject = new Button
            {
                Text = "❌ Отклонить",
                Width = 120,
                Height = 36,
                BackColor = Color.FromArgb(255, 199, 206)
            };
            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Width = 110,
                Height = 36
            };

            btnApprove.Click += (s, e) => Approve();
            btnReject.Click += (s, e) => Reject();
            btnRefresh.Click += (s, e) => LoadData();

            bottomPanel.Controls.AddRange(new Control[] {
                new Label {
                    Text = "Новый пароль:",
                    AutoSize = true,
                    Margin = new Padding(0, 10, 3, 0)
                },
                txtNewPassword,
                new Label {
                    Text = "Комментарий:",
                    AutoSize = true,
                    Margin = new Padding(8, 10, 3, 0)
                },
                txtAdminComment,
                btnApprove, btnReject, btnRefresh
            });

            Controls.Add(dgv);
            Controls.Add(lblDetail);
            Controls.Add(bottomPanel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            var svc = new PasswordResetService(ctx);
            dgv.DataSource = svc.GetAll().Select(r => new {
                r.Id,
                r.Username,
                r.Email,
                r.Status,
                r.AdminComment,
                r.CreatedAt
            }).ToList();

            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
            if (dgv.Columns.Contains("Status")) dgv.Columns["Status"].HeaderText = "Статус";
            if (dgv.Columns.Contains("AdminComment")) dgv.Columns["AdminComment"].HeaderText = "Комментарий";
            if (dgv.Columns.Contains("CreatedAt")) dgv.Columns["CreatedAt"].HeaderText = "Дата";

            // Подсветка статусов
            foreach (DataGridViewRow row in dgv.Rows)
            {
                var status = row.Cells["Status"].Value?.ToString();
                row.DefaultCellStyle.BackColor = status switch
                {
                    "Выполнена" => Color.FromArgb(198, 239, 206),
                    "Отклонена" => Color.FromArgb(255, 199, 206),
                    _ => Color.FromArgb(255, 235, 156)
                };
            }
        }

        private void Approve()
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Введите новый пароль для пользователя.");
                return;
            }

            using var ctx = DbContextFactory.Create();
            var (ok, error) = new PasswordResetService(ctx)
                .ApproveRequest(id, txtNewPassword.Text, txtAdminComment.Text);

            if (!ok) { MessageBox.Show(error, "Ошибка"); return; }

            MessageBox.Show("✓ Пароль изменён. Сообщите пользователю новый пароль.",
                "Готово");
            txtNewPassword.Clear();
            txtAdminComment.Clear();
            LoadData();
        }

        private void Reject()
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);

            using var ctx = DbContextFactory.Create();
            new PasswordResetService(ctx)
                .RejectRequest(id, txtAdminComment.Text);

            txtAdminComment.Clear();
            LoadData();
        }
    }
}