using Project.Application.Interfaces.CQRS.Queries;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.Features.ProjectByDepartment.Queries
{
    public class GetProjectByDepartmentQuery : IQuery<List<ProjectInfo>>
    {
        public required string DepartmentId { get; set; }
    }
}
