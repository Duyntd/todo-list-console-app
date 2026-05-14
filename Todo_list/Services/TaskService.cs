using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Todo_list.Enums.TodoListConsoleApp.Enums;
using Todo_list.Models;
using TodoListConsoleApp.DTOs;
using TodoListConsoleApp.Services;


namespace Todo_list.Services
{

    public class TaskService
    {
        private readonly JsonStorageService _storageService;
        public TaskService()
        {
            _storageService =
                new JsonStorageService();

            _tasks =
                _storageService.LoadTasks();
        }



        private List<TaskItem> _tasks = new();

        public void AddTask(string title, PriorityLevel priority,DateTime dueDate)
        {
            TaskItem task = new TaskItem
            {
                Id = _tasks.Count + 1,
                Title = title,
                IsCompleted = false,
                Priority = priority,
                DueDate = dueDate
            };

            _tasks.Add(task);
            _storageService.SaveTasks(_tasks);
        }
        
        public List<TaskItem> GetAllTasks()
        {
            return _tasks;
        }

        public bool DeleteTask(int id)
        {
            TaskItem task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return false;
            }

            _tasks.Remove(task);
            _storageService.SaveTasks(_tasks);
            return true;
        }

        public bool UpdateTask(int id, string newTitle)
        {
            TaskItem task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return false;
            }

            task.Title = newTitle;
            _storageService.SaveTasks(_tasks);
            return true;
        }

        public bool CompleteTask(int id)
        {
            TaskItem task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return false;
            }

            task.IsCompleted = true;
            _storageService.SaveTasks(_tasks);
            return true;
        }

        public List<TaskItem> SearchTasks(string keyword)
        {
            return _tasks
                .Where(t =>
                    t.Title.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<TaskItem> GetCompletedTasks()
        {
            return _tasks
                .Where(t => t.IsCompleted)
                .ToList();
        }

        public List<TaskItem> GetPendingTasks()
        {
            return _tasks
                .Where(t => !t.IsCompleted)
                .ToList();
        }

        public List<TaskItem> GetHighPriorityTasks()
        {
            return _tasks
                .Where(t => t.Priority == PriorityLevel.High)
                .ToList();
        }

        public List<TaskItem> GetOverdueTasks()
        {
            return _tasks
                .Where(t =>
                    !t.IsCompleted &&
                    t.DueDate.Date < DateTime.Now.Date)
                .ToList();
        }

        public List<TaskItem> SortByName()
        {
            return _tasks
                .OrderBy(t => t.Title)
                .ToList();
        }

        public List<TaskItem> SortByDueDate()
        {
            return _tasks
                .OrderBy(t => t.DueDate)
                .ToList();
        }
        public List<TaskItem> SortByPriority()
        {
            return _tasks
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.DueDate)
                .ToList();
        }

        public DashboardStats GetDashboardStats()
        {
            int totalTasks =
                _tasks.Count;

            int completedTasks =
                _tasks.Count(t => t.IsCompleted);

            int pendingTasks =
                _tasks.Count(t => !t.IsCompleted);

            int overdueTasks =
                _tasks.Count(t =>
                    !t.IsCompleted &&
                    t.DueDate.Date < DateTime.Now.Date);

            int highPriorityTasks =
                _tasks.Count(t =>
                    t.Priority == PriorityLevel.High);

            double completionRate = 0;

            if (totalTasks > 0)
            {
                completionRate =
                    (double)completedTasks / totalTasks * 100;
            }

            return new DashboardStats
            {
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = pendingTasks,
                OverdueTasks = overdueTasks,
                HighPriorityTasks = highPriorityTasks,
                CompletionRate = completionRate
            };
        }
    }
}
