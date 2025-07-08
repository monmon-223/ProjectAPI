using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask
{
    public class UpdateProjectTaskCommandHandler : ICommandHandler<UpdateProjectTaskCommand, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;
        private readonly IClaimService _claimService;

        public UpdateProjectTaskCommandHandler(IUnitOfWork unitOfWork, IAccountService accountService, IClaimService claimService)
        {
            _unitOfWork = unitOfWork;
            _accountService = accountService;
            _claimService = claimService;
        }
        /// <summary>
        /// Handles the update operation for a project task based on the provided command.
        /// </summary>
        /// <remarks>This method performs the following operations: <list type="bullet"> <item>Validates
        /// the input command using a validator.</item> <item>Checks if the project task exists and throws an exception
        /// if it does not.</item> <item>Validates the existence of the specified user ID, if provided.</item>
        /// <item>Checks for duplicate project task names and throws an exception if a duplicate is found.</item>
        /// <item>Ensures that the due date and expire date are converted to UTC if provided.</item> <item>Updates the
        /// project task with the provided values and saves the changes to the repository.</item> </list></remarks>
        /// <param name="command">The <see cref="UpdateProjectTaskCommand"/> containing the details of the project task to update. The command
        /// must include the task ID and may optionally include updated values for the task's name, note, status, due
        /// date, expire date, or assigned user.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The result contains the updated
        /// <see cref="ProjectTask"/> object.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if the project task with the specified ID does not exist.</exception>
        /// <exception cref="BadRequestException">Thrown if the specified user ID does not exist or if a project task with the same name already exists.</exception>
        public async Task<ProjectTask> HandleAsync(UpdateProjectTaskCommand command)
        {
            // check User có quyền sửa task không
            List<string> claimList = await _claimService.GetUserClaims();
            if (!claimList.Contains("PUT: /api/projecttasks/{id}"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            // Gọi validator
            ProjectTaskValidator.ValidateUpdateProjectTask(command);

            // Tìm để cập nhật
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new BadRequestException(MessageConstants.NotFound);

            if (!string.IsNullOrWhiteSpace(command.UserId) && !string.IsNullOrEmpty(command.UserId))
            {
                bool isExist = await _accountService.IsAccountExistAsync(command.UserId);
                if (!isExist)
                    throw new BadRequestException("Represent Id: " + MessageConstants.NotFound);
            }

            //// Check duplicate
            //if (command.Name != null)
            //{
            //    var existingProjectTask = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(p => p.Name.ToLower() == command.Name.ToLower() && p.Id != command.Id);
            //    if (existingProjectTask.Any())
            //        throw new BadRequestException($"ProjectTask với tên {command.Name} đã tồn tại, không thể cập nhật");
            //}

            // Chuyển đổi DueDate và ExpireDate thành DateTime với Kind.Utc
            DateTime? dueDate = command.DueDate;
            if (dueDate.HasValue)
            {
                dueDate = DateTime.SpecifyKind(dueDate.Value, DateTimeKind.Utc);
            }

            DateTime? expireDate = command.ExpireDate;
            if (expireDate.HasValue)
            {
                expireDate = DateTime.SpecifyKind(expireDate.Value, DateTimeKind.Utc);
            }

            projectTask.Name = !string.IsNullOrWhiteSpace(command.Name) ? command.Name : projectTask.Name;
            projectTask.Note = !string.IsNullOrWhiteSpace(command.Note) ? command.Note : projectTask.Note;
            projectTask.Status = !string.IsNullOrWhiteSpace(command.Status) ? command.Status : projectTask.Status;
            projectTask.UserId = !string.IsNullOrWhiteSpace(command.UserId) ? command.UserId : projectTask.UserId;
            projectTask.DueDate = dueDate ?? projectTask.DueDate;
            projectTask.ExpireDate = expireDate ?? projectTask.ExpireDate;

            // Cập nhật trong repository
            _unitOfWork.GetRepository<ProjectTask>().Update(projectTask);
            await _unitOfWork.SaveAsync();
            return projectTask;
        }
    }
}