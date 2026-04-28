using MusicApp.Client;
using MusicApp.Data;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;
using MusicApp.Data.Services;
using System;
using System.Configuration; // Для ConfigurationManager
using System.Data.SqlClient; // Стандарт для .NET Framework
using System.Drawing;
using System.Windows.Forms;

namespace MusicApp.Shared
{
    public class FormLogin : Form
    {
        private TextBox txtServer, txtDatabase, txtUsername, txtPassword;
        private Button btnLogin, btnRegister;
        private Label lblStatus;
        private CheckBox chkWinAuth;
        public User LoggedInUser { get; private set; }

        public FormLogin()
        {
            Text = "🎵 MusicApp — Вход";
            Size = new Size(420, 420);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BuildUI();
            LoadSavedConnection();
        }

        private void BuildUI()
        {
            int lx = 20, cx = 160, cy = 15, gap = 38;

            void AddRow(string label, Control ctrl, int y)
            {
                Controls.Add(new Label
                {
                    Text = label,
                    Location = new Point(lx, y + 4),
                    AutoSize = true
                });
                ctrl.Location = new Point(cx, y);
                ctrl.Width = 220;
                Controls.Add(ctrl);
            }
            
            // --- Подключение ---
            Controls.Add(new Label { Text = "─── Подключение к БД ───", Location = new Point(lx, cy), AutoSize = true, ForeColor = Color.Gray }); cy += 25;
            txtServer = new TextBox { Text = "(local)" };
            txtDatabase = new TextBox { Text = "MusicAppDB" };
            chkWinAuth = new CheckBox { Text = "Windows Auth", Width = 220, Checked = true };
            AddRow("Сервер:", txtServer, cy); cy += gap;
            AddRow("БД:", txtDatabase, cy); cy += gap;
            chkWinAuth.Location = new Point(cx, cy);
            Controls.Add(chkWinAuth); cy += gap;

            // --- Авторизация ---
            Controls.Add(new Label { Text = "─── Авторизация ───", Location = new Point(lx, cy), AutoSize = true, ForeColor = Color.Gray }); cy += 25;
            txtUsername = new TextBox();
            txtPassword = new TextBox { PasswordChar = '*' };
            AddRow("Логин:", txtUsername, cy); cy += gap;
            AddRow("Пароль:", txtPassword, cy); cy += gap;

            lblStatus = new Label { Location = new Point(lx, cy), Width = 370, Height = 20, ForeColor = Color.Gray, Text = "Введите данные для входа" };
            Controls.Add(lblStatus); cy += 25;

            btnLogin = new Button { Text = "Войти", Location = new Point(cx, cy), Width = 100, Height = 32, BackColor = Color.FromArgb(198, 239, 206) };
            btnRegister = new Button { Text = "Регистрация", Location = new Point(cx + 110, cy), Width = 110, Height = 32 };
            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            Controls.AddRange(new Control[] { btnLogin, btnRegister });
            AcceptButton = btnLogin;

            // В BuildUI добавь кнопку под btnRegister:
            var btnForgot = new Button
            {
                Text = "Забыли пароль?",
                Location = new Point(lx, cy + 40),
                Width = 150,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.DarkBlue
            };
            btnForgot.Click += (s, e) =>
            {
                // Сначала проверяем подключение
                try
                {
                    DbContextFactory.Configure(BuildConnectionString());
                    DbContextFactory.InitializeDatabase();
                }
                catch
                {
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Text = "✗ Нет подключения к БД.";
                    return;
                }
                new FormForgotPassword().ShowDialog();
            };
            Controls.Add(btnForgot);
        }

        private string BuildConnectionString()
        {
            // ИСПОЛЬЗУЕМ System.Data.SqlClient
            var b = new SqlConnectionStringBuilder
            {
                DataSource = txtServer.Text.Trim(),
                InitialCatalog = txtDatabase.Text.Trim(),
                IntegratedSecurity = chkWinAuth.Checked,
                // Для EF6 обычно не требуется TrustServerCertificate в билдере, 
                // но если сервер требует SSL, можно добавить вручную в строку
            };
            return b.ConnectionString;
        }

        private void LoadSavedConnection()
        {
            try
            {
                string cs = ConfigurationManager.AppSettings["ConnectionString"];
                if (!string.IsNullOrWhiteSpace(cs))
                {
                    var b = new SqlConnectionStringBuilder(cs);
                    txtServer.Text = b.DataSource;
                    txtDatabase.Text = b.InitialCatalog;
                    chkWinAuth.Checked = b.IntegratedSecurity;
                }
            }
            catch { }
        }

        private void CheckDatabase()
        {
            string cs = BuildConnectionString();
            DbContextFactory.Configure(cs);
            using (var ctx = DbContextFactory.Create())
            {
                // В EF6 вместо EnsureCreated используется CreateIfNotExists
                if (!ctx.Database.Exists())
                {
                    ctx.Database.Create();
                }
            }
            SaveConnection(cs);
        }

        private void SaveConnection(string cs)
        {
            try
            {
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                if (config.AppSettings.Settings["ConnectionString"] != null)
                    config.AppSettings.Settings["ConnectionString"].Value = cs;
                else
                    config.AppSettings.Settings.Add("ConnectionString", cs);
                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
            catch { }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string cs = BuildConnectionString();
                DbContextFactory.Configure(cs);
                DbContextFactory.InitializeDatabase();
                SaveConnection(cs);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ Нет подключения: " + ex.Message;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Введите логин.";
                return;
            }

            using var context = DbContextFactory.Create();
            var authService = new AuthService(new UserRepository(context));

            // Показываем конкретную причину ошибки
            string error = authService.GetLoginError(
                txtUsername.Text.Trim(), txtPassword.Text);

            if (error != null)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ " + error;
                return;
            }

            LoggedInUser = authService.Login(
                txtUsername.Text.Trim(), txtPassword.Text);

            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = $"✓ Добро пожаловать, {LoggedInUser.Username}!";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                CheckDatabase();
                var regForm = new FormRegister();
                if (regForm.ShowDialog() == DialogResult.OK)
                {
                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = "✓ Аккаунт создан! Войдите.";
                    txtUsername.Text = regForm.RegisteredUsername;
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ Ошибка: " + ex.Message;
            }
        }
    }
}