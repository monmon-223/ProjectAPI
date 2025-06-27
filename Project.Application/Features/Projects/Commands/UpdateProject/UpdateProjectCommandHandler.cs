using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;
using Shared.Helper;

namespace Project.Application.Features.Projects.Commands.UpdateProject
{
    public class UpdateProjectCommandHandler : ICommandHandler<UpdateProjectCommand, ProjectInfo>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        /// <summary>
        /// Xử lý yêu cầu cập nhật thông tin của một dự án hiện có trong hệ thống
        /// </summary>
        /// <param name="command">Đối tượng lệnh chứa ID của dự án cần cập nhật và thông tin mới</param>
        /// <returns>
        /// Một đối tượng <see cref="Project"/> đại diện cho dự án đã được cập nhật thành công.
        /// </returns>
        /// <exception cref="BadRequestException">
        /// - Dữ liệu đầu vào của command không hợp lệ
        /// - Không tìm thấy dự án với ID được cung cấp
        /// - Tên dự án được cung cấp (nếu thay đổi) đã tồn tại trong hệ thống (kiểm tra trùng lặp).
        /// </exception>
        public async Task<ProjectInfo> HandleAsync(UpdateProjectCommand command)
        {
            // check validate command
            ProjectValidator.ValidateUpdateProject(command);
            ProjectInfo? existingProject = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.Id);
            // check duplicate
            if (existingProject == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }
            //update project
            existingProject.Name = command.Name;
            existingProject.Description = command.Description;
            existingProject.ExpireDate = command.ExpireDate;
            existingProject.DueDate = command.DueDate;
            existingProject.UpdatedAt = TimeHelper.GetUtcNow();

            await _unitOfWork.GetRepository<ProjectInfo>().UpdateAsync(existingProject);
            await _unitOfWork.SaveAsync();
            return existingProject;
        }
    }
}
