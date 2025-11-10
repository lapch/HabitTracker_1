using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using HabitTracker.Models;

namespace HabitTracker.Data
{
    public class DataRepository
    {
        private const string UsersFile = "users.xml";
        private const string HabitsFile = "habits.xml";

        public List<User> LoadUsers()
        {
            try
            {
                if (File.Exists(UsersFile))
                {
                    var serializer = new XmlSerializer(typeof(List<User>));
                    using (var reader = new StreamReader(UsersFile))
                    {
                        var users = (List<User>)serializer.Deserialize(reader);
                        System.Diagnostics.Debug.WriteLine($"Загружено {users.Count} пользователей из файла");
                        return users;
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Файл users.xml не найден, возвращаем пустой список");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователей: {ex.Message}");
            }
            return new List<User>();
        }

        public void SaveUsers(List<User> users)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(List<User>));
                using (var writer = new StreamWriter(UsersFile))
                {
                    serializer.Serialize(writer, users);
                    System.Diagnostics.Debug.WriteLine($"Сохранено {users.Count} пользователей в файл");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения пользователей: {ex.Message}");
                throw;
            }
        }

        public List<Habit> LoadHabits()
        {
            try
            {
                if (File.Exists(HabitsFile))
                {
                    var serializer = new XmlSerializer(typeof(List<Habit>));
                    using (var reader = new StreamReader(HabitsFile))
                    {
                        var habits = (List<Habit>)serializer.Deserialize(reader);
                        System.Diagnostics.Debug.WriteLine($"Загружено {habits.Count} привычек из файла");
                        return habits;
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Файл habits.xml не найден, возвращаем пустой список");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки привычек: {ex.Message}");
            }
            return new List<Habit>();
        }

        public void SaveHabits(List<Habit> habits)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(List<Habit>));
                using (var writer = new StreamWriter(HabitsFile))
                {
                    serializer.Serialize(writer, habits);
                    System.Diagnostics.Debug.WriteLine($"Сохранено {habits.Count} привычек в файл");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения привычек: {ex.Message}");
                throw;
            }
        }
    }
}