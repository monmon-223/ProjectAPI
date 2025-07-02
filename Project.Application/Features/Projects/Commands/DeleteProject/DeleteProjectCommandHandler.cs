using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Application.Features.Projects.Commands.DeleteProject
{
    public class DeleteProjectCommandHandler : ICommandHandler<DeleteProjectCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public DeleteProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task HandleAsync(DeleteProjectCommand command)
        {
            // Tìm project theo Id
            ProjectInfo? project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.Id);
            if (project == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }

            // Kiểm tra quyền
            if (project.CreatedBy != _currentUser.UserId)
            {
                throw new BadRequestException(MessageConstants.NoPermissionCompany);
            }

            // Xóa các liên kết DepartmentProject
            IEnumerable<DepartmentProject> departmentProjects = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.ProjectId == command.Id);

            foreach (DepartmentProject dp in departmentProjects)
            {
                _unitOfWork.GetRepository<DepartmentProject>().Delete(dp);
            }

            // Xóa các liên kết UserProject
            IEnumerable<UserProject> userProjects = await _unitOfWork .GetRepository<UserProject>().FindAsync(up => up.ProjectId == command.Id);

            foreach (UserProject up in userProjects)
            {
                _unitOfWork.GetRepository<UserProject>().Delete(up);
            }

            // Xóa các task thuộc project
            IEnumerable<ProjectTask> projectTasks = await _unitOfWork .GetRepository<ProjectTask>().FindAsync(pt => pt.ProjectId == command.Id);

            foreach (ProjectTask pt in projectTasks)
            {
                _unitOfWork.GetRepository<ProjectTask>().Delete(pt);
            }

            // Xóa project chính
            _unitOfWork.GetRepository<ProjectInfo>().Delete(project);

            // Lưu thay đổi
            await _unitOfWork.SaveAsync();
        }
    }
}
