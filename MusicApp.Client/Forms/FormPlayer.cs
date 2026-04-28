using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;
using MusicApp.Data.Models;

namespace MusicApp.Client
{
    public class FormPlayer : Form
    {
        private readonly Track _track;
        private SoundPlayer _soundPlayer;
        private Label lblTitle, lblArtist, lblStatus;
        private Button btnPlay, btnStop;
        private bool _isPlaying = false;

        public FormPlayer(Track track)
        {
            _track = track;
            Text = $"▶ {track.Title} — {track.ArtistsDisplay}";
            Size = new Size(480, 220);
            StartPosition = FormStartPosition.WindowsDefaultLocation;
            BuildUI();
        }

        private void BuildUI()
        {
            var info = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                Padding = new Padding(15, 10, 10, 5),
                BackColor = Color.FromArgb(240, 248, 255)
            };

            lblTitle = new Label
            {
                Text = _track.Title,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 10)
            };
            lblArtist = new Label
            {
                Text = $"{_track.ArtistsDisplay}  •  " +
                       $"{_track.Album?.Title}  •  " +
                       $"{_track.Genre?.Name}  •  " +
                       $"{_track.DurationFormatted}",
                AutoSize = true,
                Location = new Point(15, 40),
                ForeColor = Color.Gray
            };
            info.Controls.AddRange(new Control[] { lblTitle, lblArtist });

            lblStatus = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkBlue,
                Text = "Нажми ▶ для воспроизведения"
            };

            var ctrlPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(15, 8, 0, 0)
            };

            btnPlay = new Button
            {
                Text = "▶  Играть",
                Width = 120,
                Height = 36,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(198, 239, 206),
                FlatStyle = FlatStyle.Flat
            };
            btnStop = new Button
            {
                Text = "⏹  Стоп",
                Width = 110,
                Height = 36,
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat
            };

            // Кнопка открыть в системном плеере
            var btnExternal = new Button
            {
                Text = "🔗 Открыть внешний плеер",
                Width = 190,
                Height = 36,
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(10, 0, 0, 0)
            };

            btnPlay.Click += BtnPlay_Click;
            btnStop.Click += BtnStop_Click;
            btnExternal.Click += BtnExternal_Click;

            ctrlPanel.Controls.AddRange(
                new Control[] { btnPlay, btnStop, btnExternal });

            FormClosed += (s, e) => StopPlayer();

            Controls.Add(ctrlPanel);
            Controls.Add(lblStatus);
            Controls.Add(info);
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_track.FilePath) ||
                !File.Exists(_track.FilePath))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ Файл не найден: " + _track.FilePath;
                return;
            }

            // SoundPlayer работает только с .wav
            // Для mp3 используем Process.Start как запасной вариант
            string ext = Path.GetExtension(_track.FilePath).ToLower();

            if (ext == ".wav")
            {
                try
                {
                    StopPlayer();
                    _soundPlayer = new SoundPlayer(_track.FilePath);
                    _soundPlayer.Play();
                    _isPlaying = true;
                    lblStatus.ForeColor = Color.DarkGreen;
                    lblStatus.Text = $"▶ Воспроизводится: {_track.Title}";
                    btnPlay.Text = "▶  Играет...";
                    btnPlay.Enabled = false;
                }
                catch (Exception ex)
                {
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Text = "✗ Ошибка: " + ex.Message;
                }
            }
            else
            {
                // Для mp3/flac/m4a — открываем в системном плеере
                OpenInSystemPlayer();
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            StopPlayer();
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Text = "⏹ Остановлено";
            btnPlay.Text = "▶  Играть";
            btnPlay.Enabled = true;
        }

        private void BtnExternal_Click(object sender, EventArgs e)
        {
            OpenInSystemPlayer();
        }

        private void OpenInSystemPlayer()
        {
            if (string.IsNullOrEmpty(_track.FilePath) ||
                !File.Exists(_track.FilePath))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ Файл не найден: " + _track.FilePath;
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(_track.FilePath);
                lblStatus.ForeColor = Color.DarkGreen;
                lblStatus.Text = "✓ Открыто в системном плеере";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ Ошибка: " + ex.Message;
            }
        }

        private void StopPlayer()
        {
            try
            {
                _soundPlayer?.Stop();
                _soundPlayer?.Dispose();
                _soundPlayer = null;
                _isPlaying = false;
            }
            catch { }
        }
    }
}