using Project.Application.Exceptions;
using Project.Application.Exceptions.Validator;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Commands.CreateProject
{
    public class CreateProjectCommandHandler : ICommandHandler<CreateProjectCommand, ProjectInfo>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateProjectCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
            //check duplicate
            IEnumerable<ProjectInfo> allMatchingProject = await _unitOfWork.GetRepository<ProjectInfo>().FindAsync(p => p.Name == command.Name);
            if (allMatchingProject.Any())
            {
                throw new BadRequestException($"Dự án với tên '{command.Name}' đã tồn tại.");
            }
            // create project
            ProjectInfo project = new()
            {
                Name = command.Name,
                DueDate = command.DueDate,
                Description = command.Description,
                ExpireDate = command.ExpireDate,
                CreatedAt = DateTimeOffset.UtcNow,
            };
            await _unitOfWork.GetRepository<ProjectInfo>().AddAsync(project);
            await _unitOfWork.SaveAsync();
            return project;
        }
    }
}
