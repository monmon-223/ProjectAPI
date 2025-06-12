using Project.Application.Features.DepartmentProjects.Commands.AssignDepartmentProject;

namespace Project.Application.Exceptions.Validator
{
    public class DepartmentProjectValidator
    {
        public static void ValidateAssignDepartmentProject(AssignDepartmentProjectCommand command)
        {
            ValidateId(command.ProjectId);
            ValidateId(command.DepartmentId);
        }
        public static void ValidateId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new BadRequestException("Id không được để trống.");
            }
        }
    }
}
