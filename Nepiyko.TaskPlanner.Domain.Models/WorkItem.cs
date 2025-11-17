using System;
using Nepiyko.TaskPlanner.Domain.Models.Enums;

namespace Nepiyko.TaskPlanner.Domain.Models
{
    public class WorkItem
    {
        public WorkItem()
        {
            Id = Guid.NewGuid();
            CreationDate = DateTime.Now;
        }

        public WorkItem(string title, string? description, DateTime dueDate, Priority priority, Complexity complexity)
        {
            Id = Guid.NewGuid();
            CreationDate = DateTime.Now;

            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            Complexity = complexity;
        }

        public Guid Id { get; set; }

        public DateTime CreationDate;
        public DateTime DueDate;
        public Priority Priority;
        public Complexity Complexity;
        public string Title;
        public string Description;
        public bool IsCompleted;

        public WorkItem Clone()
        {
            return new WorkItem()
            {
                Id = this.Id, // якщо треба інший Id — можна змінити на Guid.NewGuid()
                CreationDate = this.CreationDate,
                DueDate = this.DueDate,
                Priority = this.Priority,
                Complexity = this.Complexity,
                Title = this.Title,
                Description = this.Description,
                IsCompleted = this.IsCompleted
            };
        }

        public override string ToString()
        {
            return $"{Title}: due {DueDate:dd.MM.yyyy}, {Priority.ToString().ToLower()} priority";
        }
    }
}
