using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.Features.ProjectByDepartment.Queries
{
    public class ProjectByDepartmentResponse
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
        public double progress { get; set; }
    }
}
