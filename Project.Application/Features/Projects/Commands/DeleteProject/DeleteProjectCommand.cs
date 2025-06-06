using Project.Application.Interfaces.CQRS.Commands;

namespace Project.Application.Features.Projects.Commands.DeleteProject
{
    public class DeleteProjectCommand : ICommand
    {
        public required string Id { get; set; }
    }
}
