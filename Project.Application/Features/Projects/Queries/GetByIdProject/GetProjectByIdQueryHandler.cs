using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Queries.GetByIdProject
{
    public class GetProjectByIdQueryHandler : IQueryHandler<GetProjectByIdQuery, ProjectInfo>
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
        public async Task<ProjectInfo> HandleAsync(GetProjectByIdQuery command)
        {
            if(_currentUser.Role != "Admin")
            {
                //check phải project của công ty mình không
                await DepartmentUtils.IsInCompanyAsync(command.Id, _departmentService, _unitOfWork);
            }
            //find project by id
            ProjectInfo? project = project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.Id);

            if (project == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }
            return project;
        }
    }
}
