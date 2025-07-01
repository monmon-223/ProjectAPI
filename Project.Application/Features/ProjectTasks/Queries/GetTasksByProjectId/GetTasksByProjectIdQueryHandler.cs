using Project.Application.Common;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Project.Application.Features.ProjectTasks.Queries.GetTasksByProjectId
{


    public class GetTasksByProjectIdQueryHandler : IQueryHandler<GetTasksByProjectIdQuery, PageResult<ProjectTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetTasksByProjectIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Xử lý yêu cầu lấy danh sách các nhiệm vụ có phân trang theo ProjectId
        /// </summary>
        /// <param name="query">Đối tượng truy vấn chứa thông tin phân trang, sắp xếp và ProjectId</param>
        /// <returns>
        /// Chứa danh sách các nhiệm vụ, tổng số bản ghi, chỉ mục trang hiện tại và kích thước trang
        /// </returns>
        public async Task<PageResult<ProjectTaskResponse>> HandleAsync(GetTasksByProjectIdQuery query)
        {
            Expression<Func<ProjectTask, ProjectTaskResponse>> selector = ObjectMapperExtensions.CreateMapExpression<ProjectTask, ProjectTaskResponse>();

            Func<IQueryable<ProjectTask>, IOrderedQueryable<ProjectTask>> orderByFunc = GetOrderByFunc(query.SortColumn, query.SortDirection);

            string currentUserId = _currentUser.UserId;
            if (string.IsNullOrEmpty(currentUserId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            Console.WriteLine("UserId: " + currentUserId);
            Console.WriteLine("ProjectId: " + query.ProjectId);

            // Lấy danh sách nhiệm vụ theo ProjectId
            IEnumerable<ProjectTaskResponse> tasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(
                predicate: p => p.ProjectId == query.ProjectId && p.UserId == currentUserId,
                orderBy: orderByFunc,
                selector: selector,
                pageIndex: query.Index,
                pageSize: query.PageSize
            );

            // Tính tổng số nhiệm vụ
            IEnumerable<ProjectTask> totalTasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(
                predicate: p => p.ProjectId == query.ProjectId && p.UserId == currentUserId
            );
            int totalCount = totalTasks.Count();

            return new PageResult<ProjectTaskResponse>(tasks, totalCount, query.Index, query.PageSize);
        }

        private Func<IQueryable<ProjectTask>, IOrderedQueryable<ProjectTask>> GetOrderByFunc(string? sortColumn, string? sortDirection)
        {
            bool ascending = string.IsNullOrEmpty(sortDirection) || sortDirection.ToLower() != "desc";

            return sortColumn?.ToLower() switch
            {
                "name" => q => ascending ? q.OrderBy(a => a.Name) : q.OrderByDescending(a => a.Name),
                "note" => q => ascending ? q.OrderBy(a => a.Note) : q.OrderByDescending(a => a.Note),
                "status" => q => ascending ? q.OrderBy(a => a.Status) : q.OrderByDescending(a => a.Status),
                "duedate" => q => ascending ? q.OrderBy(a => a.DueDate) : q.OrderByDescending(a => a.DueDate),
                "expiredate" => q => ascending ? q.OrderBy(a => a.ExpireDate) : q.OrderByDescending(a => a.ExpireDate),
                _ => q => q.OrderBy(a => a.CreatedAt) // fallback nếu không có sortColumn
            };
        }
    }
}