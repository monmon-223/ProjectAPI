using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.CreateProjectTask
{
    public class CreateProjectTaskCommandHandler : ICommandHandler<CreateProjectTaskCommand, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;

        public CreateProjectTaskCommandHandler(IUnitOfWork unitOfWork, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _accountService = accountService;
        }

        public async Task<ProjectTask> HandleAsync(CreateProjectTaskCommand command)
        {
            // Validate toàn bộ command
            IEnumerable<ProjectTask> existingProjectTask = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(p => p.Name == command.Name);
            if (existingProjectTask.Any())
                throw new BadRequestException($"ProjectTask với Name {command.Name} đã tồn tại.");

            bool isExist = await _accountService.IsAccountExistAsync(command.UserId);
            if (!isExist)
                throw new BadRequestException("Represent Id: " + MessageConstants.NotFound);

            if (!string.IsNullOrWhiteSpace(command.ProjectId))
            {
                ProjectInfo? projectId = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.ProjectId);
                if (projectId == null)
                    throw new BadRequestException($"Project Id:{MessageConstants.NotFound}");
            }

            // Chuyển đổi Status từ chuỗi hoặc số sang enum
            ProjectTaskStatus? status = null;
            if (!string.IsNullOrWhiteSpace(command.Status))
            {
                if (Enum.TryParse<ProjectTaskStatus>(command.Status, true, out var parsedStatus))
                {
                    status = parsedStatus;
                }
                else if (int.TryParse(command.Status, out var statusValue) && Enum.IsDefined(typeof(ProjectTaskStatus), statusValue))
                {
                    status = (ProjectTaskStatus)statusValue;
                }
                else
                {
                    throw new BadRequestException($"Giá trị Status '{command.Status}' không hợp lệ. Các giá trị hợp lệ: {string.Join(", ", Enum.GetNames(typeof(ProjectTaskStatus)))} hoặc các số: 0 (Preparing), 1 (InProgress), 2 (Editing), 3 (Completed).");
                }
            }

            // Chuyển đổi DueDate và ExpireDate từ chuỗi (nếu có) thành DateTime với giờ 00:00:00
            DateTime? dueDate = null;
            if (!string.IsNullOrWhiteSpace(command.DueDate?.ToString()))
            {
                if (DateTime.TryParse(command.DueDate.ToString(), out var parsedDate))
                {
                    dueDate = parsedDate.Date; // Lấy phần ngày và đặt giờ thành 00:00:00
                }
                else
                {
                    throw new BadRequestException($"Giá trị DueDate '{command.DueDate}' không hợp lệ. Vui lòng dùng định dạng như 'yyyy-MM-dd'.");
                }
            }

            DateTime? expireDate = null;
            if (!string.IsNullOrWhiteSpace(command.ExpireDate?.ToString()))
            {
                if (DateTime.TryParse(command.ExpireDate.ToString(), out var parsedDate))
                {
                    expireDate = parsedDate.Date; // Lấy phần ngày và đặt giờ thành 00:00:00
                }
                else
                {
                    throw new BadRequestException($"Giá trị ExpireDate '{command.ExpireDate}' không hợp lệ. Vui lòng dùng định dạng như 'yyyy-MM-dd'.");
                }
            }

            ProjectTask projectTask = new()
            {
                Name = command.Name,
                Note = command.Note,
                Status = status ?? ProjectTaskStatus.Preparing,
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