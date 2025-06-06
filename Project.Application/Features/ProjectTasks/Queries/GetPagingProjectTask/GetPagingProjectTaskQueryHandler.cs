using Project.Application.Common;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask
{
    public class GetPagingProjectTaskQueryHandler : IQueryHandler<GetPagingProjectTaskQuery, PageResult<ProjectTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagingProjectTaskQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<PageResult<ProjectTaskResponse>> HandleAsync(GetPagingProjectTaskQuery query)
        {
            var selector = ObjectMapperExtensions.CreateMapExpression<ProjectTask, ProjectTaskResponse>();

            IEnumerable<ProjectTaskResponse> a = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(
                predicate: null,
                orderBy: q => q.OrderBy(p => p.CreatedAt),
                selector: selector,
                pageSize: query.PageSize,
                pageIndex: query.Index);

            return new PageResult<ProjectTaskResponse>(a, 1, query.Index, query.PageSize);
        }
    }
}