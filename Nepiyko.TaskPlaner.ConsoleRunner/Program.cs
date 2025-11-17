using System;
using Nepiyko.TaskPlanner.DataAccess;
using Nepiyko.TaskPlanner.DataAccess.Abstractions;
using Nepiyko.TaskPlanner.Domain.Logic;
using Nepiyko.TaskPlanner.Domain.Models;
using Nepiyko.TaskPlanner.Domain.Models.Enums;

namespace Nepiyko.TaskPlanner.ConsoleRunner
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            IWorkItemsRepository repo = new FileWorkItemsRepository();
            SimpleTaskPlanner planner = new SimpleTaskPlanner();

            Console.WriteLine("Task Planner");
            Console.WriteLine("============");

            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("[A] Add work item");
                Console.WriteLine("[B] Build a plan");
                Console.WriteLine("[M] Mark work item as completed");
                Console.WriteLine("[R] Remove a work item");
                Console.WriteLine("[Q] Quit");

                Console.Write("\nEnter command: ");
                var cmd = Console.ReadLine().Trim().ToUpper();

                switch (cmd)
                {
                    case "A":
                        AddWorkItem(repo);
                        break;

                    case "B":
                        BuildPlan(repo, planner);
                        break;

                    case "M":
                        MarkCompleted(repo);
                        break;

                    case "R":
                        RemoveItem(repo);
                        break;

                    case "Q":
                        repo.SaveChanges();
                        Console.WriteLine("Changes saved. Exiting...");
                        return;

                    default:
                        Console.WriteLine("Unknown command.");
                        break;
                }
            }
        }

        // -------------------------
        // Add WorkItem
        // -------------------------
        private static void AddWorkItem(IWorkItemsRepository repo)
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Description: ");
            string desc = Console.ReadLine();

            Console.Write("Due date (dd.MM.yyyy): ");
            DateTime dueDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Priority (None,Low,Medium,High,Urgent): ");
            Priority priority =
                Enum.Parse<Priority>(Console.ReadLine(), true);

            Console.Write("Complexity (None,Minutes,Hours,Days,Weeks): ");
            Complexity complexity =
                Enum.Parse<Complexity>(Console.ReadLine(), true);

            WorkItem item = new WorkItem(
                title, desc, dueDate, priority, complexity);

            Guid id = repo.Add(item);
            repo.SaveChanges();

            Console.WriteLine($"Work item added. ID = {id}");
        }

        // -------------------------
        // Build Plan
        // -------------------------
        private static void BuildPlan(
            IWorkItemsRepository repo,
            SimpleTaskPlanner planner)
        {
            var all = repo.GetAll();
            var sorted = planner.CreatePlan(all);

            Console.WriteLine("\nPlanned Work Items:");
            foreach (var item in sorted)
            {
                Console.WriteLine(
                    $"{item.Id} | {item.Title} | due {item.DueDate:dd.MM.yyyy} | {item.Priority}");
            }
        }

        // -------------------------
        // Mark Completed
        // -------------------------
        private static void MarkCompleted(IWorkItemsRepository repo)
        {
            Console.Write("Enter WorkItem ID: ");
            if (!Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                Console.WriteLine("Invalid GUID.");
                return;
            }

            var item = repo.Get(id);
            if (item == null)
            {
                Console.WriteLine("Work item not found.");
                return;
            }

            item.IsCompleted = true;
            repo.Update(item);
            repo.SaveChanges();

            Console.WriteLine("Work item marked as completed.");
        }

        // -------------------------
        // Remove
        // -------------------------
        private static void RemoveItem(IWorkItemsRepository repo)
        {
            Console.Write("Enter WorkItem ID: ");
            if (!Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                Console.WriteLine("Invalid GUID.");
                return;
            }

            if (repo.Remove(id))
            {
                repo.SaveChanges();
                Console.WriteLine("Work item removed.");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }
    }
}
