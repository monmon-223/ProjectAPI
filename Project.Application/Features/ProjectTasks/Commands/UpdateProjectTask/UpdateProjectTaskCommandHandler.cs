using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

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
        /// <item>Checks for circular parent-child relationships if ParentProjectTaskId is provided.</item>
        /// <item>Ensures that the due date and expire date are converted to UTC if provided.</item> <item>Updates the
        /// project task with the provided values and saves the changes to the repository.</item> </list></remarks>
        /// <param name="command">The <see cref="UpdateProjectTaskCommand"/> containing the details of the project task to update.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The result contains the updated
        /// <see cref="ProjectTask"/> object.</returns>
        /// <exception cref="BadRequestException">Thrown if the specified user ID or parent task ID does not exist, 
        /// if a circular reference is detected, or if the task ID is not found.</exception>
        public async Task<ProjectTask> HandleAsync(UpdateProjectTaskCommand command)
        {
            // Check user permission
            List<string> claimList = await _claimService.GetUserClaims();
            if (!claimList.Contains("PUT: /api/projecttasks/{id}"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            // Validate command
            ProjectTaskValidator.ValidateUpdateProjectTask(command);

            // Find task to update
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new BadRequestException(MessageConstants.NotFound);

            // Check if user exists
            if (!string.IsNullOrWhiteSpace(command.UserId) && !string.IsNullOrEmpty(command.UserId))
            {
                bool isExist = await _accountService.IsAccountExistAsync(command.UserId);
                if (!isExist)
                    throw new BadRequestException("User Id: " + MessageConstants.NotFound);
            }

            // Check if parent task exists and prevent circular reference
            if (!string.IsNullOrWhiteSpace(command.ParentProjectTaskId) && !string.IsNullOrEmpty(command.ParentProjectTaskId))
            {
                ProjectTask? parentTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.ParentProjectTaskId);
                if (parentTask == null)
                    throw new BadRequestException($"Parent Project Task Id: {MessageConstants.NotFound}");

                // Check for circular reference
                await CheckForCircularReference(command.Id, command.ParentProjectTaskId, _unitOfWork);
            }

            // Convert dates to UTC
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

            // Update fields
            projectTask.Name = !string.IsNullOrWhiteSpace(command.Name) ? command.Name : projectTask.Name;
            projectTask.Note = !string.IsNullOrWhiteSpace(command.Note) ? command.Note : projectTask.Note;
            projectTask.Status = !string.IsNullOrWhiteSpace(command.Status) ? command.Status : projectTask.Status;
            projectTask.UserId = !string.IsNullOrWhiteSpace(command.UserId) ? command.UserId : projectTask.UserId;
            projectTask.DueDate = dueDate ?? projectTask.DueDate;
            projectTask.ExpireDate = expireDate ?? projectTask.ExpireDate;
            projectTask.ParentProjectTaskId = command.ParentProjectTaskId ?? projectTask.ParentProjectTaskId;

            // Update in repository
            _unitOfWork.GetRepository<ProjectTask>().Update(projectTask);
            await _unitOfWork.SaveAsync();
            return projectTask;
        }

        /// <summary>
        /// Checks for circular references in the parent-child task hierarchy.
        /// </summary>
        /// <param name="taskId">The ID of the task being updated.</param>
        /// <param name="parentTaskId">The ID of the parent task to check.</param>
        /// <param name="unitOfWork">The unit of work for database access.</param>
        /// <exception cref="BadRequestException">Thrown if a circular reference is detected.</exception>
        private async Task CheckForCircularReference(string taskId, string parentTaskId, IUnitOfWork unitOfWork)
        {
            var visited = new HashSet<string>();
            var currentTaskId = parentTaskId;

            while (!string.IsNullOrEmpty(currentTaskId))
            {
                if (visited.Contains(currentTaskId))
                {
                    throw new BadRequestException("Circular reference detected in parent-child task hierarchy.");
                }

                visited.Add(currentTaskId);
                var task = await unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(currentTaskId);
                if (task == null)
                {
                    break; // Task not found, stop checking
                }

                if (task.Id == taskId)
                {
                    throw new BadRequestException("Circular reference detected: Task cannot be its own ancestor.");
                }

                currentTaskId = task.ParentProjectTaskId;
            }
        }
    }
}