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

        /// <summary>
        /// Handles the query to retrieve a paginated list of project tasks.
        /// </summary>
        /// <remarks>The method retrieves project tasks from the data source, orders them by their
        /// creation date, and maps them to the <see cref="ProjectTaskResponse"/> type. The result includes only the
        /// tasks for the specified page, based on the provided pagination parameters.</remarks>
        /// <param name="query">The query containing pagination parameters, including the page index and page size.</param>
        /// <returns>A <see cref="PageResult{T}"/> containing a collection of <see cref="ProjectTaskResponse"/> objects that
        /// represent the project tasks for the specified page, along with pagination metadata.</returns>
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