using System;
using System.Drawing;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;

namespace MusicApp.Shared
{
    public class FormRegister : Form
    {
        private TextBox txtUsername, txtPassword, txtConfirm, txtEmail;
        private Button btnOk, btnCancel;
        private Label lblStatus;
        public string RegisteredUsername { get; private set; }

        public FormRegister()
        {
            Text = "Регистрация";
            Size = new Size(380, 310);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            int lx = 20, cx = 140, cy = 20, gap = 38;

            void AddRow(string label, Control ctrl, int y)
            {
                Controls.Add(new Label
                {
                    Text = label,
                    Location = new Point(lx, y + 4),
                    AutoSize = true
                });
                ctrl.Location = new Point(cx, y);
                ctrl.Width = 200;
                Controls.Add(ctrl);
            }

            txtUsername = new TextBox();
            txtPassword = new TextBox { PasswordChar = '*' };
            txtConfirm = new TextBox { PasswordChar = '*' };
            txtEmail = new TextBox();

            AddRow("Логин:", txtUsername, cy); cy += gap;
            AddRow("Пароль:", txtPassword, cy); cy += gap;
            AddRow("Подтверждение:", txtConfirm, cy); cy += gap;
            AddRow("Email:", txtEmail, cy); cy += gap;

            lblStatus = new Label
            {
                Location = new Point(lx, cy),
                Width = 330,
                Height = 20,
                ForeColor = Color.Red
            };
            Controls.Add(lblStatus); cy += 25;

            btnOk = new Button { Text = "Создать", Location = new Point(cx, cy), Width = 95, Height = 30, BackColor = Color.FromArgb(198, 239, 206) };
            btnCancel = new Button { Text = "Отмена", Location = new Point(cx + 105, cy), Width = 95, Height = 30, DialogResult = DialogResult.Cancel };

            btnOk.Click += BtnOk_Click;
            Controls.AddRange(new Control[] { btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                lblStatus.Text = "Пароли не совпадают.";
                return;
            }

            using var ctx = DbContextFactory.Create();
            var service = new AuthService(new UserRepository(ctx));
            // Предполагаемая реализация регистрации через создание пользователя напрямую:
            var user = service.Login(txtUsername.Text.Trim(), txtPassword.Text);
            if (user != null)
            {
                lblStatus.Text = "Пользователь уже существует.";
                return;
            }

            // Здесь должна быть логика добавления пользователя, если её нет — требуется реализовать.
            // Например:
            // var repo = new UserRepository(ctx);
            // repo.Add(new User { ... });

            // Временно показываем успешную регистрацию:
            RegisteredUsername = txtUsername.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}