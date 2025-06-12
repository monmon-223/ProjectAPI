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

        public AssignDepartmentProjectCommandHandler(IUnitOfWork unitOfWork, IDepartmentService departmentService)
        {
            _unitOfWork = unitOfWork;
            _departmentService = departmentService;
        }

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
