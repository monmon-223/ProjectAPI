using Project.Application.Common;
using Project.Application.Features.Projects.Queries.GetPagingOwnerProject;
using Project.Application.Interfaces.CQRS.Queries;

namespace Project.Application.Features.Projects.Queries.GetPagingProjectsByUserId
{

    public class GetProjectByUserQuery : IQuery<PageResult<ProjectOwnerResponse>>
    {
        public int PageSize { get; set; }
        public int Index { get; set; }
        public string? SortColumn { get; set; } // "Name", "DueDate", "CreatedAt", "Description"
        public string? SortDirection { get; set; } // "asc" or "desc"
    }
}
