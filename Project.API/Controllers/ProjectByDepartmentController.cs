using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Features.ProjectByDepartment.Queries;
using Project.Application.Interfaces.CQRS;
using Project.Domain.Entities;

namespace Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectByDepartmentController : ControllerBase
    {
        private readonly IUseCaseDispatcher _dispatcher;
        public ProjectByDepartmentController(IUseCaseDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }
        [HttpGet("{departmentId}")]
        public async Task<IActionResult> GetProjectByDepartment(string departmentId)
        {
            GetProjectByDepartmentQuery query = new GetProjectByDepartmentQuery() { DepartmentId = departmentId };
            List<ProjectInfo> projects = await _dispatcher.DispatchQueryAsync<GetProjectByDepartmentQuery, List<ProjectInfo>>(query);
            return this.Ok(projects);
        }
    }
}
