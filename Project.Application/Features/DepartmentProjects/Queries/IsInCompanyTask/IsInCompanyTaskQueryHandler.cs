using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.DepartmentProjects.Queries.IsInCompanyTask
{
    public class IsInCompanyTaskQueryHandler : IQueryHandler<IsInCompanyTaskQuery, bool>
    {
        private readonly IDepartmentService _departmentService;
        private readonly IUnitOfWork _unitOfWork;

        public IsInCompanyTaskQueryHandler(IDepartmentService departmentService, IUnitOfWork unitOfWork)
        {
            _departmentService = departmentService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> HandleAsync(IsInCompanyTaskQuery command)
        {
            ProjectTask? projectTask = await _unitOfWork.GetRepository<ProjectTask>().GetByIdAsync(command.TaskId);
            if (projectTask == null)
            {
                return false;
            }

            // Lấy danh sách DepartmentProject theo ProjectId
            var dpList = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.ProjectId == projectTask.ProjectId);

            DepartmentProject? dpProject = dpList.FirstOrDefault();
            if (dpProject == null)
            {
                return false;
            }

            // Lấy danh sách department mà người dùng thuộc về
            var isInDepartment = await _departmentService.GetAllDepartmentsAsync();

            // Kiểm tra người dùng có nằm trong phòng ban của project không
            if (!isInDepartment.Any(t => t.Id == dpProject.DepartmentId))
            {
                return false;
            }

            return true;
        }
    }
}
