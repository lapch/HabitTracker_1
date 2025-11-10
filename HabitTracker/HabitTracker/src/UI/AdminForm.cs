using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.UI
{
    public partial class AdminForm : Form
    {
        private readonly User _currentUser;
        private readonly AuthService _authService;
        private readonly HabitService _habitService;
        private List<Habit> _allHabits;
        private List<User> _allUsers;

        private Panel panelHeader;
        private Panel panelMain;
        private Label lblTitle;
        private ComboBox cmbUsers;
        private ListView listViewHabits;
        private Button btnEditHabit;
        private Button btnDeleteHabit;
        private Button btnRefresh;
        private Button btnDeleteUser;
        private Label lblStats;

        public AdminForm(User user)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Инициализация AdminForm...");

                _currentUser = user;
                _authService = new AuthService();
                _habitService = new HabitService();

                InitializeComponent();
                LoadUsers();
                LoadAllHabits();

                System.Diagnostics.Debug.WriteLine("AdminForm успешно инициализирован");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка инициализации AdminForm: {ex.Message}");
                MessageBox.Show($"Ошибка при открытии панели администратора: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void InitializeComponent()
        {
            try
            {
                this.Size = new Size(1000, 700);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.Text = $"Панель администратора - {_currentUser.Username}";
                this.BackColor = Color.FromArgb(240, 245, 249);
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.MaximizeBox = false;

                // Панель заголовка
                panelHeader = new Panel
                {
                    BackColor = Color.FromArgb(231, 76, 60),
                    Size = new Size(980, 100),
                    Location = new Point(10, 10),
                    BorderStyle = BorderStyle.None
                };

                lblTitle = new Label
                {
                    Text = "ПАНЕЛЬ АДМИНИСТРАТОРА",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(20, 20),
                    AutoSize = true
                };

                lblStats = new Label
                {
                    Text = "Загрузка статистики...",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.White,
                    Location = new Point(20, 50),
                    AutoSize = true
                };

                var lblFilter = new Label
                {
                    Text = "Фильтр по пользователю:",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.White,
                    Location = new Point(400, 25),
                    AutoSize = true
                };

                cmbUsers = new ComboBox
                {
                    Location = new Point(580, 22),
                    Size = new Size(200, 30),
                    Font = new Font("Segoe UI", 9),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    BackColor = Color.White
                };
                cmbUsers.SelectedIndexChanged += cmbUsers_SelectedIndexChanged;

                panelHeader.Controls.Add(lblTitle);
                panelHeader.Controls.Add(lblStats);
                panelHeader.Controls.Add(lblFilter);
                panelHeader.Controls.Add(cmbUsers);

                // Основная панель
                panelMain = new Panel
                {
                    BackColor = Color.White,
                    Size = new Size(980, 580),
                    Location = new Point(10, 100),
                    BorderStyle = BorderStyle.None
                };

                // Список привычек
                listViewHabits = new ListView
                {
                    View = View.Details,
                    FullRowSelect = true,
                    GridLines = false,
                    Location = new Point(20, 20),
                    Size = new Size(940, 450),
                    Font = new Font("Segoe UI", 9),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(250, 250, 250)
                };

                // Колонки
                listViewHabits.Columns.Add("Пользователь", 120);
                listViewHabits.Columns.Add("Привычка", 150);
                listViewHabits.Columns.Add("Описание", 250);
                listViewHabits.Columns.Add("Создана", 100);
                listViewHabits.Columns.Add("Выполнено раз", 100);
                listViewHabits.Columns.Add("Последнее выполнение", 120);

                // Кнопки
                btnEditHabit = CreateButton("✏️ РЕДАКТИРОВАТЬ", Color.FromArgb(241, 196, 15), new Point(20, 490), 150);
                btnEditHabit.Click += btnEditHabit_Click;

                btnDeleteHabit = CreateButton("🗑️ УДАЛИТЬ ПРИВЫЧКУ", Color.FromArgb(231, 76, 60), new Point(180, 490), 160);
                btnDeleteHabit.Click += btnDeleteHabit_Click;

                btnDeleteUser = CreateButton("👤 УДАЛИТЬ ПОЛЬЗОВАТЕЛЯ", Color.FromArgb(192, 57, 43), new Point(350, 490), 180);
                btnDeleteUser.Click += btnDeleteUser_Click;

                btnRefresh = CreateButton("🔄 ОБНОВИТЬ", Color.FromArgb(52, 152, 219), new Point(540, 490), 120);
                btnRefresh.Click += btnRefresh_Click;

                // Добавление элементов на основную панель
                panelMain.Controls.Add(listViewHabits);
                panelMain.Controls.Add(btnEditHabit);
                panelMain.Controls.Add(btnDeleteHabit);
                panelMain.Controls.Add(btnDeleteUser);
                panelMain.Controls.Add(btnRefresh);

                // Добавление панелей на форму
                this.Controls.Add(panelHeader);
                this.Controls.Add(panelMain);

                System.Diagnostics.Debug.WriteLine("Компоненты AdminForm инициализированы");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка инициализации компонентов: {ex.Message}");
                throw;
            }
        }

        private Button CreateButton(string text, Color backColor, Point location, int width)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = new Size(width, 35),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadUsers()
        {
            try
            {
                _allUsers = _authService.GetAllUsers();
                cmbUsers.Items.Clear();
                cmbUsers.Items.Add("Все пользователи");

                foreach (var user in _allUsers)
                {
                    cmbUsers.Items.Add(user.Username);
                }

                cmbUsers.SelectedIndex = 0;
                System.Diagnostics.Debug.WriteLine($"Загружено пользователей: {_allUsers.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователей: {ex.Message}");
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllHabits()
        {
            try
            {
                _allHabits = _habitService.GetAllHabits();
                FilterHabits();
                UpdateStats();
                System.Diagnostics.Debug.WriteLine($"Загружено привычек: {_allHabits.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки привычек: {ex.Message}");
                MessageBox.Show($"Ошибка загрузки привычек: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStats()
        {
            try
            {
                var totalUsers = _allUsers.Count;
                var totalHabits = _allHabits.Count;
                var totalCompletions = _allHabits.Sum(h => h.CompletedDates.Count);

                lblStats.Text = $"Пользователей: {totalUsers} | Привычек: {totalHabits} | Выполнений: {totalCompletions}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка обновления статистики: {ex.Message}");
                lblStats.Text = "Ошибка загрузки статистики";
            }
        }

        private void FilterHabits()
        {
            try
            {
                listViewHabits.Items.Clear();
                var filteredHabits = _allHabits;

                if (cmbUsers.SelectedIndex > 0)
                {
                    var selectedUser = cmbUsers.SelectedItem.ToString();
                    filteredHabits = _allHabits.Where(h => h.Username == selectedUser).ToList();
                }

                foreach (var habit in filteredHabits)
                {
                    var lastCompleted = habit.CompletedDates.Count > 0
                        ? habit.CompletedDates.Max().ToShortDateString()
                        : "Никогда";

                    var item = new ListViewItem(habit.Username);
                    item.SubItems.Add(habit.Title);
                    item.SubItems.Add(habit.Description.Length > 60 ? habit.Description.Substring(0, 57) + "..." : habit.Description);
                    item.SubItems.Add(habit.CreatedAt.ToShortDateString());
                    item.SubItems.Add(habit.CompletedDates.Count.ToString());
                    item.SubItems.Add(lastCompleted);
                    item.Tag = habit.Id;

                    // Цветовое кодирование по пользователю
                    var userIndex = _allUsers.FindIndex(u => u.Username == habit.Username);
                    if (userIndex % 3 == 0)
                        item.BackColor = Color.FromArgb(220, 240, 255);
                    else if (userIndex % 3 == 1)
                        item.BackColor = Color.FromArgb(255, 240, 220);
                    else
                        item.BackColor = Color.FromArgb(220, 255, 220);

                    listViewHabits.Items.Add(item);
                }

                System.Diagnostics.Debug.WriteLine($"Отфильтровано привычек: {filteredHabits.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка фильтрации привычек: {ex.Message}");
                MessageBox.Show($"Ошибка фильтрации привычек: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterHabits();
        }

        private void btnEditHabit_Click(object sender, EventArgs e)
        {
            try
            {
                if (listViewHabits.SelectedItems.Count == 0)
                {
                    ShowMessage("Пожалуйста, выберите привычку для редактирования.", "Информация",
                        MessageBoxIcon.Information);
                    return;
                }

                var habitId = listViewHabits.SelectedItems[0].Tag.ToString();
                var habit = _allHabits.FirstOrDefault(h => h.Id == habitId);

                if (habit != null)
                {
                    var habitForm = new HabitForm(habit);
                    if (habitForm.ShowDialog() == DialogResult.OK)
                    {
                        _habitService.UpdateHabit(habitForm.Habit);
                        LoadAllHabits();
                        ShowMessage("Привычка успешно обновлена!", "Успех", MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка редактирования привычки: {ex.Message}");
                ShowMessage($"Ошибка редактирования привычки: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
            }
        }

        private void btnDeleteHabit_Click(object sender, EventArgs e)
        {
            try
            {
                if (listViewHabits.SelectedItems.Count == 0)
                {
                    ShowMessage("Пожалуйста, выберите привычку для удаления.", "Информация",
                        MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show("Вы уверены, что хотите удалить эту привычку?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    var habitId = listViewHabits.SelectedItems[0].Tag.ToString();
                    _habitService.DeleteHabit(habitId);
                    LoadAllHabits();
                    ShowMessage("Привычка успешно удалена!", "Успех", MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка удаления привычки: {ex.Message}");
                ShowMessage($"Ошибка удаления привычки: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUsers.SelectedIndex <= 0)
                {
                    ShowMessage("Пожалуйста, выберите конкретного пользователя для удаления.", "Информация",
                        MessageBoxIcon.Information);
                    return;
                }

                var username = cmbUsers.SelectedItem.ToString();
                if (username == "admin")
                {
                    ShowMessage("Нельзя удалить администратора.", "Ошибка", MessageBoxIcon.Error);
                    return;
                }

                var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя '{username}' и все его привычки?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    _authService.DeleteUser(username);
                    _habitService.DeleteUserHabits(username);
                    LoadUsers();
                    LoadAllHabits();

                    ShowMessage($"Пользователь '{username}' успешно удален.", "Успех",
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка удаления пользователя: {ex.Message}");
                ShowMessage($"Ошибка удаления пользователя: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllHabits();
            ShowMessage("Данные обновлены!", "Обновление", MessageBoxIcon.Information);
        }

        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
    }
}