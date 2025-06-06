using Project.Application.Common;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Queries.GetPagingProject
{
    public class GetPagingProjectQueryHandler : IQueryHandler<GetPagingProjectQuery, PageResult<ProjectResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagingProjectQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Xử lý yêu cầu lấy danh sách các dự án có phân trang
        /// </summary>
        /// <param name="query">Đối tượng truy vấn chứa thông tin phân trang như chỉ mục trang và kích thước trang</param>
        /// <returns>
        /// chứa danh sách các dự án
        /// tổng số bản ghi, chỉ mục trang hiện tại và kích thước trang
        /// </returns>
        public async Task<PageResult<ProjectResponse>> HandleAsync(GetPagingProjectQuery query)
        {
            var selector = ObjectMapperExtensions.CreateMapExpression<ProjectInfo, ProjectResponse>();
            IEnumerable<ProjectResponse> project = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(
                predicate: null,
                orderBy: q => q.OrderBy(p => p.CreatedAt),
                selector: selector,
                pageIndex: query.Index,
                pageSize: query.PageSize
                );
            IEnumerable<ProjectInfo> total = await _unitOfWork.GetRepository<ProjectInfo>().GetAllAsync();
            return new PageResult<ProjectResponse>(project, total.Count(), query.Index, query.PageSize);
        }
    }
}
