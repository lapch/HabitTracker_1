using System;
using System.Collections.Generic;
using System.Linq;
using HabitTracker.Data;
using HabitTracker.Models;

namespace HabitTracker.Services
{
    public class HabitService
    {
        private readonly DataRepository _repository;
        private List<Habit> _habits;

        public HabitService()
        {
            _repository = new DataRepository();
            _habits = _repository.LoadHabits();
        }

        public void AddHabit(Habit habit)
        {
            _habits.Add(habit);
            SaveHabits();
        }

        public void UpdateHabit(Habit habit)
        {
            var existingHabit = _habits.FirstOrDefault(h => h.Id == habit.Id);
            if (existingHabit != null)
            {
                existingHabit.Title = habit.Title;
                existingHabit.Description = habit.Description;
                existingHabit.TargetPerWeek = habit.TargetPerWeek;
                SaveHabits();
            }
        }

        public void DeleteHabit(string habitId)
        {
            _habits.RemoveAll(h => h.Id == habitId);
            SaveHabits();
        }

        public void DeleteUserHabits(string username)
        {
            _habits.RemoveAll(h => h.Username == username);
            SaveHabits();
        }

        public List<Habit> GetUserHabits(string username)
        {
            return _habits.Where(h => h.Username == username).ToList();
        }

        public List<Habit> GetAllHabits()
        {
            return _habits;
        }

        public Habit GetHabitById(string habitId)
        {
            return _habits.FirstOrDefault(h => h.Id == habitId);
        }

        public void MarkHabitCompleted(string habitId)
        {
            var habit = _habits.FirstOrDefault(h => h.Id == habitId);
            habit?.MarkCompleted();
            SaveHabits();
        }

        public void UnmarkHabitDate(string habitId, DateTime date)
        {
            var habit = _habits.FirstOrDefault(h => h.Id == habitId);
            habit?.UnmarkDate(date);
            SaveHabits();
        }

        private void SaveHabits()
        {
            _repository.SaveHabits(_habits);
        }
    }
}