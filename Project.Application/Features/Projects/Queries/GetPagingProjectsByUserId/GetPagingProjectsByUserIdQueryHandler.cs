using Project.Application.Common;
using Project.Application.Features.Projects.Queries.GetPagingOwnerProject;
using Project.Application.Features.Projects.Queries.GetPagingProjectsByUserId;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Project.Application.Features.Projects.Queries.GetProjectByUser
{


    public class GetProjectByUserQueryHandler : IQueryHandler<GetProjectByUserQuery, PageResult<ProjectOwnerResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetProjectByUserQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Xử lý yêu cầu lấy danh sách các dự án có phân trang theo ID user hiện tại
        /// </summary>
        /// <param name="query">Đối tượng truy vấn chứa thông tin phân trang như chỉ mục trang và kích thước trang</param>
        /// <returns>
        /// Chứa danh sách các dự án, tổng số bản ghi, chỉ mục trang hiện tại và kích thước trang
        /// </returns>
        public async Task<PageResult<ProjectOwnerResponse>> HandleAsync(GetProjectByUserQuery query)
        {
            Expression<Func<ProjectInfo, ProjectOwnerResponse>> selector = ObjectMapperExtensions.CreateMapExpression<ProjectInfo, ProjectOwnerResponse>();

            Func<IQueryable<ProjectInfo>, IOrderedQueryable<ProjectInfo>> orderByFunc = GetOrderByFunc(query.SortColumn, query.SortDirection);

            string currentUserId = _currentUser.UserId;
            if (string.IsNullOrEmpty(currentUserId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            Console.WriteLine("UserId: " + currentUserId);

            IEnumerable<UserProject> userProjects = await _unitOfWork.GetRepository<UserProject>().FindAsync(
                predicate: up => up.UserId == currentUserId
            );

            List<string> projectIds = userProjects.Select(up => up.ProjectId).ToList();

            IEnumerable<ProjectOwnerResponse> projects = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(
                predicate: p => projectIds.Contains(p.Id),
                orderBy: orderByFunc,
                selector: selector,
                pageIndex: query.Index,
                pageSize: query.PageSize
            );

            IEnumerable<ProjectInfo> totalProjects = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(
                predicate: p => projectIds.Contains(p.Id)
            );
            int totalCount = totalProjects.Count();

            return new PageResult<ProjectOwnerResponse>(projects, totalCount, query.Index, query.PageSize);
        }

        private Func<IQueryable<ProjectInfo>, IOrderedQueryable<ProjectInfo>> GetOrderByFunc(string? sortColumn, string? sortDirection)
        {
            bool ascending = string.IsNullOrEmpty(sortDirection) || sortDirection.ToLower() != "desc";

            return sortColumn?.ToLower() switch
            {
                "name" => q => ascending ? q.OrderBy(a => a.Name) : q.OrderByDescending(a => a.Name),
                "duedate" => q => ascending ? q.OrderBy(a => a.DueDate) : q.OrderByDescending(a => a.DueDate),
                "description" => q => ascending ? q.OrderBy(a => a.Description) : q.OrderByDescending(a => a.Description),
                "expiredate" => q => ascending ? q.OrderBy(a => a.ExpireDate) : q.OrderByDescending(a => a.ExpireDate),
                _ => q => q.OrderBy(a => a.CreatedAt) // fallback nếu không có sortColumn
            };
        }
    }
}