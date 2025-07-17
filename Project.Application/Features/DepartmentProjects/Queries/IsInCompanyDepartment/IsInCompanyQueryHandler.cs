using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.DepartmentProjects.Queries.IsInCompanyDepartment
{
    public class IsInCompanyQueryHandler : IQueryHandler<IsInCompanyQuery, bool>
    {
        private readonly IDepartmentService _departmentService;
        private readonly IUnitOfWork _unitOfWork;

        public IsInCompanyQueryHandler(IDepartmentService departmentService, IUnitOfWork unitOfWork)
        {
            _departmentService = departmentService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> HandleAsync(IsInCompanyQuery command)
        {
            // Lấy danh sách DepartmentProject theo ProjectId
            var dpList = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.ProjectId == command.ProjectId);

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
