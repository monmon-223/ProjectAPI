using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Application.Features.ProjectTasks.Commands.CreateProjectTask
{
    public class CreateProjectTaskCommandHandler : ICommandHandler<CreateProjectTaskCommand, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;
        private readonly IDepartmentService _departmentService;
        private readonly IClaimService _claimService;

        public CreateProjectTaskCommandHandler(IUnitOfWork unitOfWork, IAccountService accountService, IDepartmentService departmentService, IClaimService claimService)
        {
            _unitOfWork = unitOfWork;
            _accountService = accountService;
            _departmentService = departmentService;
            _claimService = claimService;
        }

        /// <summary>
        /// Handles the creation of a new project task based on the provided command.
        /// </summary>
        /// <remarks>This method validates the input command, checks for existing project tasks with the
        /// same name, verifies the existence of the associated user and project (if provided), ensures that date
        /// values are converted to UTC, and checks for circular parent-child relationships. If any validation fails, 
        /// an appropriate exception is thrown.</remarks>
        /// <param name="command">The <see cref="CreateProjectTaskCommand"/> containing the details of the project task to be created.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the asynchronous operation, with a result of the created <see
        /// cref="ProjectTask"/>.</returns>
        /// <exception cref="BadRequestException">Thrown if: <list type="bullet"> <item><description>A project task with the same name already
        /// exists.</description></item> <item><description>The specified user does not exist.</description></item>
        /// <item><description>The specified project does not exist.</description></item> <item><description>The specified parent task does not exist.</description></item>
        /// <item><description>A circular parent-child relationship is detected.</description></item> </list></exception>
        public async Task<ProjectTask> HandleAsync(CreateProjectTaskCommand command)
        {
            // Check user permission
            List<string> claimList = await _claimService.GetUserClaims();
            if (!claimList.Contains("POST: /api/projecttasks"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            // Validate command
            ProjectTaskValidator.ValidateCreateProjectTask(command);

            // Check if project belongs to company
            await DepartmentUtils.IsInCompanyAsync(command.ProjectId, _departmentService, _unitOfWork);

            // Check if user exists
            if (!string.IsNullOrEmpty(command.UserId) && !string.IsNullOrWhiteSpace(command.UserId))
            {
                bool isExist = await _accountService.IsAccountExistAsync(command.UserId);
                if (!isExist)
                    throw new BadRequestException("Account Id: " + MessageConstants.NotFound);
            }

            // Check if project exists
            if (!string.IsNullOrWhiteSpace(command.ProjectId) && !string.IsNullOrEmpty(command.ProjectId))
            {
                ProjectInfo? project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.ProjectId);
                if (project == null)
                    throw new BadRequestException($"Project Id: {MessageConstants.NotFound}");
            }

            // Check if parent task exists and prevent circular reference
            if (!string.IsNullOrWhiteSpace(command.ParentProjectTaskId) && !string.IsNullOrEmpty(command.ParentProjectTaskId))
            {
                ProjectTask? parentTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.ParentProjectTaskId);
                if (parentTask == null)
                    throw new BadRequestException($"Parent Project Task Id: {MessageConstants.NotFound}");
            }

            // Convert dates to UTC
            DateTime? dueDate = null;
            if (command.DueDate.HasValue)
            {
                dueDate = DateTime.SpecifyKind(command.DueDate.Value, DateTimeKind.Utc);
            }

            DateTime? expireDate = null;
            if (command.ExpireDate.HasValue)
            {
                expireDate = DateTime.SpecifyKind(command.ExpireDate.Value, DateTimeKind.Utc);
            }

            ProjectTask projectTask = new()
            {
                Name = command.Name,
                Note = command.Note,
                Status = command.Status ?? "Preparing",
                DueDate = dueDate,
                ExpireDate = expireDate,
                UserId = command.UserId,
                ProjectId = command.ProjectId,
                ParentProjectTaskId = command.ParentProjectTaskId
            };

            // Check for circular reference after creating the task
            if (!string.IsNullOrWhiteSpace(command.ParentProjectTaskId))
            {
                await CheckForCircularReference(projectTask.Id, command.ParentProjectTaskId, _unitOfWork);
            }

            await _unitOfWork.GetRepository<ProjectTask>().AddAsync(projectTask);
            await _unitOfWork.SaveAsync();
            return projectTask;
        }

        /// <summary>
        /// Checks for circular references in the parent-child task hierarchy.
        /// </summary>
        /// <param name="taskId">The ID of the task being created or updated.</param>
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