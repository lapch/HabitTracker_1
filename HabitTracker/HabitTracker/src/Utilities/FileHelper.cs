using System;
using System.IO;
using System.Windows.Forms;

namespace HabitTracker.Utilities
{
    public static class FileHelper
    {
        public static void SaveStatisticsToFile(string statistics, string username)
        {
            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    saveDialog.FileName = $"{username}_статистика_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                    saveDialog.DefaultExt = "txt";
                    saveDialog.Title = "Сохранить статистику";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(saveDialog.FileName, statistics);
                        MessageBox.Show($"Статистика успешно сохранена в:\n{saveDialog.FileName}",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}