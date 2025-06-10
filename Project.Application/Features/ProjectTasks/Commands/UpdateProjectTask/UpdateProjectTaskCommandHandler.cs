using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask
{
    public class UpdateProjectTaskCommandHandler : ICommandHandler<UpdateProjectTaskCommand, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;
        public UpdateProjectTaskCommandHandler(IUnitOfWork unitOfWork, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _accountService = accountService;
        }

        public async Task<ProjectTask> HandleAsync(UpdateProjectTaskCommand command)
        {


            // Tìm để cập nhật
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new KeyNotFoundException(MessageConstants.NotFound);
            if (command.UserId != null)
            {
                bool isExist = await _accountService.IsAccountExistAsync(command.UserId);
                if (!isExist)
                    throw new BadRequestException("Represent Id: " + MessageConstants.NotFound);
            }

            //Check duplicate
            if (command.Name != null)
            {
                var existingprojectTask = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(p => p.Name.ToLower() == command.Name.ToLower());
                if (existingprojectTask.Any())
                    throw new BadRequestException($" với tên {command.Name} đã tồn tại, không thể cập nhật");
            }

            projectTask.Name = command.Name ?? projectTask.Name;
            projectTask.Note = command.Note;
            projectTask.Status = command.Status?? ProjectTaskStatus.InProgress;
            projectTask.DueDate = command.DueDate;
            projectTask.ExpireDate = command.ExpireDate;
            projectTask.UserId = command.UserId ?? projectTask.UserId;

            // Cập nhật trong repository
            _unitOfWork.GetRepository<ProjectTask>().Update(projectTask);
            await _unitOfWork.SaveAsync();
            return projectTask;
        }
    }
}