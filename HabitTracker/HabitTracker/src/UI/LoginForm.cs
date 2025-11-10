using System;
using System.Drawing;
using System.Windows.Forms;
using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.UI
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        private Panel panelMain;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private LinkLabel linkForgot;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
            ApplyModernStyle();

            // Отладочная информация
            System.Diagnostics.Debug.WriteLine("Форма входа инициализирована");
        }

        private void InitializeComponent()
        {
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Трекер Привычек - Вход";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Основная панель
            panelMain = new Panel
            {
                BackColor = Color.White,
                Size = new Size(350, 400),
                Location = new Point(25, 50),
                BorderStyle = BorderStyle.None
            };

            // Заголовок
            lblTitle = new Label
            {
                Text = "ТРЕКЕР ПРИВЫЧЕК",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Size = new Size(300, 40),
                Location = new Point(25, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Поле имени пользователя
            lblUsername = new Label
            {
                Text = "Имя пользователя:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 100),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 125),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241)
            };

            // Поле пароля
            lblPassword = new Label
            {
                Text = "Пароль:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 175),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 200),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241),
                PasswordChar = '•'
            };

            // Кнопка входа
            btnLogin = new Button
            {
                Text = "ВОЙТИ",
                Location = new Point(50, 260),
                Size = new Size(250, 40),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;

            // Кнопка регистрации
            btnRegister = new Button
            {
                Text = "ЗАРЕГИСТРИРОВАТЬСЯ",
                Location = new Point(50, 310),
                Size = new Size(250, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += btnRegister_Click;

            // Ссылка "Забыли пароль"
            linkForgot = new LinkLabel
            {
                Text = "Тестовые данные: admin / admin",
                Location = new Point(80, 355),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                LinkColor = Color.FromArgb(52, 152, 219)
            };
            linkForgot.Click += (s, e) =>
            {
                txtUsername.Text = "admin";
                txtPassword.Text = "admin";
            };

            // Добавление элементов на панель
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(lblUsername);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(lblPassword);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(btnLogin);
            panelMain.Controls.Add(btnRegister);
            panelMain.Controls.Add(linkForgot);

            // Добавление панели на форму
            this.Controls.Add(panelMain);

            // Настройка Enter для кнопки входа
            this.AcceptButton = btnLogin;
        }

        private void ApplyModernStyle()
        {
            // Стиль для текстовых полей
            foreach (Control control in panelMain.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Enter += (s, e) =>
                    {
                        textBox.BackColor = Color.FromArgb(220, 230, 240);
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                    };
                    textBox.Leave += (s, e) =>
                    {
                        textBox.BackColor = Color.FromArgb(236, 240, 241);
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                    };
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Попытка входа: {txtUsername.Text}");

                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    ShowMessage("Пожалуйста, введите имя пользователя и пароль.", "Ошибка ввода",
                        MessageBoxIcon.Warning);
                    return;
                }

                var user = _authService.Login(txtUsername.Text, txtPassword.Text);
                if (user != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Успешный вход! Админ: {user.IsAdmin}");

                    this.Hide();
                    Form nextForm;

                    if (user.IsAdmin)
                    {
                        System.Diagnostics.Debug.WriteLine("Открываем панель администратора");
                        nextForm = new AdminForm(user);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Открываем основную форму");
                        nextForm = new MainForm(user);
                    }

                    nextForm.Closed += (s, args) =>
                    {
                        System.Diagnostics.Debug.WriteLine("Форма закрыта, завершаем приложение");
                        this.Close();
                    };

                    nextForm.Show();
                }
                else
                {
                    ShowMessage("Неверное имя пользователя или пароль.", "Ошибка входа",
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при входе: {ex.Message}");
                ShowMessage($"Ошибка при входе: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                var registerForm = new RegisterForm(_authService);
                registerForm.ShowDialog();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при регистрации: {ex.Message}");
                ShowMessage($"Ошибка при регистрации: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
            }
        }

        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
    }

    public class RegisterForm : Form
    {
        private readonly AuthService _authService;

        private Panel panelMain;
        private Label lblTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkAdmin;
        private Button btnRegister;
        private Button btnCancel;

        public RegisterForm(AuthService authService)
        {
            _authService = authService;
            InitializeComponent();
            ApplyModernStyle();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Регистрация";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            panelMain = new Panel
            {
                BackColor = Color.White,
                Size = new Size(350, 350),
                Location = new Point(25, 25),
                BorderStyle = BorderStyle.None
            };

            lblTitle = new Label
            {
                Text = "СОЗДАНИЕ АККАУНТА",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Size = new Size(300, 35),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblUsername = new Label
            {
                Text = "Имя пользователя:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 70),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 95),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241)
            };

            var lblPassword = new Label
            {
                Text = "Пароль:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 140),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 165),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241),
                PasswordChar = '•'
            };

            var lblConfirm = new Label
            {
                Text = "Подтвердите пароль:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 210),
                AutoSize = true
            };

            txtConfirmPassword = new TextBox
            {
                Location = new Point(50, 235),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241),
                PasswordChar = '•'
            };

            chkAdmin = new CheckBox
            {
                Text = "Зарегистрировать как администратора",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 280),
                AutoSize = true
            };

            btnRegister = new Button
            {
                Text = "ЗАРЕГИСТРИРОВАТЬ",
                Location = new Point(50, 320),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += btnRegister_Click;

            btnCancel = new Button
            {
                Text = "ОТМЕНА",
                Location = new Point(200, 320),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += btnCancel_Click;

            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(lblUsername);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(lblPassword);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(lblConfirm);
            panelMain.Controls.Add(txtConfirmPassword);
            panelMain.Controls.Add(chkAdmin);
            panelMain.Controls.Add(btnRegister);
            panelMain.Controls.Add(btnCancel);

            this.Controls.Add(panelMain);
            this.AcceptButton = btnRegister;
            this.CancelButton = btnCancel;
        }

        private void ApplyModernStyle()
        {
            foreach (Control control in panelMain.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Enter += (s, e) => textBox.BackColor = Color.FromArgb(220, 230, 240);
                    textBox.Leave += (s, e) => textBox.BackColor = Color.FromArgb(236, 240, 241);
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Пароли не совпадают.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (txtUsername.Text.Length < 3)
                {
                    MessageBox.Show("Имя пользователя должно содержать минимум 3 символа.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_authService.Register(txtUsername.Text, txtPassword.Text, chkAdmin.Checked))
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Имя пользователя уже существует.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка регистрации: {ex.Message}");
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}