using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTest.RequestModels
{
    public class DepartmentRequest
    {
        public string? Name { get; set; }
        public string? CompanyId { get; set; }
        public string? ManagerId { get; set; }
        public string? Note { get; set; }
    }
}
