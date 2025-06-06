using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.CreateProjectTask
{
    public class CreateProjectTaskCommandHandler : ICommandHandler<CreateProjectTaskCommand, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateProjectTaskCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProjectTask> HandleAsync(CreateProjectTaskCommand command)
        {
            // Validate toàn bộ command
            //DepartmentValidator.ValidateCreateDepartment(command);

            IEnumerable<ProjectTask> existingProjectTask = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(p => p.Name == command.Name);
            if (existingProjectTask.Any())
                throw new BadRequestException($"ProjectTask với Name {command.Name} đã tồn tại.");

            // Kiểm tra xem công ty có tồn tại không nếu CompanyId được cung cấp
            //if (!string.IsNullOrWhiteSpace(command.CompanyId))
            //{
            //    Company? company = await _unitOfWork.GetRepository<Company>().GetByIdAsync(command.CompanyId);
            //    if (company == null)
            //        throw new BadRequestException(" company không tồn tại.");
            //}

            ProjectTask projectTask = new()
            {
                Name = command.Name,
                Note = command.Note,
                Status = command.Status?.ToLower() == "true" || command.Status?.ToLower() == "1" || command.Status?.ToLower() == "yes",
                DueDate = command.DueDate,
                ExpireDate = command.ExpireDate,
                UserId = command.UserId,
                ProjectId = command.ProjectId

            };

            await _unitOfWork.GetRepository<ProjectTask>().AddAsync(projectTask);
            await _unitOfWork.SaveAsync();
            return projectTask;
        }
    }
}