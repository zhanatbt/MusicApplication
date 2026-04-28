using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;

namespace MusicApp.Client
{
    public class FormMyRecommendations : Form
    {
        private DataGridView dgv;
        private TextBox txtTrack, txtArtist, txtAlbum, txtComment;
        private Button btnSend, btnRefresh;

        public FormMyRecommendations()
        {
            Text = "📩 Мои рекомендации"; Size = new Size(800, 560);
            StartPosition = FormStartPosition.CenterParent;
            BuildUI(); LoadData();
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
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 160,
                ColumnCount = 2,
                Padding = new Padding(5)
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtTrack = new TextBox { Dock = DockStyle.Fill };
            txtArtist = new TextBox { Dock = DockStyle.Fill };
            txtAlbum = new TextBox { Dock = DockStyle.Fill };
            txtComment = new TextBox { Dock = DockStyle.Fill, Multiline = true };

            Label Lbl(string t) => new Label
            {
                Text = t,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };

            formPanel.Controls.Add(Lbl("Трек:")); formPanel.Controls.Add(txtTrack);
            formPanel.Controls.Add(Lbl("Исполнитель:")); formPanel.Controls.Add(txtArtist);
            formPanel.Controls.Add(Lbl("Альбом:")); formPanel.Controls.Add(txtAlbum);
            formPanel.Controls.Add(Lbl("Комментарий:")); formPanel.Controls.Add(txtComment);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(5) };
            btnSend = new Button { Text = "📩 Отправить заявку", Width = 160, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnRefresh = new Button { Text = "🔄 Обновить", Width = 110, Height = 30 };
            btnSend.Click += (s, e) => Send();
            btnRefresh.Click += (s, e) => LoadData();
            btnPanel.Controls.AddRange(new Control[] { btnSend, btnRefresh });

            Controls.Add(dgv);
            Controls.Add(formPanel);
            Controls.Add(btnPanel);
        }

        private void LoadData()
        {
            using var ctx = DbContextFactory.Create();
            var svc = new RecommendationService(new RecommendationRepository(ctx));
            dgv.DataSource = svc.GetByUser(Program.CurrentUser.Id).Select(r => new {
                r.TrackTitle,
                r.ArtistName,
                r.AlbumName,
                r.Status,
                r.AdminComment,
                r.CreatedAt
            }).ToList();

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

        private void Send()
        {
            if (string.IsNullOrWhiteSpace(txtTrack.Text))
            {
                MessageBox.Show("Введите название трека."); return;
            }
            using var ctx = DbContextFactory.Create();
            new RecommendationService(new RecommendationRepository(ctx))
                .Submit(Program.CurrentUser.Id, txtTrack.Text.Trim(),
                    txtArtist.Text.Trim(), txtAlbum.Text.Trim(), txtComment.Text.Trim());
            MessageBox.Show("Заявка отправлена!");
            txtTrack.Clear(); txtArtist.Clear(); txtAlbum.Clear(); txtComment.Clear();
            LoadData();
        }
    }
}