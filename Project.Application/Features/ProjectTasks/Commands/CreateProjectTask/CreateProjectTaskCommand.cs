using Project.Application.Interfaces.CQRS.Commands;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.CreateProjectTask
{
    public class CreateProjectTaskCommand : ICommand<ProjectTask>
    {
        public string Name { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string ProjectId { get; set; } = string.Empty;
        public string? ParentProjectTaskId { get; set; }
    }
}