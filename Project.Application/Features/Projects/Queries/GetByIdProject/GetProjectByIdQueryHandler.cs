using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Queries.GetByIdProject
{
    public class GetProjectByIdQueryHandler : IQueryHandler<GetProjectByIdQuery, ProjectByIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDepartmentService _departmentService;

        public GetProjectByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUserService;
            _departmentService = departmentService;
        }
        /// <summary>
        /// Xử lý yêu cầu lấy thông tin chi tiết của một dự án dựa trên ID
        /// </summary>
        /// <param name="query">Đối tượng truy vấn chứa ID duy nhất của dự án cần tìm</param>
        /// <returns>
        /// Một đối tượng <see cref="Project"/> đại diện cho dự án đã được tìm thấy
        /// </returns>
        /// <exception cref="BadRequestException">
        /// Được ném ra nếu không tìm thấy dự án nào với ID được cung cấp
        /// </exception>
        public async Task<ProjectByIdResponse> HandleAsync(GetProjectByIdQuery query)
        {
            if(_currentUser.Role != "Admin")
            {
                //check phải project của công ty mình không
                await DepartmentUtils.IsInCompanyAsync(query.Id, _departmentService, _unitOfWork);
            }
            //find project by id
            ProjectInfo? project = project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(query.Id);

            if (project == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }

            IEnumerable<ProjectTask> projectTasks = await _unitOfWork.GetRepository<ProjectTask>().FindAsync(x => x.ProjectId == query.Id && x.ParentProjectTaskId == null);
            int totalTask = 0; 
            int completeTask = 0;

            if (projectTasks != null)
            {
                totalTask = projectTasks.Count(); 
                completeTask = projectTasks.Where(x => x.Status.Equals("Completed")).Count();
            }

            double progressPercentage = 0; 
            if (totalTask > 0)
            {
                progressPercentage = (int)Math.Round((double)completeTask / totalTask * 100);
            }
            ProjectByIdResponse projectResponse = new ProjectByIdResponse();
            projectResponse.Id = project.Id;
            projectResponse.Name = project.Name;
            projectResponse.Description = project.Description;
            projectResponse.DueDate = project.DueDate;
            projectResponse.ExpireDate = project.ExpireDate;
            projectResponse.progress = progressPercentage;

            return projectResponse;
        }
    }
}
