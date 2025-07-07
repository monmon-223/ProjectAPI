using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;
using Shared.Helper;

namespace Project.Application.Features.Projects.Commands.CreateProject
{
    public class CreateProjectCommandHandler : ICommandHandler<CreateProjectCommand, ProjectInfo>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IClaimService _claimService;
        private readonly IDepartmentService _departmentService;

        public CreateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IClaimService claimService, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _claimService = claimService;
            _departmentService = departmentService;
        }
        /// <summary>
        /// Xử lý yêu cầu tạo một dự án mới trong hệ thống
        /// </summary>
        /// <param name="command">Đối tượng lệnh chứa thông tin chi tiết của dự án cần tạo</param>
        /// <returns>
        /// Một đối tượng <see cref="Project"/> đại diện cho dự án vừa được tạo thành công
        /// </returns>
        /// <exception cref="BadRequestException">
        /// - Dữ liệu đầu vào của command không hợp lệ
        /// - Tên dự án được cung cấp đã tồn tại trong hệ thống
        /// </exception>
        public async Task<ProjectInfo> HandleAsync(CreateProjectCommand command)
        {
            //check valid
            ProjectValidator.ValidateCreateProject(command);

            // check user có quyền tạo dự án không
            List<string> claimList = await _claimService.GetUserClaims(); 
            if (!claimList.Contains("POST: /api/projectinfos"))
            {
                throw new BadRequestException("Forbidden – You don't have permission.");
            }

            // create project
            ProjectInfo project = new()
            {
                Name = command.Name,
                DueDate = command.DueDate,
                Description = command.Description,
                ExpireDate = command.ExpireDate,
                CreatedAt = TimeHelper.GetUtcNow(),
                CreatedBy = _currentUser.UserId
            };
            await _unitOfWork.GetRepository<ProjectInfo>().AddAsync(project);
            await _unitOfWork.SaveAsync();
            return project;
        }
    }
}
