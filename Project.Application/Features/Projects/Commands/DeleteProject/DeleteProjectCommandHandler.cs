using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;
using Project.Application.Common.Utils;

namespace Project.Application.Features.Projects.Commands.DeleteProject
{
    public class DeleteProjectCommandHandler : ICommandHandler<DeleteProjectCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IClaimService _claimService;
        private readonly IDepartmentService _departmentService;

        public DeleteProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IClaimService claimService, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _claimService = claimService;
            _departmentService = departmentService;
        }

        public async Task HandleAsync(DeleteProjectCommand command)
        {
            // check User có quyền xóa dự án không
            List<string> claimList = await _claimService.GetUserClaims();
            if (!claimList.Contains("DELETE: /api/projectinfos/{id}"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            // Tìm project theo Id
            ProjectInfo? project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.Id);
            if (project == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }

            //check phải project của công ty mình không
            await DepartmentUtils.IsInCompanyAsync(command.Id, _departmentService, _unitOfWork);
            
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
