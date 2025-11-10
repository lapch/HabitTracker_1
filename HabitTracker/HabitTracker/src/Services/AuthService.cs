using System;
using System.Collections.Generic;
using System.Linq;
using HabitTracker.Data;
using HabitTracker.Models;

namespace HabitTracker.Services
{
    public class AuthService
    {
        private readonly DataRepository _repository;
        private List<User> _users;

        public AuthService()
        {
            _repository = new DataRepository();
            _users = _repository.LoadUsers();

            // Создаем администратора по умолчанию если нет пользователей
            if (!_users.Any())
            {
                var adminUser = new User("admin", "admin", true);
                _users.Add(adminUser);
                _repository.SaveUsers(_users);
                System.Diagnostics.Debug.WriteLine("Создан администратор по умолчанию: admin/admin");
            }
            else
            {
                // Проверяем, есть ли хотя бы один администратор
                if (!_users.Any(u => u.IsAdmin))
                {
                    // Если нет администраторов, делаем первого пользователя администратором
                    _users[0].IsAdmin = true;
                    _repository.SaveUsers(_users);
                    System.Diagnostics.Debug.WriteLine($"Пользователь {_users[0].Username} назначен администратором");
                }
            }
        }

        public bool Register(string username, string password, bool isAdmin = false)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                return false;

            var user = new User(username, password, isAdmin);
            _users.Add(user);
            _repository.SaveUsers(_users);
            return true;
        }

        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            if (user != null)
            {
                System.Diagnostics.Debug.WriteLine($"Успешный вход: {user.Username}, Админ: {user.IsAdmin}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Неудачная попытка входа: {username}");
            }

            return user;
        }

        public List<User> GetAllUsers()
        {
            return _users.ToList(); // Возвращаем копию для безопасности
        }

        public void DeleteUser(string username)
        {
            if (username == "admin")
            {
                throw new InvalidOperationException("Нельзя удалить администратора по умолчанию");
            }

            var userToRemove = _users.FirstOrDefault(u => u.Username == username);
            if (userToRemove != null)
            {
                _users.Remove(userToRemove);
                _repository.SaveUsers(_users);
            }
        }

        public bool UserExists(string username)
        {
            return _users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}