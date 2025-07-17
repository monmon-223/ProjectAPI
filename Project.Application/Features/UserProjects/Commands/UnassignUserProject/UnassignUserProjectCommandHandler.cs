using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.UserProjects.Commands.UnassignUserProject
{
    public class UnassignUserProjectCommandHandler : ICommandHandler<UnassignUserProjectCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDepartmentService _departmentService;

        public UnassignUserProjectCommandHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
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

            //check phải project của công ty mình không
            await DepartmentUtils.IsInCompanyAsync(command.ProjectId, _departmentService, _unitOfWork);

            await _unitOfWork.GetRepository<UserProject>().DeleteAsync(userProject);
            await _unitOfWork.SaveAsync();
        }
    }
}
