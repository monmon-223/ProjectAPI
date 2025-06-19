using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Common;
using Project.Application.Features.Projects.Commands.CreateProject;
using Project.Application.Features.Projects.Commands.DeleteProject;
using Project.Application.Features.Projects.Commands.UpdateProject;
using Project.Application.Features.Projects.Queries.GetByIdProject;
using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Interfaces.CQRS;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectInfosController : ControllerBase
    {
        private readonly IUseCaseDispatcher _dispatcher;
        public ProjectInfosController(IUseCaseDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }
        /// <summary>
        /// Tạo mới Project
        /// </summary>
        // POST : api/project
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectCommand command)
        {
            ProjectInfo project = await _dispatcher.DispatchAsync<CreateProjectCommand, ProjectInfo>(command);
            return this.OkResponse(project, MessageConstants.SuccessCreate);
        }
        /// <summary>
        /// Cập nhật thông tin Project
        /// </summary>
        // PUT : api/project/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateProjectRequest request)
        {
            UpdateProjectCommand command = new()
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                DueDate = request.DueDate,
                ExpireDate = request.ExpireDate,
            };
            ProjectInfo project = await _dispatcher.DispatchAsync<UpdateProjectCommand, ProjectInfo>(command);
            return this.OkResponse(project, MessageConstants.SuccessUpdate);
        }
        /// <summary>
        /// Xóa Project với Id
        /// </summary>
        // DELETE: api/project/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _dispatcher.DispatchAsync(new DeleteProjectCommand { Id = id });
            return NoContent();
        }
        /// <summary>
        /// Lấy danh sách các Project
        /// </summary>
        // GETALL: api/project
        [HttpGet]
        public async Task<IActionResult> GetPagingTeam([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            GetPagingProjectQuery query = new GetPagingProjectQuery()
            {
                Index = pageIndex,
                PageSize = pageSize
            };
            PageResult<ProjectResponse> result = await _dispatcher.DispatchQueryAsync<GetPagingProjectQuery, PageResult<ProjectResponse>>(query);
            return this.OkResponse(result, MessageConstants.SuccessGet);
        }
        /// <summary>
        /// Lấy Project với Id
        /// </summary>
        // GET: api/project/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            GetProjectByIdQuery query = new GetProjectByIdQuery { Id = id };
            ProjectInfo project = await _dispatcher.DispatchQueryAsync<GetProjectByIdQuery, ProjectInfo>(query);
            return this.OkResponse(project, MessageConstants.SuccessGet);
        }
    }
}
