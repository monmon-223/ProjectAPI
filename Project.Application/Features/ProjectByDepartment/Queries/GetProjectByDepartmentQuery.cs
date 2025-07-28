using Project.Application.Interfaces.CQRS.Queries;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectByDepartment.Queries
{
    public class GetProjectByDepartmentQuery : IQuery<List<ProjectByDepartmentResponse>>
    {
        public required string DepartmentId { get; set; }
    }
}
