using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask
{
    public class UpdateProjectTaskCommandHandler : ICommandHandler<UpdateProjectTaskCommand, ProjectTask>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProjectTaskCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProjectTask> HandleAsync(UpdateProjectTaskCommand command)
        {
            // Gọi validator để kiểm tra dữ liệu
            //DepartmentValidator.ValidateUpdateDepartment(command);

            // Tìm để cập nhật
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.Id);
            if (projectTask == null)
                throw new KeyNotFoundException(MessageConstants.NotFound);

            //Check duplicate
            if (command.Name != null)
            {
                var existingprojectTask = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(p => p.Name.ToLower() == command.Name.ToLower());
                if (existingprojectTask.Any())
                    throw new BadRequestException($" với tên {command.Name} đã tồn tại, không thể cập nhật");
            }
            //// Kiểm tra xem công ty có tồn tại không
            //if (!string.IsNullOrWhiteSpace(command.CompanyId))
            //{
            //    Company? company = await _unitOfWork.GetRepository<Company>().GetByIdAsync(command.CompanyId);
            //    if (company == null)
            //        throw new BadRequestException(" company không tồn tại.");
            //}


            projectTask.Name = command.Name ?? projectTask.Name;
            projectTask.Note = command.Note;
            projectTask.Status = command.Status?.ToLower() == "true" || command.Status?.ToLower() == "1" || command.Status?.ToLower() == "yes";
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