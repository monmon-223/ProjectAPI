using Project.Application.Common.Utils;
using Project.Application.Exceptions;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.Application.Features.UserProjects.Commands.AssignUserProject
{
    public class AssignUserProjectCommandHandler : ICommandHandler<AssignUserProjectCommand, UserProject>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserInfoService _userInfoService;
        private readonly IDepartmentService _departmentService;

        public AssignUserProjectCommandHandler(IUnitOfWork unitOfWork, IUserInfoService userInfoService, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _userInfoService = userInfoService;
            _departmentService = departmentService;
        }

        public async Task<UserProject> HandleAsync(AssignUserProjectCommand command)
        {
            //Check projectid có tồn tại không
            ProjectInfo? projectInfo = await _unitOfWork.GetRepository<ProjectInfo>().GetByIdAsync(command.ProjectId);
            if (projectInfo == null)
            {
                throw new BadRequestException("Project Info: " + MessageConstants.NotFound);
            }

            //check phải project của công ty mình không
            await DepartmentUtils.IsInCompanyAsync(command.ProjectId, _departmentService, _unitOfWork);

            //Check userinfoid có tồn tại không
            bool isExist = await _userInfoService.IsUserInfoExistAsync(command.UserId);
            if (!isExist)
            {
                throw new BadRequestException("User Info: " + MessageConstants.NotFound);
            }

            //check duplicate
            IEnumerable<UserProject> existingUserProject = await _unitOfWork.GetRepository<UserProject>().FindAsync(up => up.ProjectId == command.ProjectId && up.UserId == command.UserId);
            if (existingUserProject.Any())
            {
                throw new BadRequestException(MessageConstants.DuplicateRecord);
            }

            //create userproject
            UserProject userProject = new()
            {
                ProjectId = command.ProjectId,
                UserId = command.UserId
            };

            await _unitOfWork.GetRepository<UserProject>().AddAsync(userProject);
            await _unitOfWork.SaveAsync();
            return userProject;
        }
    }
}
