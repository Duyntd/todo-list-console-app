using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListConsoleApp.DTOs
{
    public class DashboardStats
    {
        public int TotalTasks { get; set; }

        public int CompletedTasks { get; set; }

        public int PendingTasks { get; set; }

        public int OverdueTasks { get; set; }

        public int HighPriorityTasks { get; set; }

        public double CompletionRate { get; set; }
    }
}
