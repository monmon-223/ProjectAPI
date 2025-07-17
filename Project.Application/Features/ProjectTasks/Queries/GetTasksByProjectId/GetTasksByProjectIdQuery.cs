using Project.Application.Common;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Interfaces.CQRS.Queries;

namespace Project.Application.Features.ProjectTasks.Queries.GetTasksByProjectId
{
    public class GetTasksByProjectIdQuery : IQuery<PageResult<ProjectTaskResponse>>
    {
        public int PageSize { get; set; }
        public int Index { get; set; }
        public string? SortColumn { get; set; } // "Name", "DueDate", "CreatedAt", "Status", "Note"
        public string? SortDirection { get; set; } // "asc" or "desc"
        public required string ProjectId { get; set; } // ProjectId để tìm kiếm
    }
}
