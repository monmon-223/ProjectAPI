using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Queries.GetByIdProject
{
    public class GetProjectByIdQuery : IQuery<ProjectByIdResponse>
    {
        public required string Id { get; set; }
    }
}
