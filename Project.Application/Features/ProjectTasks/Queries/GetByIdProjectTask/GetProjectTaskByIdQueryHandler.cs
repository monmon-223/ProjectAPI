using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Features.ProjectTasks.Queries.UpdateProjectTask;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Queries.GetProjectTaskById
{
    public class GetProjectTaskByIdQueryHandler : IQueryHandler<GetProjectTaskByIdQuery, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDepartmentService _departmentService;

        public GetProjectTaskByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _departmentService = departmentService;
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
                throw new BadRequestException("Task Id: "+MessageConstants.NotFound);
            if (_currentUser.Role != "Admin")
            {
                //check phải project của công ty mình không
                await DepartmentUtils.IsInCompanyAsync(projectTask.ProjectId, _departmentService, _unitOfWork);
            }
            return projectTask;
        }
    }
}
