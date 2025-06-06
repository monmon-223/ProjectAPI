using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.Projects.Commands.DeleteProject
{
    public class DeleteProjectCommandHandler : ICommandHandler<DeleteProjectCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProjectCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Xử lý yêu cầu xóa một dự án hiện có khỏi hệ thống
        /// </summary>
        /// <param name="command">Đối tượng lệnh chứa ID của dự án cần xóa</param>
        /// <returns>không trả về giá trị (void)</returns>
        /// <exception cref="BadRequestException">
        /// Được ném ra nếu không tìm thấy dự án với ID được cung cấp 
        /// </exception>
        public async Task HandleAsync(DeleteProjectCommand command)
        {
            // find project by id
            ProjectInfo? project = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.Id);
            if (project == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }
            //delete project
            await _unitOfWork.GetRepository<ProjectInfo>().DeleteAsync(project);
            await _unitOfWork.SaveAsync();
        }
    }
}
