using Project.Application.Exceptions;
using Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.DeleteProjectTask
{
    public class DeleteProjectTaskCommandHandler : ICommandHandler<DeleteProjectTaskCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProjectTaskCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Handles the deletion of a project task based on the specified command.
        /// </summary>
        /// <param name="command">The command containing the identifier of the project task to be deleted.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if no project task with the specified identifier is found.</exception>
        public async Task HandleAsync(DeleteProjectTaskCommand command)
        {
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new BadRequestException("ProjectTask Id: " + MessageConstants.NotFound);

            _unitOfWork.GetRepository<ProjectTask>().Delete(projectTask);
            await _unitOfWork.SaveAsync();
        }

    }
}
