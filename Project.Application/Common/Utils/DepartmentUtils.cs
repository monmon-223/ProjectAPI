using Project.Application.Exceptions;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Common.Utils
{
    public static class DepartmentUtils
    {
        //kiểm tra project có thuộc department nào của công ty không
        public static async Task IsInCompanyAsync(string projectId, IDepartmentService departmentService, IUnitOfWork unitOfWork)
        {
            // Lấy danh sách DepartmentProject theo ProjectId
            var dpList = await unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.ProjectId == projectId);

            DepartmentProject? dpProject = dpList.FirstOrDefault();
            if (dpProject == null)
            {
                throw new BadRequestException("Project haven't assign to any project or You don't have permission to interact this project.");
            }

            // Lấy danh sách department mà người dùng thuộc về
            var isInDepartment = await departmentService.GetAllDepartmentsAsync();

            // Kiểm tra người dùng có nằm trong phòng ban của project không
            if (!isInDepartment.Any(t => t.Id == dpProject.DepartmentId))
            {
                throw new BadRequestException("Forbidden – You don't have permission to interact this project.");
            }

        }

    }
}
