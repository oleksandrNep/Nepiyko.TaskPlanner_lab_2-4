using Moq;
using Nepiyko.TaskPlanner.Domain.Models;
using Nepiyko.TaskPlanner.Domain.Models.Enums;
using Nepiyko.TaskPlanner.DataAccess.Abstractions;
using Nepiyko.TaskPlanner.Domain.Logic;

namespace Nepiyko.TaskPlanner.Domain.Logic.Tests
{
    public class SimpleTaskPlannerTests
    {
        [Fact]
        public void CreatePlan_ShouldSortAndIgnoreCompleted()
        {
            var now = DateTime.Now;
            var tasks = new[]
            {
                new WorkItem { Id=Guid.NewGuid(), Title="B", Priority=Priority.Low, DueDate=now.AddDays(2), IsCompleted=false },
                new WorkItem { Id=Guid.NewGuid(), Title="A", Priority=Priority.Urgent, DueDate=now.AddDays(1), IsCompleted=false },
                new WorkItem { Id=Guid.NewGuid(), Title="C", Priority=Priority.High, DueDate=now.AddDays(3), IsCompleted=true },
            };

            var mockRepo = new Mock<IWorkItemsRepository>();
            mockRepo.Setup(r => r.GetAll()).Returns(tasks);

            var planner = new SimpleTaskPlanner(mockRepo.Object);

            var result = planner.CreatePlan();

            Assert.Equal(2, result.Length);
            Assert.Equal("A", result.First().Title);
            Assert.DoesNotContain(result, r => r.IsCompleted);
        }

        [Fact]
        public void CreatePlan_SamePriority_ShouldSortByDueDateThenTitle()
        {
            var now = DateTime.Now;
            var tasks = new[]
            {
                new WorkItem { Id=Guid.NewGuid(), Title="b", Priority=Priority.High, DueDate=now.AddDays(2), IsCompleted=false },
                new WorkItem { Id=Guid.NewGuid(), Title="a", Priority=Priority.High, DueDate=now.AddDays(1), IsCompleted=false },
                new WorkItem { Id=Guid.NewGuid(), Title="c", Priority=Priority.High, DueDate=now.AddDays(1), IsCompleted=false },
            };

            var mockRepo = new Mock<IWorkItemsRepository>();
            mockRepo.Setup(r => r.GetAll()).Returns(tasks);

            var planner = new SimpleTaskPlanner(mockRepo.Object);

            var result = planner.CreatePlan();

            Assert.Equal("a", result[0].Title);
            Assert.Equal("c", result[1].Title);
            Assert.Equal("b", result[2].Title);
        }
    }
}