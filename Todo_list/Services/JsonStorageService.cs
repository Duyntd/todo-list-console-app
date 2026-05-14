using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Todo_list.Models;

namespace TodoListConsoleApp.Services
{
    public class JsonStorageService
    {
        private readonly string _filePath;

        public JsonStorageService()
        {
            _filePath = Path.Combine(
                Directory.GetParent(
                    AppDomain.CurrentDomain.BaseDirectory)!
                    .Parent!
                    .Parent!
                    .Parent!
                    .FullName,
                "Data",
                "tasks.json");
        }

        public List<TaskItem> LoadTasks()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<TaskItem>();
                }

                string json =
                    File.ReadAllText(_filePath);

                List<TaskItem>? tasks =
                    JsonSerializer.Deserialize<List<TaskItem>>(json);

                return tasks ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }

        public void SaveTasks(List<TaskItem> tasks)
        {
            try
            {
                string? directory =
                    Path.GetDirectoryName(_filePath);

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory!);
                }

                string json =
                    JsonSerializer.Serialize(
                        tasks,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });

                File.WriteAllText(_filePath, json);
            }
            catch
            {
                // Avoid crashing app
            }
        }
    }
}
