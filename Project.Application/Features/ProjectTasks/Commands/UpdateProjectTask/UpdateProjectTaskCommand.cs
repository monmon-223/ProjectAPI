using Project.Application.Interfaces.CQRS.Commands;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask
{
    public class UpdateProjectTaskCommand : ICommand<ProjectTask>
    {
        public string Id { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string? UserId { get; set; }
        public string? ParentProjectTaskId { get; set; }
    }
}