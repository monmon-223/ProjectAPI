using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.Features.ProjectByDepartment.Queries
{
    public class GetProjectByDepartmentQueryHandler : IQueryHandler<GetProjectByDepartmentQuery, List<ProjectInfo>>
    {
        private readonly IUnitOfWork _unitOfWork;
        List<ProjectInfo> allProjects = new List<ProjectInfo>();

        public GetProjectByDepartmentQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<ProjectInfo>> HandleAsync(GetProjectByDepartmentQuery query)
        {
            IEnumerable<DepartmentProject> departmentProjects = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.DepartmentId == query.DepartmentId);

            foreach(DepartmentProject dp in departmentProjects)
            {
                IEnumerable<ProjectInfo>  projects = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(p => p.Id == dp.ProjectId);
                if(projects.Any())
                {
                    allProjects.AddRange(projects);
                }
            }
            return allProjects;
        }
    }
}
