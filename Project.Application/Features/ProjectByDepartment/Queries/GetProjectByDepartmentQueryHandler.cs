using Project.Application.Common;
using Project.Application.Exceptions;
using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.ProjectByDepartment.Queries
{
    public class GetProjectByDepartmentQueryHandler : IQueryHandler<GetProjectByDepartmentQuery, List<ProjectByDepartmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentService _departmentService;
        List<ProjectInfo> allProjects = new List<ProjectInfo>();

        public GetProjectByDepartmentQueryHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
        }
        public async Task<List<ProjectByDepartmentResponse>> HandleAsync(GetProjectByDepartmentQuery query)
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
            List<ProjectByDepartmentResponse> projectByDepartmentResponse = new List<ProjectByDepartmentResponse>(); 

            foreach (var pi in allProjects)
            {
                ProjectByDepartmentResponse pbdr = new()
                {
                    Id = pi.Id,
                    Name = pi.Name,
                    Description = pi.Description,
                    DueDate = pi.DueDate,
                    ExpireDate = pi.ExpireDate,
                };
                projectByDepartmentResponse.Add(pbdr);
            }

            List<string> projectIdsInDepartment = departmentProjects.Select(p => p.ProjectId).ToList();
            IEnumerable<ProjectTask> projectTasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(pt => pt.ParentProjectTaskId == null &&
                                                                                          projectIdsInDepartment.Contains(pt.ProjectId));
            IEnumerable<IGrouping<string, ProjectTask>> group = projectTasks.GroupBy(pt => pt.ProjectId);
            Dictionary<string, List<ProjectTask>> dictionary = group.ToDictionary(g => g.Key, g => g.ToList());
            foreach (var projectResponse in projectByDepartmentResponse)
            {
                int totalTask = 0;
                int completedTask = 0;
                int progressPercentage = 0;
                if (dictionary.TryGetValue(projectResponse.Id, out var tasksForThisProject))
                {
                    totalTask = tasksForThisProject.Count;
                    completedTask = tasksForThisProject.Count(pt => pt.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase)); if (totalTask > 0)
                    {
                        progressPercentage = (int)Math.Round((double)completedTask / totalTask * 100);
                    }
                }
                projectResponse.progress = progressPercentage;
            }
            return projectByDepartmentResponse;
        }
    }
}
