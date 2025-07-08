using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectByDepartment.Queries
{
    public class GetProjectByDepartmentQueryHandler : IQueryHandler<GetProjectByDepartmentQuery, List<ProjectInfo>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentService _departmentService;
        List<ProjectInfo> allProjects = new List<ProjectInfo>();

        public GetProjectByDepartmentQueryHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
        }
        public async Task<List<ProjectInfo>> HandleAsync(GetProjectByDepartmentQuery query)
        {

            IEnumerable<DepartmentProject> departmentProjects = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.DepartmentId == query.DepartmentId);

            if (!departmentProjects.Any())
            {
                throw new BadRequestException("No projects found for this department.");
            }

            //Check người dùng nếu không phải công ty trong công ty không
            DepartmentProject? dpProject = departmentProjects.FirstOrDefault();
            var isInDepartment = await _departmentService.GetAllDepartmentsAsync();
            if (!isInDepartment.Any(t => t.Id == dpProject.DepartmentId))
            {
                throw new BadRequestException("Forbidden – You don't have permission to interact this project.");
            }

            foreach (DepartmentProject dp in departmentProjects)
            {
                IEnumerable<ProjectInfo> projects = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(p => p.Id == dp.ProjectId);
                if (projects.Any())
                {
                    allProjects.AddRange(projects);
                }
            }
            return allProjects;
        }
    }
}
