using Project.Application.Interfaces.CQRS.Commands;
using Project.Domain.Entities;

namespace Project.Application.Features.DepartmentProjects.Commands.AssignDepartmentProject
{
    public class AssignDepartmentProjectCommand : ICommand<DepartmentProject>
    {
        public required string DepartmentId { get; set; }
        public required string ProjectId { get; set; }
    }
}
