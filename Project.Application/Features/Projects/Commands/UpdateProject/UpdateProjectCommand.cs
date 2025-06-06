using Project.Application.Interfaces.CQRS.Commands;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Commands.UpdateProject
{
    public class UpdateProjectCommand : ICommand<ProjectInfo>
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTimeOffset DueDate { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset ExpireDate { get; set; }
    }
}
