using System.Linq;
using Nepiyko.TaskPlanner.DataAccess.Abstractions;
using Nepiyko.TaskPlanner.Domain.Models;

namespace Nepiyko.TaskPlanner.Domain.Logic
{
    public class SimpleTaskPlanner
    {
        private readonly IWorkItemsRepository _repository;

        public SimpleTaskPlanner(IWorkItemsRepository repository)
        {
            _repository = repository;
        }

        public WorkItem[] CreatePlan()
        {
            return _repository.GetAll()
                .Where(w => !w.IsCompleted) 
                .OrderByDescending(w => w.Priority)
                .ThenBy(w => w.DueDate) 
                .ThenBy(w => w.Title, System.StringComparer.OrdinalIgnoreCase) 
                .ToArray();
        }
    }
}
