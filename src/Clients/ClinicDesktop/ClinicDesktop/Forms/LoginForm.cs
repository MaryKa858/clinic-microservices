using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class LoginForm : Form
    {
        private readonly ApiService _apiService;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnCancel;

        public User? CurrentUser { get; private set; }
        public string? JwtToken { get; private set; }

        public LoginForm(ApiService apiService)
        {
            _apiService = apiService;
            InitializeComponent();
            ApplyStyles();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Авторизация - Клиника";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Заголовок
            var headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(450, 80),
                BackColor = Color.FromArgb(44, 62, 80)
            };

            var titleLabel = new Label
            {
                Text = "Клиника",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);

            // Поля ввода
            var inputPanel = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(450, 200),
                Padding = new Padding(40, 30, 40, 20)
            };

            var lblUsername = new Label
            {
                Text = "Имя пользователя:",
                Location = new Point(40, 30),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 11)
            };

            txtUsername = new TextBox
            {
                Location = new Point(170, 30),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 11)
            };

            var lblPassword = new Label
            {
                Text = "Пароль:",
                Location = new Point(40, 70),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 11)
            };

            txtPassword = new TextBox
            {
                Location = new Point(170, 70),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●'
            };

            btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(130, 120),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(240, 120),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.Close();

            inputPanel.Controls.AddRange(new Control[] { lblUsername, txtUsername, lblPassword, txtPassword, btnLogin, btnCancel });

            // Подсказка
            var hintPanel = new Panel
            {
                Location = new Point(0, 280),
                Size = new Size(450, 40),
                BackColor = Color.FromArgb(236, 240, 241)
            };

            var hintLabel = new Label
            {
                Text = "Тестовые учетные данные:\nАдминистратор: admin / admin\nВрач: фамилия врача (например, Петров) / doctor",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            hintPanel.Controls.Add(hintLabel);

            this.Controls.Add(headerPanel);
            this.Controls.Add(inputPanel);
            this.Controls.Add(hintPanel);

            // Настройка обработки клавиш Enter
            this.AcceptButton = btnLogin;
            this.CancelButton = btnCancel;

            // Добавляем обработку нажатия Enter в полях ввода
            txtUsername.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnLogin.PerformClick();
            };

            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnLogin.PerformClick();
            };

            this.ResumeLayout(false);
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.White;

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;

            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Вход...";

            try
            {
                var result = await _apiService.LoginAsync(username, password);

                if (result != null && result.Success && result.User != null && !string.IsNullOrEmpty(result.Token))
                {
                    CurrentUser = result.User;
                    JwtToken = result.Token;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result?.Message ?? "Неверное имя пользователя или пароль",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Войти";
            }
        }
    }
}