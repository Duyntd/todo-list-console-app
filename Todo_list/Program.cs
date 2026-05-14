// See https://aka.ms/new-console-template for more information
using Todo_list.Enums.TodoListConsoleApp.Enums;
using Todo_list.Helpers;
using Todo_list.Models;
using Todo_list.Services;
using TodoListConsoleApp.DTOs;
using TodoListConsoleApp.Services;
TaskService taskService = new TaskService();
LoggerService logger = new LoggerService();
while (true)
{
    try
    {
        Console.Clear();

        DisplayHeader();
        Console.WriteLine("1. View Tasks");
        Console.WriteLine("2. Add Task");
        Console.WriteLine("3. Delete Task");
        Console.WriteLine("4. Update Task");
        Console.WriteLine("5. Complete Task");
        Console.WriteLine("6. Search Task");
        Console.WriteLine("7. Filter Task");
        Console.WriteLine("8. Sort Task");
        Console.WriteLine("9. DashBoard");
        Console.WriteLine("10. View Logs");
        Console.WriteLine("0. Exit");

        Console.Write("Choose: ");
    }
    catch (Exception ex)
    {
        Console.ForegroundColor =
            ConsoleColor.Red;

        Console.WriteLine();

        Console.WriteLine(
            $"Unexpected Error: {ex.Message}");

        Console.ResetColor();

        logger.Log(
            $"Unhandled Exception: {ex.Message}");

        Console.ReadKey();
    }
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ViewTasks();
            break;

        case "2":
            AddTask();
            break;
        
        case "3":
            DeleteTask();
            break;

        case "4":
            UpdateTask();
            break;
        case "5":
            CompleteTask();
            break;
        case "6":
            SearchTasks();
            break;
        case "7":
            FilterTasks();
            break;
        case "8":
            SortTasks();
            break;
        case "9":
            ShowDashboard();
            break;
        case "10":
            ViewLogs();
            break;
        case "0":

            logger.Log("Application Closed");

            Console.WriteLine();
            Console.WriteLine("Goodbye!");

            return;
    }
}

void ViewTasks()
{
    Console.Clear();

    List<TaskItem> tasks =
        taskService.GetAllTasks();

    if (!tasks.Any())
    {
        Console.WriteLine("No tasks available.");
    }
    else
    {
        foreach (TaskItem task in tasks)
        {
            DisplayTask(task);
        }
    }

    Console.ReadKey();
}


void AddTask()
{
    Console.Clear();

    string title = InputHelper.GetRequiredString("Enter task title: ");

    PriorityLevel priority = InputHelper.GetPriority();

    DateTime dueDate = InputHelper.GetValidDate("Enter due date: ");

    taskService.AddTask(title, priority, dueDate);

    logger.Log($"Task Added: {title}");

    InputHelper.ShowSuccess("Task added successfully!");

    Console.ReadKey();
}
void DeleteTask()
{
    Console.Clear();

    ViewTasksWithoutPause();

    Console.WriteLine();

    int id = InputHelper.GetValidInt("Enter task ID to delete: ");

    bool result = taskService.DeleteTask(id);

    if (result)
    {
        InputHelper.ShowSuccess("Task deleted successfully!");
    }
    else
    {
        InputHelper.ShowError("Task not found.");
    }

    logger.Log($"Task Deleted: ID {id}");

    Console.ReadKey();
}

void UpdateTask()
{
    Console.Clear();

    ViewTasksWithoutPause();

    Console.WriteLine();

    int id = InputHelper.GetValidInt("Enter task ID to update: ");

    string newTitle = InputHelper.GetRequiredString("Enter new title: ");

    bool result = taskService.UpdateTask(id, newTitle);

    if (result)
    {
        InputHelper.ShowSuccess("Task updated successfully!");
    }
    else
    {
        InputHelper.ShowError("Task not found.");
    }

    logger.Log(
    $"Task Updated: ID {id} -> {newTitle}");

    Console.ReadKey();
}

void CompleteTask()
{
    Console.Clear();

    ViewTasksWithoutPause();

    Console.WriteLine();

    int id = InputHelper.GetValidInt("Enter task ID to complete: ");

    bool result = taskService.CompleteTask(id);

    if (result)
    {
        InputHelper.ShowSuccess("Task completed successfully!");
    }
    else
    {
        InputHelper.ShowError("Task not found.");
    }

    logger.Log($"Task Completed: ID {id}");

    Console.ReadKey();
}

void ViewTasksWithoutPause()
{
    var tasks = taskService.GetAllTasks();

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
    }
    else
    {
        foreach (var task in tasks)
        {
            string status = task.IsCompleted ? "[x]" : "[ ]";

            Console.WriteLine($"{task.Id}. {status} {task.Title}");
        }
    }
}
void SetPriorityColor(PriorityLevel priority)
{
    switch (priority)
    {
        case PriorityLevel.High:
            Console.ForegroundColor = ConsoleColor.Red;
            break;

        case PriorityLevel.Medium:
            Console.ForegroundColor = ConsoleColor.Yellow;
            break;

        case PriorityLevel.Low:
            Console.ForegroundColor = ConsoleColor.Green;
            break;
    }
}
void SearchTasks()
{
    Console.Clear();

    string keyword =
        InputHelper.GetRequiredString("Enter keyword: ");

    List<TaskItem> results =
        taskService.SearchTasks(keyword);

    Console.WriteLine();

    if (!results.Any())
    {
        InputHelper.ShowError("No tasks found.");
    }
    else
    {
        Console.WriteLine("Search Results:");
        Console.WriteLine();

        foreach (TaskItem task in results)
        {
            DisplayTask(task);
        }
    }

    Console.ReadKey();
}

void DisplayTask(TaskItem task)
{
    string status =
        task.IsCompleted ? "[x]" : "[ ]";

    string overdue =
        IsOverdue(task) ? " [OVERDUE]" : "";

    if (IsOverdue(task))
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else
    {
        SetPriorityColor(task.Priority);
    }

    Console.WriteLine(
        $"{task.Id}. {status} [{task.Priority}] {task.Title}{overdue}");

    Console.WriteLine(
        $"    Due: {task.DueDate:yyyy-MM-dd}");

    Console.ResetColor();
}

void FilterTasks()
{
    Console.Clear();

    Console.WriteLine("===== FILTER TASKS =====");
    Console.WriteLine("1. Completed Tasks");
    Console.WriteLine("2. Pending Tasks");
    Console.WriteLine("3. Overdue Tasks");
    Console.WriteLine("4. High Priority Tasks");

    Console.WriteLine();

    string choice =
        Console.ReadLine();

    List<TaskItem> results =
        new List<TaskItem>();

    switch (choice)
    {
        case "1":
            results =
                taskService.GetCompletedTasks();
            break;

        case "2":
            results =
                taskService.GetPendingTasks();
            break;

        case "3":
            results =
                taskService.GetOverdueTasks();
            break;

        case "4":
            results =
                taskService.GetHighPriorityTasks();
            break;

        default:
            InputHelper.ShowError("Invalid option!");
            Console.ReadKey();
            return;
    }

    Console.Clear();

    if (!results.Any())
    {
        InputHelper.ShowError("No tasks found.");
    }
    else
    {
        foreach (TaskItem task in results)
        {
            DisplayTask(task);
        }
    }

    Console.ReadKey();
}

void SortTasks()
{
    Console.Clear();

    Console.WriteLine("===== SORT TASKS =====");
    Console.WriteLine("1. Sort by Priority");
    Console.WriteLine("2. Sort by Due Date");
    Console.WriteLine("3. Sort by Name");

    Console.WriteLine();

    string choice = Console.ReadLine();

    List<TaskItem> results =
        new List<TaskItem>();

    switch (choice)
    {
        case "1":
            results =
                taskService.SortByPriority();
            break;

        case "2":
            results =
                taskService.SortByDueDate();
            break;

        case "3":
            results =
                taskService.SortByName();
            break;

        default:
            InputHelper.ShowError("Invalid option!");
            Console.ReadKey();
            return;
    }

    Console.Clear();

    if (!results.Any())
    {
        InputHelper.ShowError("No tasks found.");
    }
    else
    {
        foreach (TaskItem task in results)
        {
            DisplayTask(task);
        }
    }

    Console.ReadKey();
}

void ShowDashboard()
{
    Console.Clear();

    DashboardStats stats =
        taskService.GetDashboardStats();

    Console.ForegroundColor =
        ConsoleColor.Cyan;

    Console.WriteLine("===== DASHBOARD =====");

    Console.ResetColor();

    Console.WriteLine();

    Console.WriteLine(
        $"Total Tasks: {stats.TotalTasks}");

    Console.WriteLine(
        $"Completed Tasks: {stats.CompletedTasks}");

    Console.WriteLine(
        $"Pending Tasks: {stats.PendingTasks}");

    Console.WriteLine(
        $"Overdue Tasks: {stats.OverdueTasks}");

    Console.WriteLine(
        $"High Priority Tasks: {stats.HighPriorityTasks}");

    Console.WriteLine(
        $"Completion Rate: {stats.CompletionRate:F2}%");

    DisplayProgressBar(stats.CompletionRate);

    Console.WriteLine();

    Console.ReadKey();
}

void DisplayProgressBar(double percentage)
{
    int totalBlocks = 20;

    int filledBlocks =
        (int)(percentage / 100 * totalBlocks);

    string bar =
        new string('#', filledBlocks) +
        new string('-', totalBlocks - filledBlocks);

    Console.WriteLine(
        $"[{bar}] {percentage:F2}%");
}

void ViewLogs()
{
    Console.Clear();

    string logPath =
        Path.Combine(
            Directory.GetParent(
                AppDomain.CurrentDomain.BaseDirectory)!
                .Parent!
                .Parent!
                .Parent!
                .FullName,
            "Logs",
            "logs.txt");

    if (!File.Exists(logPath))
    {
        InputHelper.ShowError("No logs found.");
        Console.ReadKey();
        return;
    }

    string logs =
        File.ReadAllText(logPath);

    Console.WriteLine("===== APPLICATION LOGS =====");
    Console.WriteLine();

    Console.WriteLine(logs);

    Console.ReadKey();
}

void DisplayHeader()
{
    Console.ForegroundColor =
        ConsoleColor.Cyan;

    Console.WriteLine(
@"╔══════════════════════════════╗
║        TODO LIST APP         ║
║      Console Edition         ║
╚══════════════════════════════╝");

    Console.ResetColor();

    Console.WriteLine();
}
bool IsOverdue(TaskItem task)
{
    return !task.IsCompleted &&
           task.DueDate.Date < DateTime.Now.Date;
}