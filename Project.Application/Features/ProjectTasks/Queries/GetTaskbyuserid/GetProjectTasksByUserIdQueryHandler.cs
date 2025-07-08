using Project.Application.Common;
using Project.Application.Exceptions;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;


namespace Project.Application.Features.ProjectTasks.Queries.GetProjectTasksByUserId
{


    public class GetPagingProjectTasksByUserIdQueryHandler : IQueryHandler<GetPagingProjectTasksByUserIdQuery, PageResult<ProjectTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetPagingProjectTasksByUserIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Xử lý yêu cầu lấy danh sách các task có phân trang theo ID user hiện tại
        /// </summary>
        /// <param name="query">Đối tượng truy vấn chứa thông tin phân trang như chỉ mục trang và kích thước trang</param>
        /// <returns>
        /// Chứa danh sách các task, tổng số bản ghi, chỉ mục trang hiện tại và kích thước trang
        /// </returns>
        public async Task<PageResult<ProjectTaskResponse>> HandleAsync(GetPagingProjectTasksByUserIdQuery query)
        {
            var selector = ObjectMapperExtensions.CreateMapExpression<ProjectTask, ProjectTaskResponse>();

            var orderByFunc = GetOrderByFunc(query.SortColumn, query.SortDirection);

            string? currentUserId = _currentUser.UserId;
            if (string.IsNullOrEmpty(currentUserId))
                throw new BadRequestException("User is not authenticated.");

            Console.WriteLine("UserId: " + currentUserId);

            IEnumerable<ProjectTaskResponse> tasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(
                predicate: p => p.UserId == currentUserId,
                orderBy: orderByFunc,
                selector: selector,
                pageIndex: query.Index,
                pageSize: query.PageSize
            );

   
            IEnumerable<ProjectTask> totalTasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(
                predicate: p => p.UserId == currentUserId
            );
            int totalCount = totalTasks.Count();

            return new PageResult<ProjectTaskResponse>(tasks, totalCount, query.Index, query.PageSize);
        }

        private Func<IQueryable<ProjectTask>, IOrderedQueryable<ProjectTask>> GetOrderByFunc(string? sortColumn, string? sortDirection)
        {
            var ascending = string.IsNullOrEmpty(sortDirection) || sortDirection.ToLower() != "desc";

            return sortColumn?.ToLower() switch
            {
                "name" => q => ascending ? q.OrderBy(a => a.Name) : q.OrderByDescending(a => a.Name),
                "note" => q => ascending ? q.OrderBy(a => a.Note) : q.OrderByDescending(a => a.Note),
                "status" => q => ascending ? q.OrderBy(a => a.Status) : q.OrderByDescending(a => a.Status),
                "duedate" => q => ascending ? q.OrderBy(a => a.DueDate) : q.OrderByDescending(a => a.DueDate),
                "expiredate" => q => ascending ? q.OrderBy(a => a.ExpireDate) : q.OrderByDescending(a => a.ExpireDate),
                _ => q => q.OrderBy(a => a.CreatedAt) 
            };
        }
    }
}