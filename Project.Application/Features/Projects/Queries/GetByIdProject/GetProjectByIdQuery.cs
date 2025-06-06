using Project.Application.Interfaces.CQRS.Queries;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Queries.GetByIdProject
{
    public class GetProjectByIdQuery : IQuery<ProjectInfo>
    {
        public required string Id { get; set; }
    }
}
