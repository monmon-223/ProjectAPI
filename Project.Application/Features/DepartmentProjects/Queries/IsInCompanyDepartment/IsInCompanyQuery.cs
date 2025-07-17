using Project.Application.Interfaces.CQRS.Queries;

namespace Project.Application.Features.DepartmentProjects.Queries.IsInCompanyDepartment
{
    public class IsInCompanyQuery : IQuery<bool>
    {
        public required string ProjectId { get; set; }
    }
}
