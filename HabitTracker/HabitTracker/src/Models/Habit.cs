using System;
using System.Collections.Generic;
using System.Linq;

namespace HabitTracker.Models
{
    public class Habit
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<DateTime> CompletedDates { get; set; }
        public int TargetPerWeek { get; set; }

        public Habit()
        {
            Id = Guid.NewGuid().ToString();
            CompletedDates = new List<DateTime>();
            CreatedAt = DateTime.Now;
            TargetPerWeek = 7;
        }

        public void MarkCompleted()
        {
            var today = DateTime.Today;
            if (!CompletedDates.Contains(today))
            {
                CompletedDates.Add(today);
            }
        }

        public void UnmarkDate(DateTime date)
        {
            CompletedDates.Remove(date);
        }

        public int GetCompletionCountThisWeek()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(7);

            return CompletedDates.Count(d => d >= startOfWeek && d < endOfWeek);
        }

        public double GetWeeklyCompletionRate()
        {
            var completed = GetCompletionCountThisWeek();
            return TargetPerWeek > 0 ? (double)completed / TargetPerWeek : 0;
        }

        public int GetCurrentStreak()
        {
            if (CompletedDates.Count == 0) return 0;

            var dates = CompletedDates.Select(d => d.Date).Distinct().OrderByDescending(d => d).ToList();
            var currentDate = DateTime.Today;
            var streak = 0;

            if (dates.Contains(currentDate))
            {
                streak = 1;
                currentDate = currentDate.AddDays(-1);
            }

            foreach (var date in dates.Where(d => d < DateTime.Today).OrderByDescending(d => d))
            {
                if (date == currentDate)
                {
                    streak++;
                    currentDate = currentDate.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            return streak;
        }
    }
}