using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nepiyko.TaskPlanner.Domain.Models.Enums;

namespace Nepiyko.TaskPlanner.Domain.Models
{
    public class WorkItem
    {
        public WorkItem ()
        {

        }

        public WorkItem(string title, string? description, DateTime dueDate, Priority priority, Complexity complexity)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            Complexity = complexity;
        }


        public DateTime CreationDate;
        public DateTime DueDate;
        public Priority Priority;
        public Complexity Complexity;
        public string Title;
        public string Description;
        public bool IsCompleted;

        public override string ToString()
        {
            return $"{Title}: due {DueDate:dd.MM.yyyy}, {Priority.ToString().ToLower()} priority";
        }
    }
}
