using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.DepartmentProjects.Commands.AssignDepartmentProject
{
    public class AssignDepartmentProjectCommandHandler : ICommandHandler<AssignDepartmentProjectCommand, DepartmentProject>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentService _departmentService;
        private readonly ICurrentUserService _currentUser;

        public AssignDepartmentProjectCommandHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
            _currentUser = currentUser;
        }
        /// <summary>
        /// Xử lý yêu cầu tạo mới DepartmentProject
        /// </summary>
        /// <param name="command">Đối tượng lệnh chứa ID của Department và ID của Project cần gán</param>
        /// <returns>
        /// Một đối tượng <see cref="DepartmentProject"/> chứa thông tin về  DepartmentID và ProjectID vừa được gán
        /// </returns>
        /// <exception cref="BadRequestException">
        /// - Dữ liệu đầu vào của command không hợp lệ
        /// - Không tìm thấy Department với DepartmentID được cung cấp
        /// - Không tìm thấy Project với ProjectID được cung cấp
        /// - Sự kết hợp giữa DepartmentID và ProjectID đã tồn tại (trùng lặp).
        /// </exception>
        public async Task<DepartmentProject> HandleAsync(AssignDepartmentProjectCommand command)
        {
            // check valid 
            DepartmentProjectValidator.ValidateAssignDepartmentProject(command);

            // find ProjectInfo by id
            ProjectInfo? project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.ProjectId);
            if (project == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }

            //Check người dùng nếu không phải là representative thì có nằm trong department đó không
            var isInDepartment = await _departmentService.GetAllDepartmentsAsync();
            if (!isInDepartment.Any(t => t.Id == command.DepartmentId))
            {
                throw new BadRequestException("You are not in this department.");
            }    
            
            // find department by id
            bool isExist = await _departmentService.IsDepartmentExistAsync(command.DepartmentId);
            if (!isExist)
            {
                throw new BadRequestException("department Id: " + MessageConstants.NotFound);
            }

            // check duplicate 
            IEnumerable<DepartmentProject> existingDepartmentProject = await _unitOfWork.GetRepository<DepartmentProject>().FindAsync(dp => dp.ProjectId == command.ProjectId && dp.DepartmentId == command.DepartmentId);
            if (existingDepartmentProject.Any())
            {
                throw new BadRequestException(MessageConstants.DuplicateRecord);
            }

            // assign
            DepartmentProject departmentProject = new()
            {
                DepartmentId = command.DepartmentId,
                ProjectId = command.ProjectId,
            };
            await _unitOfWork.GetRepository<DepartmentProject>().AddAsync(departmentProject);
            await _unitOfWork.SaveAsync();
            return departmentProject;
        }
    }
}
