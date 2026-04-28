using System;
using System.Drawing;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Services;

namespace MusicApp.Client
{
    public class FormForgotPassword : Form
    {
        private TextBox txtUsername, txtEmail;
        private Button btnSend, btnCancel;
        private Label lblStatus;

        public FormForgotPassword()
        {
            Text = "🔑 Восстановление пароля";
            Size = new Size(400, 260);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            int lx = 20, cx = 140, cy = 20, gap = 40;

            void AddRow(string label, Control ctrl, int y)
            {
                Controls.Add(new Label
                {
                    Text = label,
                    Location = new Point(lx, y + 4),
                    AutoSize = true
                });
                ctrl.Location = new Point(cx, y);
                ctrl.Width = 210;
                Controls.Add(ctrl);
            }

            Controls.Add(new Label
            {
                Text = "Укажи логин и email — администратор\nсвяжется с тобой и восстановит пароль.",
                Location = new Point(lx, cy),
                Size = new Size(350, 35),
                ForeColor = Color.DarkBlue
            });
            cy += 45;

            txtUsername = new TextBox();
            txtEmail = new TextBox();

            AddRow("Логин:", txtUsername, cy); cy += gap;
            AddRow("Email:", txtEmail, cy); cy += gap;

            lblStatus = new Label
            {
                Location = new Point(lx, cy),
                Width = 350,
                Height = 20,
                ForeColor = Color.Red
            };
            Controls.Add(lblStatus); cy += 28;

            btnSend = new Button
            {
                Text = "📩 Отправить заявку",
                Location = new Point(cx, cy),
                Width = 155,
                Height = 32,
                BackColor = Color.FromArgb(198, 239, 206)
            };
            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(cx + 165, cy),
                Width = 80,
                Height = 32,
                DialogResult = DialogResult.Cancel
            };

            btnSend.Click += BtnSend_Click;
            Controls.AddRange(new Control[] { btnSend, btnCancel });
            AcceptButton = btnSend;
            CancelButton = btnCancel;
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblStatus.Text = "Заполните все поля.";
                return;
            }

            using var ctx = DbContextFactory.Create();
            var (ok, error) = new PasswordResetService(ctx)
                .SubmitRequest(txtUsername.Text.Trim(), txtEmail.Text.Trim());

            if (!ok)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ " + error;
                return;
            }

            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Text = "✓ Заявка отправлена!";
            btnSend.Enabled = false;

            MessageBox.Show(
                "Заявка отправлена администратору.\n" +
                "После обработки вам сообщат новый пароль.",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}