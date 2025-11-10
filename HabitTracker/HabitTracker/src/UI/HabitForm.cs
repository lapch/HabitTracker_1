using System;
using System.Drawing;
using System.Windows.Forms;
using HabitTracker.Models;

namespace HabitTracker.UI
{
    public partial class HabitForm : Form
    {
        public Habit Habit { get; private set; }

        private Panel panelMain;
        private Label lblTitle;
        private TextBox txtTitle;
        private TextBox txtDescription;
        private NumericUpDown numTargetPerWeek;
        private Button btnSave;
        private Button btnCancel;

        public HabitForm(string username)
        {
            Habit = new Habit { Username = username };
            InitializeComponent();
            ApplyModernStyle();
        }

        public HabitForm(Habit habit)
        {
            Habit = habit;
            InitializeComponent();
            txtTitle.Text = habit.Title;
            txtDescription.Text = habit.Description;
            numTargetPerWeek.Value = habit.TargetPerWeek;
            ApplyModernStyle();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = Habit.Id == null ? "Добавить привычку" : "Редактировать привычку";
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            panelMain = new Panel
            {
                BackColor = Color.White,
                Size = new Size(460, 350),
                Location = new Point(20, 20),
                BorderStyle = BorderStyle.None
            };

            lblTitle = new Label
            {
                Text = Habit.Id == null ? "НОВАЯ ПРИВЫЧКА" : "РЕДАКТИРОВАНИЕ ПРИВЫЧКИ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = false,
                Size = new Size(400, 30),
                Location = new Point(30, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblHabitTitle = new Label
            {
                Text = "Название привычки:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, 70),
                AutoSize = true
            };

            txtTitle = new TextBox
            {
                Location = new Point(30, 95),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241),
                
            };

            var lblDescription = new Label
            {
                Text = "Описание:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, 140),
                AutoSize = true
            };

            txtDescription = new TextBox
            {
                Location = new Point(30, 165),
                Size = new Size(400, 80),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(236, 240, 241),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                
            };

            var lblTarget = new Label
            {
                Text = "Цель на неделю:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(30, 260),
                AutoSize = true
            };

            numTargetPerWeek = new NumericUpDown
            {
                Location = new Point(150, 257),
                Size = new Size(80, 35),
                Font = new Font("Segoe UI", 10),
                Minimum = 1,
                Maximum = 7,
                Value = 7
            };

            var lblTargetInfo = new Label
            {
                Text = "раз(а) в неделю",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(240, 260),
                AutoSize = true
            };

            btnSave = new Button
            {
                Text = "💾 СОХРАНИТЬ",
                Location = new Point(120, 300),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;

            btnCancel = new Button
            {
                Text = "❌ ОТМЕНА",
                Location = new Point(250, 300),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += btnCancel_Click;

            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(lblHabitTitle);
            panelMain.Controls.Add(txtTitle);
            panelMain.Controls.Add(lblDescription);
            panelMain.Controls.Add(txtDescription);
            panelMain.Controls.Add(lblTarget);
            panelMain.Controls.Add(numTargetPerWeek);
            panelMain.Controls.Add(lblTargetInfo);
            panelMain.Controls.Add(btnSave);
            panelMain.Controls.Add(btnCancel);

            this.Controls.Add(panelMain);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void ApplyModernStyle()
        {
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Пожалуйста, введите название привычки.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Habit.Title = txtTitle.Text.Trim();
            Habit.Description = txtDescription.Text.Trim();
            Habit.TargetPerWeek = (int)numTargetPerWeek.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    // Расширение для placeholder текста
    public static class TextBoxExtensions
    {
        public static void SetPlaceholder(this TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }
    }
}