using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Features.DepartmentProjects.Commands.AssignDepartmentProject;
using Project.Application.Features.DepartmentProjects.Commands.UnassignDepartmentProject;
using Project.Application.Interfaces.CQRS;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentProjectsController : ControllerBase
    {
        private readonly IUseCaseDispatcher _dispatcher;
        public DepartmentProjectsController(IUseCaseDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }
        /// <summary>
        /// Tạo một DepartmentProject mới với DepartmentId và ProjectId  
        /// </summary>
        // POST : api/departmentproject
        [HttpPost("{DepartmentId}/{ProjectInfoId}")]
        public async Task<IActionResult> Create(string DepartmentId, string ProjectInfoId)
        {
            AssignDepartmentProjectCommand command = new()
            {
                DepartmentId = DepartmentId,
                ProjectId = ProjectInfoId
            };
            Console.WriteLine("DEPARTMENT ID IN CONTROLLER: " + DepartmentId);
            DepartmentProject departmentProject = await _dispatcher.DispatchAsync<AssignDepartmentProjectCommand, DepartmentProject>(command);
            return this.OkResponse(departmentProject, MessageConstants.SuccessCreate);
        }
        /// <summary>
        /// Xóa một DepartmentProject mới với DepartmentId và ProjectId  
        /// </summary>
        // DELETE: api/departmentproject/{id}
        [HttpDelete("{DepartmentId}/{ProjectInfoId}")]
        public async Task<IActionResult> Delete(string DepartmentId, string ProjectInfoId)
        {
            UnassignDepartmentProjectCommand command = new()
            {
                DepartmentId = DepartmentId,
                ProjectId = ProjectInfoId
            };
            await _dispatcher.DispatchAsync(command);
            return NoContent();
        }
    }
}
