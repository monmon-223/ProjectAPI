using Project.Application.Interfaces.CQRS.Commands;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Commands.CreateProject
{
    public class CreateProjectCommand : ICommand<ProjectInfo>
    {
        public string Name { get; set; } = string.Empty;
        public DateTimeOffset DueDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset ExpireDate { get; set; }
    }
}
