using Project.Application.Interfaces.CQRS.Commands;

namespace Project.Application.Features.DepartmentProjects.Commands.UnassignDepartmentProject
{
    public class UnassignDepartmentProjectCommand : ICommand
    {
        public required string DepartmentId { get; set; }
        public required string ProjectId { get; set; }
    }
}
