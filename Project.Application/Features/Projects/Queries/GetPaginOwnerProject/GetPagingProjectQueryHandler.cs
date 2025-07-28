using Project.Application.Common;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Queries.GetPagingOwnerProject
{
    public class GetPagingOwnerProjectQueryHandler : IQueryHandler<GetPagingOwnerProjectQuery, PageResult<ProjectOwnerResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetPagingOwnerProjectQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        /// <summary>
        /// Xử lý yêu cầu lấy danh sách các dự án có phân trang
        /// </summary>
        /// <param name="query">Đối tượng truy vấn chứa thông tin phân trang như chỉ mục trang và kích thước trang</param>
        /// <returns>
        /// chứa danh sách các dự án
        /// tổng số bản ghi, chỉ mục trang hiện tại và kích thước trang
        /// </returns>
        public async Task<PageResult<ProjectOwnerResponse>> HandleAsync(GetPagingOwnerProjectQuery query)
        {
            var selector = ObjectMapperExtensions.CreateMapExpression<ProjectInfo, ProjectOwnerResponse>();

            var orderByFunc = GetOrderByFunc(query.SortColumn, query.SortDirection);

            IEnumerable<ProjectOwnerResponse> project = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(
                predicate: p => p.CreatedBy == _currentUser.UserId,
                orderBy: orderByFunc,
                selector: selector,
                pageIndex: query.Index,
                pageSize: query.PageSize
                );
            List<string> projectIdsInCurrentPage = project.Select(p => p.Id).ToList();
            IEnumerable<ProjectTask> projectTasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(pt => pt.ParentProjectTaskId == null && projectIdsInCurrentPage.Contains(pt.ProjectId));
            IEnumerable<IGrouping<string, ProjectTask>> group = projectTasks.GroupBy(pt => pt.ProjectId);
            // chuyen sang dictionary
            Dictionary<string, List<ProjectTask>> dictionary = group.ToDictionary(g => g.Key, g => g.ToList());
            // duyet qua tung project
            foreach (var projectResponse in project)
            {
                int totalTask = 0;
                int completedTask = 0;
                int progressPercentage = 0;
                if (dictionary.TryGetValue(projectResponse.Id, out var tasksForThisProject))
                {
                    totalTask = tasksForThisProject.Count;
                    completedTask = tasksForThisProject.Count(pt => pt.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase)); if (totalTask > 0)
                    {
                        progressPercentage = (int)Math.Round((double)completedTask / totalTask * 100);
                    }
                }
                projectResponse.progress = progressPercentage;
            }
            IEnumerable<ProjectInfo> total = await _unitOfWork.GetRepository<ProjectInfo>().GetAllAsync();
            return new PageResult<ProjectOwnerResponse>(project, total.Count(), query.Index, query.PageSize);
        }

        private Func<IQueryable<ProjectInfo>, IOrderedQueryable<ProjectInfo>> GetOrderByFunc(string? sortColumn, string? sortDirection)
        {
            var ascending = string.IsNullOrEmpty(sortDirection) || sortDirection.ToLower() != "desc";

            return sortColumn?.ToLower() switch
            {
                "name" => q => ascending ? q.OrderBy(a => a.Name) : q.OrderByDescending(a => a.Name),
                "note" => q => ascending ? q.OrderBy(a => a.DueDate) : q.OrderByDescending(a => a.DueDate),
                "description" => q => ascending ? q.OrderBy(a => a.Description) : q.OrderByDescending(a => a.Description),
                "createdat" => q => ascending ? q.OrderBy(a => a.CreatedAt) : q.OrderByDescending(a => a.CreatedAt),
                _ => q => q.OrderBy(a => a.CreatedAt) // fallback nếu không có sortColumn
            };
        }
    }
}
