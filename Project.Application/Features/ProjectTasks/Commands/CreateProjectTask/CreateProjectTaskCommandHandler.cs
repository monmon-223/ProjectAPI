using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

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
        /// same name,  verifies the existence of the associated user and project (if provided), and ensures that date
        /// values  are converted to UTC. If any validation fails, an appropriate exception is thrown.</remarks>
        /// <param name="command">The <see cref="CreateProjectTaskCommand"/> containing the details of the project task to be created.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the asynchronous operation, with a result of the created <see
        /// cref="ProjectTask"/>.</returns>
        /// <exception cref="BadRequestException">Thrown if: <list type="bullet"> <item><description>A project task with the same name already
        /// exists.</description></item> <item><description>The specified user does not exist.</description></item>
        /// <item><description>The specified project does not exist.</description></item> </list></exception>
        public async Task<ProjectTask> HandleAsync(CreateProjectTaskCommand command)
        {
            // check User có quyền xóa task không
            List<string> claimList = await _claimService.GetUserClaims();
            if (!claimList.Contains("POST: /api/projecttasks"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            // Gọi validator
            ProjectTaskValidator.ValidateCreateProjectTask(command);

            //check phải project của công ty mình không
            await DepartmentUtils.IsInCompanyAsync(command.ProjectId, _departmentService, _unitOfWork);

            //có thể tạo trước mà ko cần gán userId
            if (!string.IsNullOrEmpty(command.UserId) || !string.IsNullOrWhiteSpace(command.UserId))
            {
                bool isExist = await _accountService.IsAccountExistAsync(command.UserId);
                if (!isExist)
                    throw new BadRequestException("Account Id: " + MessageConstants.NotFound);
            }

            if (!string.IsNullOrWhiteSpace(command.ProjectId) || !string.IsNullOrEmpty(command.ProjectId))
            {
                ProjectInfo? projectId = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.ProjectId);
                if (projectId == null)
                    throw new BadRequestException($"Project Id: {MessageConstants.NotFound}");
            }

            // Chuyển đổi DueDate và ExpireDate thành DateTime với Kind.Utc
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
                ProjectId = command.ProjectId
            };

            await _unitOfWork.GetRepository<ProjectTask>().AddAsync(projectTask);
            await _unitOfWork.SaveAsync();
            return projectTask;
        }
    }
}