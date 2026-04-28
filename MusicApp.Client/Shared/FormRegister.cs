using System;
using System.Drawing;
using System.Windows.Forms;
using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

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
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Регистрация";
            Size = new Size(380, 310);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int lx = 20, cx = 140, cy = 20, gap = 38;

            // Вспомогательная функция для построения строк интерфейса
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
                Height = 25,
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(lblStatus); cy += 30;

            btnOk = new Button
            {
                Text = "Создать",
                Location = new Point(cx, cy),
                Width = 95,
                Height = 30,
                BackColor = Color.FromArgb(198, 239, 206),
                FlatStyle = FlatStyle.Flat
            };

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(cx + 105, cy),
                Width = 95,
                Height = 30,
                DialogResult = DialogResult.Cancel
            };

            btnOk.Click += BtnOk_Click;

            Controls.AddRange(new Control[] { btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            // 1. Валидация входных данных
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            {
                lblStatus.Text = "Логин должен быть не менее 3 символов.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                lblStatus.Text = "Пароль должен быть не менее 6 символов.";
                return;
            }

            if (password != confirm)
            {
                lblStatus.Text = "Пароли не совпадают.";
                return;
            }

            // 2. Попытка сохранения в БД
            try
            {
                using var ctx = DbContextFactory.Create();
                var userRepo = new UserRepository(ctx);

                // Проверка на уникальность логина
                if (userRepo.UsernameExists(username))
                {
                    lblStatus.Text = "Пользователь с таким логином уже существует.";
                    return;
                }

                // Создание объекта пользователя с хешированием пароля
                var user = new User
                {
                    Username = username,
                    PasswordHash = SecurityHelper.HashPassword(password),
                    Role = "User",
                    IsBlocked = false,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email
                };

                userRepo.Add(user);
                ctx.SaveChanges();

                // 3. Успешное завершение
                RegisteredUsername = username;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Сбор полной информации об ошибке (включая InnerExceptions)
                string fullError = ex.Message;
                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    fullError += $"\n\n→ {inner.Message}";
                    inner = inner.InnerException;
                }

                lblStatus.Text = "Ошибка базы данных!";
                MessageBox.Show(fullError, "Ошибка регистрации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}