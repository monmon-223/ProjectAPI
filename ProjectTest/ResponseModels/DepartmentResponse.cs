using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTest.ResponseModels
{
    public class DepartmentResponse
    {
        public string? Id {  get; set; }
        public string? Name { get; set; }
        public string? CompanyId { get; set; }
        public string? ManagerId { get; set; }
        public string? Note { get; set; }
    }
}
