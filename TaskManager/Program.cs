using System;
using System.Collections.Generic;

namespace TaskManagerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<TaskItem> tasks = new List<TaskItem>
            {
                new TaskItem(1, "Set up project", "Create initial project structure", true),
                new TaskItem(2, "Design TaskItem class", "Decide on properties and structures", dueDate: DateTime.Today.AddDays(7)),
                new TaskItem(3, "Print tasks", "Write code to display tasks in console")
            
            };

            Console.WriteLine("=== Sample Tasks ===");
            foreach (var task in tasks)
            {
                Console.WriteLine(task);
            }

            Console.WriteLine("\n(Press Enter to exit)");
            Console.ReadLine();
            }
        }
    }
