using System;
using Nepiyko.TaskPlanner.DataAccess;
using Nepiyko.TaskPlanner.DataAccess.Abstractions;
using Nepiyko.TaskPlanner.Domain.Logic;
using Nepiyko.TaskPlanner.Domain.Models;
using Nepiyko.TaskPlanner.Domain.Models.Enums;

internal static class Program
{
    public static void Main(string[] args)
    {
        IWorkItemsRepository repo = new FileWorkItemsRepository();
        var planner = new SimpleTaskPlanner(repo);

        Console.WriteLine("Task Planner — меню:");
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("[A]dd work item");
            Console.WriteLine("[B]uild a plan");
            Console.WriteLine("[M]ark work item as completed");
            Console.WriteLine("[R]emove a work item");
            Console.WriteLine("[Q]uit the app");
            Console.Write("Choose an option: ");

            var option = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(option)) continue;

            switch (option.Trim().ToUpper())
            {
                case "A":
                    AddWorkItem(repo);
                    break;
                case "B":
                    BuildPlan(planner);
                    break;
                case "M":
                    MarkCompleted(repo);
                    break;
                case "R":
                    RemoveItem(repo);
                    break;
                case "Q":
                    repo.SaveChanges();
                    Console.WriteLine("Changes saved. Exiting.");
                    return;
                default:
                    Console.WriteLine("Unknown option.");
                    break;
            }
        }
    }

    private static void AddWorkItem(IWorkItemsRepository repo)
    {
        Console.Write("Title: ");
        string title = Console.ReadLine();

        Console.Write("Description: ");
        string description = Console.ReadLine();

        Console.Write("Due date (dd.MM.yyyy): ");
        var dueDateInput = Console.ReadLine();
        DateTime dueDate = DateTime.Parse(dueDateInput);

        Console.Write("Priority (None, Low, Medium, High, Urgent): ");
        var priorityInput = Console.ReadLine();
        var priority = Enum.Parse<Priority>(priorityInput, true);

        Console.Write("Complexity (None, Minutes, Hours, Days, Weeks): ");
        var complexityInput = Console.ReadLine();
        var complexity = Enum.Parse<Complexity>(complexityInput, true);

        var item = new WorkItem
        {
            CreationDate = DateTime.Now,
            DueDate = dueDate,
            Priority = priority,
            Complexity = complexity,
            Title = title,
            Description = description,
            IsCompleted = false
        };

        var id = repo.Add(item);
        repo.SaveChanges();

        Console.WriteLine($"Work item added. Id: {id}");
    }

    private static void BuildPlan(SimpleTaskPlanner planner)
    {
        var plan = planner.CreatePlan();
        Console.WriteLine("Plan:");
        foreach (var item in plan)
        {
            Console.WriteLine(item);
        }
    }

    private static void MarkCompleted(IWorkItemsRepository repo)
    {
        Console.Write("Enter Id of work item to mark completed: ");
        var idInput = Console.ReadLine();
        var id = Guid.Parse(idInput);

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

    private static void RemoveItem(IWorkItemsRepository repo)
    {
        Console.Write("Enter Id of work item to remove: ");
        var idInput = Console.ReadLine();
        var id = Guid.Parse(idInput);

        var removed = repo.Remove(id);
        repo.SaveChanges();

        Console.WriteLine(removed ? "Work item removed." : "Work item not found.");
    }
}