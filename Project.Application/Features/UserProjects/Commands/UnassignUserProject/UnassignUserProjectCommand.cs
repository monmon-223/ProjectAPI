using Project.Application.Interfaces.CQRS.Commands;

namespace Project.Application.Features.UserProjects.Commands.UnassignUserProject
{
    public class UnassignUserProjectCommand : ICommand
    {
        public required string ProjectId { get; set; }
        public required string UserId { get; set; }
    }
}
