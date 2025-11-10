using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HabitTracker.Models;
using HabitTracker.Services;
using HabitTracker.Utilities;

namespace HabitTracker.UI
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly HabitService _habitService;
        private List<Habit> _userHabits;

        private Panel panelHeader;
        private Panel panelMain;
        private Label lblWelcome;
        private Label lblStats;
        private ListView listViewHabits;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnMarkComplete;
        private Button btnStatistics;
        private Button btnRefresh;
        private Button btnViewHistory;

        public MainForm(User user)
        {
            _currentUser = user;
            _habitService = new HabitService();
            InitializeComponent();
            LoadHabits();
            UpdateStats();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = $"Трекер Привычек - {_currentUser.Username}";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Панель заголовка
            panelHeader = new Panel
            {
                BackColor = Color.FromArgb(52, 152, 219),
                Size = new Size(880, 100),
                Location = new Point(10, 10),
                BorderStyle = BorderStyle.None
            };

            lblWelcome = new Label
            {
                Text = $"Добро пожаловать, {_currentUser.Username}!",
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
                Location = new Point(20, 55),
                AutoSize = true
            };

            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Controls.Add(lblStats);

            // Основная панель
            panelMain = new Panel
            {
                BackColor = Color.White,
                Size = new Size(880, 500),
                Location = new Point(10, 120),
                BorderStyle = BorderStyle.None
            };

            // Список привычек
            listViewHabits = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                Location = new Point(20, 20),
                Size = new Size(840, 350),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            // Колонки
            listViewHabits.Columns.Add("Привычка", 200);
            listViewHabits.Columns.Add("Описание", 250);
            listViewHabits.Columns.Add("Создана", 100);
            listViewHabits.Columns.Add("Выполнено на неделе", 130);
            listViewHabits.Columns.Add("Прогресс", 100);
            listViewHabits.Columns.Add("Текущая серия", 100);

            // Кнопки
            btnAdd = CreateButton("➕ ДОБАВИТЬ", Color.FromArgb(46, 204, 113), new Point(20, 390), 120);
            btnAdd.Click += btnAdd_Click;

            btnEdit = CreateButton("✏️ РЕДАКТИРОВАТЬ", Color.FromArgb(241, 196, 15), new Point(150, 390), 140);
            btnEdit.Click += btnEdit_Click;

            btnDelete = CreateButton("🗑️ УДАЛИТЬ", Color.FromArgb(231, 76, 60), new Point(300, 390), 120);
            btnDelete.Click += btnDelete_Click;

            btnMarkComplete = CreateButton("✅ ВЫПОЛНИТЬ", Color.FromArgb(52, 152, 219), new Point(430, 390), 130);
            btnMarkComplete.Click += btnMarkComplete_Click;

            btnViewHistory = CreateButton("📊 ИСТОРИЯ", Color.FromArgb(155, 89, 182), new Point(570, 390), 120);
            btnViewHistory.Click += btnViewHistory_Click;

            btnStatistics = CreateButton("📈 СТАТИСТИКА", Color.FromArgb(52, 73, 94), new Point(700, 390), 130);
            btnStatistics.Click += btnStatistics_Click;

            btnRefresh = CreateButton("🔄 ОБНОВИТЬ", Color.FromArgb(149, 165, 166), new Point(20, 440), 120);
            btnRefresh.Click += btnRefresh_Click;

            // Добавление элементов на основную панель
            panelMain.Controls.Add(listViewHabits);
            panelMain.Controls.Add(btnAdd);
            panelMain.Controls.Add(btnEdit);
            panelMain.Controls.Add(btnDelete);
            panelMain.Controls.Add(btnMarkComplete);
            panelMain.Controls.Add(btnViewHistory);
            panelMain.Controls.Add(btnStatistics);
            panelMain.Controls.Add(btnRefresh);

            // Добавление панелей на форму
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelMain);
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

        private void LoadHabits()
        {
            _userHabits = _habitService.GetUserHabits(_currentUser.Username);
            listViewHabits.Items.Clear();

            foreach (var habit in _userHabits)
            {
                var completedThisWeek = habit.GetCompletionCountThisWeek();
                var weeklyRate = habit.GetWeeklyCompletionRate();
                var streak = habit.GetCurrentStreak();

                var item = new ListViewItem(habit.Title);
                item.SubItems.Add(habit.Description.Length > 50 ? habit.Description.Substring(0, 47) + "..." : habit.Description);
                item.SubItems.Add(habit.CreatedAt.ToShortDateString());
                item.SubItems.Add($"{completedThisWeek}/{habit.TargetPerWeek}");

                // Прогресс-бар в текстовом виде
                var progressBar = GetProgressBar(weeklyRate);
                item.SubItems.Add(progressBar);

                item.SubItems.Add($"{streak} дн.");
                item.Tag = habit.Id;

                // Цветовое кодирование
                if (weeklyRate >= 0.8)
                    item.BackColor = Color.FromArgb(220, 255, 220);
                else if (weeklyRate >= 0.5)
                    item.BackColor = Color.FromArgb(255, 255, 200);
                else
                    item.BackColor = Color.FromArgb(255, 220, 220);

                listViewHabits.Items.Add(item);
            }

            UpdateStats();
        }

        private string GetProgressBar(double rate)
        {
            int bars = (int)(rate * 10);
            string progress = new string('█', bars);
            string empty = new string('░', 10 - bars);
            return $"{progress}{empty} {rate:P0}";
        }

        private void UpdateStats()
        {
            var totalHabits = _userHabits.Count;
            var completedToday = _userHabits.Count(h => h.CompletedDates.Contains(DateTime.Today));
            var totalCompletions = _userHabits.Sum(h => h.CompletedDates.Count);
            var completionRate = totalHabits > 0 ? (double)completedToday / totalHabits : 0;

            lblStats.Text = $"Привычек: {totalHabits} | Выполнено сегодня: {completedToday} | " +
                          $"Всего выполнений: {totalCompletions} | Процент выполнения: {completionRate:P0}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var habitForm = new HabitForm(_currentUser.Username);
            if (habitForm.ShowDialog() == DialogResult.OK)
            {
                _habitService.AddHabit(habitForm.Habit);
                LoadHabits();
                ShowMessage("Привычка успешно добавлена!", "Успех", MessageBoxIcon.Information);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listViewHabits.SelectedItems.Count == 0)
            {
                ShowMessage("Пожалуйста, выберите привычку для редактирования.", "Информация",
                    MessageBoxIcon.Information);
                return;
            }

            var habitId = listViewHabits.SelectedItems[0].Tag.ToString();
            var habit = _userHabits.FirstOrDefault(h => h.Id == habitId);

            if (habit != null)
            {
                var habitForm = new HabitForm(habit);
                if (habitForm.ShowDialog() == DialogResult.OK)
                {
                    _habitService.UpdateHabit(habitForm.Habit);
                    LoadHabits();
                    ShowMessage("Привычка успешно обновлена!", "Успех", MessageBoxIcon.Information);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewHabits.SelectedItems.Count == 0)
            {
                ShowMessage("Пожалуйста, выберите привычку для удаления.", "Информация",
                    MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту привычку?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var habitId = listViewHabits.SelectedItems[0].Tag.ToString();
                _habitService.DeleteHabit(habitId);
                LoadHabits();
                ShowMessage("Привычка успешно удалена!", "Успех", MessageBoxIcon.Information);
            }
        }

        private void btnMarkComplete_Click(object sender, EventArgs e)
        {
            if (listViewHabits.SelectedItems.Count == 0)
            {
                ShowMessage("Пожалуйста, выберите привычку для отметки выполнения.", "Информация",
                    MessageBoxIcon.Information);
                return;
            }

            var habitId = listViewHabits.SelectedItems[0].Tag.ToString();
            _habitService.MarkHabitCompleted(habitId);
            LoadHabits();

            ShowMessage("Привычка отмечена как выполненная на сегодня!", "Успех",
                MessageBoxIcon.Information);
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            if (listViewHabits.SelectedItems.Count == 0)
            {
                ShowMessage("Пожалуйста, выберите привычку для просмотра истории.", "Информация",
                    MessageBoxIcon.Information);
                return;
            }

            var habitId = listViewHabits.SelectedItems[0].Tag.ToString();
            var habit = _userHabits.FirstOrDefault(h => h.Id == habitId);

            if (habit != null)
            {
                if (habit.CompletedDates.Count > 0)
                {
                    var dates = string.Join("\n", habit.CompletedDates
                        .OrderByDescending(d => d)
                        .Select(d => $"• {d.ToLongDateString()}"));

                    MessageBox.Show($"История выполнения '{habit.Title}':\n\n{dates}",
                        "История выполнения", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ShowMessage("Для этой привычки пока нет истории выполнения.", "Информация",
                        MessageBoxIcon.Information);
                }
            }
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            var statisticsForm = new StatisticsForm(_currentUser.Username, _userHabits);
            statisticsForm.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHabits();
            ShowMessage("Данные обновлены!", "Обновление", MessageBoxIcon.Information);
        }

        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
    }
}