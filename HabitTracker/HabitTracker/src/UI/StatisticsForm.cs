using System;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using HabitTracker.Models;
using HabitTracker.Utilities;

namespace HabitTracker.UI
{
    public partial class StatisticsForm : Form
    {
        private readonly string _username;
        private readonly List<Habit> _habits;

        private Panel panelMain;
        private RichTextBox txtStatistics;
        private Button btnSave;
        private Button btnClose;

        public StatisticsForm(string username, List<Habit> habits)
        {
            _username = username;
            _habits = habits;
            InitializeComponent();
            GenerateStatistics();
            ApplyModernStyle();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = $"Статистика - {_username}";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            panelMain = new Panel
            {
                BackColor = Color.White,
                Size = new Size(660, 540),
                Location = new Point(20, 20),
                BorderStyle = BorderStyle.None
            };

            var lblTitle = new Label
            {
                Text = "СТАТИСТИКА ПРИВЫЧЕК",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Size = new Size(600, 30),
                Location = new Point(30, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtStatistics = new RichTextBox
            {
                Location = new Point(30, 60),
                Size = new Size(600, 400),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250),
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            btnSave = new Button
            {
                Text = "💾 СОХРАНИТЬ В ФАЙЛ",
                Location = new Point(150, 480),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;

            btnClose = new Button
            {
                Text = "❌ ЗАКРЫТЬ",
                Location = new Point(320, 480),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += btnClose_Click;

            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(txtStatistics);
            panelMain.Controls.Add(btnSave);
            panelMain.Controls.Add(btnClose);

            this.Controls.Add(panelMain);
        }

        private void ApplyModernStyle()
        {
            // Стилизация RichTextBox
            txtStatistics.BorderStyle = BorderStyle.FixedSingle;
        }

        private void GenerateStatistics()
        {
            var sb = new StringBuilder();

            // Заголовок
            sb.AppendLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            sb.AppendLine("║                             СТАТИСТИКА ПРИВЫЧЕК                              ║");
            sb.AppendLine("╚══════════════════════════════════════════════════════════════════════════════╝");
            sb.AppendLine();

            sb.AppendLine($"👤 Пользователь: {_username}");
            sb.AppendLine($"📅 Сгенерировано: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine();

            if (_habits.Any())
            {
                // Общая статистика
                sb.AppendLine("📊 ОБЩАЯ СТАТИСТИКА");
                sb.AppendLine("───────────────────");
                sb.AppendLine($"• Всего привычек: {_habits.Count}");
                sb.AppendLine($"• Активных привычек: {_habits.Count(h => h.GetCompletionCountThisWeek() > 0)}");
                sb.AppendLine($"• Всего выполнений: {_habits.Sum(h => h.CompletedDates.Count)}");
                sb.AppendLine($"• Выполнено сегодня: {_habits.Count(h => h.CompletedDates.Contains(DateTime.Today))}");
                sb.AppendLine();

                // Детали по привычкам
                sb.AppendLine("📈 ДЕТАЛИ ПО ПРИВЫЧКАМ");
                sb.AppendLine("──────────────────────");

                foreach (var habit in _habits.OrderByDescending(h => h.GetWeeklyCompletionRate()))
                {
                    var completedThisWeek = habit.GetCompletionCountThisWeek();
                    var weeklyRate = habit.GetWeeklyCompletionRate();
                    var totalCompleted = habit.CompletedDates.Count;
                    var streak = habit.GetCurrentStreak();

                    sb.AppendLine($"┌── {habit.Title} ──");
                    sb.AppendLine($"│   Описание: {habit.Description}");
                    sb.AppendLine($"│   Создана: {habit.CreatedAt:dd.MM.yyyy}");
                    sb.AppendLine($"│   Цель: {habit.TargetPerWeek} раз в неделю");
                    sb.AppendLine($"│   Выполнено на этой неделе: {completedThisWeek}/{habit.TargetPerWeek}");
                    sb.AppendLine($"│   Процент выполнения: {weeklyRate:P0}");
                    sb.AppendLine($"│   Текущая серия: {streak} дней");
                    sb.AppendLine($"│   Всего выполнений: {totalCompleted}");

                    if (habit.CompletedDates.Any())
                    {
                        sb.AppendLine($"│   Первое выполнение: {habit.CompletedDates.Min():dd.MM.yyyy}");
                        sb.AppendLine($"│   Последнее выполнение: {habit.CompletedDates.Max():dd.MM.yyyy}");
                    }
                    sb.AppendLine($"└────────────────────────────────────────");
                    sb.AppendLine();
                }

                // Еженедельная сводка
                sb.AppendLine("🗓️  ВЫПОЛНЕНИЕ ПО ДНЯМ НЕДЕЛИ");
                sb.AppendLine("─────────────────────────────");

                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                var daysOfWeek = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

                for (int i = 0; i < 7; i++)
                {
                    var date = startOfWeek.AddDays(i);
                    var dayCompletions = _habits.Count(h => h.CompletedDates.Contains(date));
                    var dayName = daysOfWeek[i];

                    var progressBar = GetProgressBar((double)dayCompletions / _habits.Count);
                    sb.AppendLine($"{dayName} {date:dd.MM}: {progressBar} {dayCompletions} привычек");
                }
                sb.AppendLine();

                // Анализ производительности
                sb.AppendLine("🎯 АНАЛИЗ ПРОИЗВОДИТЕЛЬНОСТИ");
                sb.AppendLine("─────────────────────────────");

                var avgCompletionRate = _habits.Average(h => h.GetWeeklyCompletionRate());
                var bestHabit = _habits.OrderByDescending(h => h.GetWeeklyCompletionRate()).First();
                var worstHabit = _habits.OrderBy(h => h.GetWeeklyCompletionRate()).First();
                var mostConsistent = _habits.OrderByDescending(h => h.GetCurrentStreak()).First();

                sb.AppendLine($"• Средний процент выполнения: {avgCompletionRate:P0}");
                sb.AppendLine($"• Лучшая привычка: {bestHabit.Title} ({bestHabit.GetWeeklyCompletionRate():P0})");
                sb.AppendLine($"• Требует внимания: {worstHabit.Title} ({worstHabit.GetWeeklyCompletionRate():P0})");
                sb.AppendLine($"• Самая длинная серия: {mostConsistent.Title} ({mostConsistent.GetCurrentStreak()} дней)");
                sb.AppendLine();

                // Рекомендации
                sb.AppendLine("💡 РЕКОМЕНДАЦИИ");
                sb.AppendLine("───────────────");

                if (avgCompletionRate < 0.5)
                {
                    sb.AppendLine("• Попробуйте установить более реалистичные цели");
                    sb.AppendLine("• Сосредоточьтесь на 2-3 ключевых привычках");
                }
                else if (avgCompletionRate < 0.8)
                {
                    sb.AppendLine("• Хороший прогресс! Продолжайте в том же духе");
                    sb.AppendLine("• Попробуйте добавить напоминания для привычек");
                }
                else
                {
                    sb.AppendLine("• Отличные результаты! Вы на правильном пути");
                    sb.AppendLine("• Рассмотрите возможность добавления новых привычек");
                }
            }
            else
            {
                sb.AppendLine("📝 У вас пока нет привычек для отслеживания.");
                sb.AppendLine();
                sb.AppendLine("Начните добавлять привычки, чтобы увидеть статистику и прогресс!");
                sb.AppendLine("Каждая маленькая привычка ведет к большим изменениям! 🚀");
            }

            txtStatistics.Text = sb.ToString();
        }

        private string GetProgressBar(double rate)
        {
            int bars = (int)(rate * 20);
            string progress = new string('█', bars);
            string empty = new string('░', 20 - bars);
            return $"[{progress}{empty}]";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            FileHelper.SaveStatisticsToFile(txtStatistics.Text, _username);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}