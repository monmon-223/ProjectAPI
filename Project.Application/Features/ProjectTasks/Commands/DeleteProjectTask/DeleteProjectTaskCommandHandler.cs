using Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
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

        public async Task HandleAsync(DeleteProjectTaskCommand command)
        {
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new KeyNotFoundException("Không tìm thấy department");

            _unitOfWork.GetRepository<ProjectTask>().Delete(projectTask);
            await _unitOfWork.SaveAsync();
        }

    }
}
