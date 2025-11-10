# HabitTracker

Приложение для отслеживания привычек на Windows Forms.

## Функциональность

- Регистрация и аутентификация пользователей
- Добавление, редактирование и удаление привычек
- Отслеживание выполнения привычек
- Статистика и аналитика
- Административная панель

## Технологии

- C# .NET Framework 4.7.2
- Windows Forms
- XML для хранения данных

## Файловая структура

HabitTracker/
├── .gitignore
├── README.md
├── HabitTracker.sln
├── HabitTracker.csproj
├── Program.cs
├── App.config
├── src/
│ ├── Models/
│ │ ├── User.cs
│ │	├──Habit.cs
│ │ └── Utilities/
│ │ └── FileHelper.cs
│ ├── Data/
│ │ └── DataRepository.cs
│ ├── Services/
│ │ ├── AuthService.cs
│ │ └── HabitService.cs
│ └── UI/
│ ├── LoginForm.cs
│ ├── MainForm.cs
│ ├── AdminForm.cs
│ ├── HabitForm.cs
│ └── StatisticsForm.cs
├── tests/
├── docs/
│ └── Project_Plan.md
└── resources/
