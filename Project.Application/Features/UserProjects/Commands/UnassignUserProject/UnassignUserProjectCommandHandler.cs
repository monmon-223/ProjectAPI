using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.UserProjects.Commands.UnassignUserProject
{
    public class UnassignUserProjectCommandHandler : ICommandHandler<UnassignUserProjectCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UnassignUserProjectCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(UnassignUserProjectCommand command)
        {
            //tìm userproject
            IEnumerable<UserProject> existingUserProject = await _unitOfWork.GetRepository<UserProject>().FindAsync(up => up.ProjectId == command.ProjectId && up.UserId == command.UserId);
            UserProject? userProject = existingUserProject.FirstOrDefault();
            if (userProject == null)
            {
                throw new BadRequestException(MessageConstants.NotFound);
            }

            await _unitOfWork.GetRepository<UserProject>().DeleteAsync(userProject);
            await _unitOfWork.SaveAsync();
        }
    }
}
