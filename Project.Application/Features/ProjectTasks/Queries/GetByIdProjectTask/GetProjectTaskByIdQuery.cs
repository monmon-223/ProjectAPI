using Project.Application.Interfaces.CQRS.Queries;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Queries.UpdateProjectTask
{
    public class GetProjectTaskByIdQuery : IQuery<ProjectTask>
    {
        public required string Id { get; set; }
    }
}
