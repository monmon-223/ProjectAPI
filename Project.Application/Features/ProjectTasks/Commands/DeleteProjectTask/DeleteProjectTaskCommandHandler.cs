using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.DeleteProjectTask
{
    public class DeleteProjectTaskCommandHandler : ICommandHandler<DeleteProjectTaskCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentService _departmentService;
        private readonly IClaimService _claimService;

        public DeleteProjectTaskCommandHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService, IClaimService claimService)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
            _claimService = claimService;
        }
        /// <summary>
        /// Handles the deletion of a project task based on the specified command.
        /// </summary>
        /// <param name="command">The command containing the identifier of the project task to be deleted.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if no project task with the specified identifier is found.</exception>
        public async Task HandleAsync(DeleteProjectTaskCommand command)
        {
            // check User có quyền xóa task không
            List<string> claimList = await _claimService.GetUserClaims();
            if (!claimList.Contains("DELETE: /api/projecttasks/{id}"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new BadRequestException("ProjectTask Id: " + MessageConstants.NotFound);

            //check phải project của công ty mình không
            await DepartmentUtils.IsInCompanyAsync(projectTask.ProjectId, _departmentService, _unitOfWork);

            _unitOfWork.GetRepository<ProjectTask>().Delete(projectTask);
            await _unitOfWork.SaveAsync();
        }

    }
}
