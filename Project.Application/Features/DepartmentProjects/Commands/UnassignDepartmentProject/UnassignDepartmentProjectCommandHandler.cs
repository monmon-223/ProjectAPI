using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.DepartmentProjects.Commands.UnassignDepartmentProject
{
    public class UnassignDepartmentProjectCommandHandler : ICommandHandler<UnassignDepartmentProjectCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentService _departmentService;

        public UnassignDepartmentProjectCommandHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
        }
        /// <summary>
        /// Xử lý yêu cầu gỡ bỏ DepartmentProject
        /// </summary>
        /// <param name="command">Đối tượng lệnh chứa ID của Department và ID của Project cần gỡ bỏ</param>
        /// <returns>Void</returns>
        /// <exception cref="BadRequestException">
        /// - Không tìm thấy DepartmentProject
        /// </exception>
        public async Task HandleAsync(UnassignDepartmentProjectCommand command)
        {
            IEnumerable<DepartmentProject> existingDepartmentProject = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.DepartmentId == command.DepartmentId && dp.ProjectId == command.ProjectId);
            DepartmentProject? departmentProject = existingDepartmentProject.FirstOrDefault();
            if (departmentProject == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }
            // unassign 
            await _unitOfWork.GetRepository<DepartmentProject>().DeleteAsync(departmentProject);
            await _unitOfWork.SaveAsync();
        }
    }
}
