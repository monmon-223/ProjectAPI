using Project.Application.Interfaces.CQRS.Queries;

namespace Project.Application.Features.DepartmentProjects.Queries.IsInCompanyTask
{
    public class IsInCompanyTaskQuery : IQuery<bool>
    {
        public required string TaskId { get; set; }
    }
}
