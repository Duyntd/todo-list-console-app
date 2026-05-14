using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo_list.Enums.TodoListConsoleApp.Enums;

namespace Todo_list.Helpers
{
    public static class InputHelper
    {
        public static string GetRequiredString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                ShowError("Input cannot be empty!");
            }
        }

        public static int GetValidInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                bool isNumber = int.TryParse(Console.ReadLine(), out int number);

                if (isNumber)
                {
                    return number;
                }

                ShowError("Please enter a valid number!");
            }
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(message);

            Console.ResetColor();
        }

        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(message);

            Console.ResetColor();
        }

        public static PriorityLevel GetPriority()
        {
            while (true)
            {
                Console.WriteLine("Select Priority:");
                Console.WriteLine("1. Low");
                Console.WriteLine("2. Medium");
                Console.WriteLine("3. High");

                int choice = GetValidInt("Choose: ");

                switch (choice)
                {
                    case 1:
                        return PriorityLevel.Low;

                    case 2:
                        return PriorityLevel.Medium;

                    case 3:
                        return PriorityLevel.High;

                    default:
                        ShowError("Invalid priority!");
                        break;
                }
            }
        }

        public static DateTime GetValidDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                bool isValid = DateTime.TryParse(
                    Console.ReadLine(),
                    out DateTime date);

                if (isValid)
                {
                    return date;
                }

                ShowError("Invalid date format!");
            }
        }



    }
}
