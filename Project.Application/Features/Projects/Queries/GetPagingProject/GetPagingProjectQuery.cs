using Project.Application.Common;
using Project.Application.Interfaces.CQRS.Queries;

namespace Project.Application.Features.Projects.Queries.GetPagingProject
{
    public class GetPagingProjectQuery : IQuery<PageResult<ProjectResponse>>
    {
        public int PageSize { get; set; }
        public int Index { get; set; }
    }
}
