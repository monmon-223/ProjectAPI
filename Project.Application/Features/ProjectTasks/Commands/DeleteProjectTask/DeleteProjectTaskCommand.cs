using Project.Application.Interfaces.CQRS.Commands;

namespace Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask
{
    public class DeleteProjectTaskCommand : ICommand
    {
        public required string Id { get; set; }
    }
}