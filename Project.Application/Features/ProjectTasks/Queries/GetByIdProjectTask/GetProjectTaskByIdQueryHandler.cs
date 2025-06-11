using Project.Application.Features.ProjectTasks.Queries.UpdateProjectTask;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Queries.GetProjectTaskById
{
    public class GetProjectTaskByIdQueryHandler : IQueryHandler<GetProjectTaskByIdQuery, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProjectTaskByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Retrieves a project task by its unique identifier.
        /// </summary>
        /// <param name="command">The query containing the unique identifier of the project task to retrieve.</param>
        /// <returns>The project task associated with the specified identifier.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if no project task is found with the specified identifier.</exception>
        public async Task<ProjectTask> HandleAsync(GetProjectTaskByIdQuery command)
        {
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);

            if (projectTask == null)
                throw new KeyNotFoundException(MessageConstants.NotFound);

            return projectTask;
        }
    }
}
