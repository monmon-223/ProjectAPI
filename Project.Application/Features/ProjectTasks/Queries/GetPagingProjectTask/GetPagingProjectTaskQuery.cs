using Project.Application.Common;
using Project.Application.Interfaces.CQRS.Queries;

namespace Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask
{
    public class GetPagingProjectTaskQuery : IQuery<PageResult<ProjectTaskResponse>>
    {
        public int Index { get; set; }
        public int PageSize { get; set; }
    }
}