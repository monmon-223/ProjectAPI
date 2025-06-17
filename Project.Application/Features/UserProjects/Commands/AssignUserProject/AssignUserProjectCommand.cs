using Project.Application.Interfaces.CQRS.Commands;
using Project.Domain.Entities;

namespace Project.Application.Features.UserProjects.Commands.AssignUserProject
{
    public class AssignUserProjectCommand : ICommand<UserProject>
    {
        public required string ProjectId { get; set; }
        public required string UserId { get; set; }
    }
}
