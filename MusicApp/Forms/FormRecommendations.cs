using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;

namespace MusicApp.Admin.Forms
{
    public class FormRecommendations : Form
    {
        private DataGridView dgv;
        private TextBox txtAdminComment;
        private Button btnAccept, btnReject, btnRefresh;
        private Label lblDetail;

        public FormRecommendations()
        {
            Text = "📩 Заявки пользователей"; Size = new Size(900, 560);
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
                var row = dgv.SelectedRows[0];
                lblDetail.Text =
                    $"Трек: {row.Cells["TrackTitle"].Value}  |  " +
                    $"Исполнитель: {row.Cells["ArtistName"].Value}  |  " +
                    $"Альбом: {row.Cells["AlbumName"].Value}  |  " +
                    $"Комментарий: {row.Cells["Comment"].Value}";
            };

            lblDetail = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                ForeColor = Color.DarkBlue,
                Padding = new Padding(5, 5, 0, 0)
            };

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                Padding = new Padding(5)
            };

            txtAdminComment = new TextBox { Width = 300, Height = 28 };
            btnAccept = new Button { Text = "✅ Принять", Width = 110, Height = 32, BackColor = Color.FromArgb(198, 239, 206) };
            btnReject = new Button { Text = "❌ Отклонить", Width = 110, Height = 32, BackColor = Color.FromArgb(255, 199, 206) };
            btnRefresh = new Button { Text = "🔄 Обновить", Width = 100, Height = 32 };

            btnAccept.Click += (s, e) => HandleRec(true);
            btnReject.Click += (s, e) => HandleRec(false);
            btnRefresh.Click += (s, e) => LoadData();

            bottomPanel.Controls.AddRange(new Control[] {
                new Label { Text="Комментарий:", AutoSize=true, Margin=new Padding(0,8,3,0) },
                txtAdminComment, btnAccept, btnReject, btnRefresh
            });

            Controls.Add(dgv);
            Controls.Add(lblDetail);
            Controls.Add(bottomPanel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            var svc = new RecommendationService(new RecommendationRepository(ctx));
            dgv.DataSource = svc.GetAll().Select(r => new {
                r.Id,
                Пользователь = r.User?.Username,
                r.TrackTitle,
                r.ArtistName,
                r.AlbumName,
                r.Comment,
                r.Status,
                r.AdminComment,
                r.CreatedAt
            }).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;

            // Подсветка статусов
            foreach (DataGridViewRow row in dgv.Rows)
            {
                var status = row.Cells["Status"].Value?.ToString();
                row.DefaultCellStyle.BackColor = status switch
                {
                    "Принята" => Color.FromArgb(198, 239, 206),
                    "Отклонена" => Color.FromArgb(255, 199, 206),
                    _ => Color.FromArgb(255, 235, 156)
                };
            }
        }

        private void HandleRec(bool accept)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            using var ctx = DbContextFactory.Create();
            var svc = new RecommendationService(new RecommendationRepository(ctx));
            var rec = ctx.Recommendations.Find(id);
            if (rec == null) return;
            if (accept) svc.Accept(rec, txtAdminComment.Text);
            else svc.Reject(rec, txtAdminComment.Text);
            LoadData();
        }
    }
}