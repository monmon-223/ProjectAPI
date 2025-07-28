
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Common;
using Project.Application.Features.ProjectByDepartment.Queries;
using Project.Application.Features.Projects.Commands.CreateProject;
using Project.Application.Features.Projects.Commands.DeleteProject;
using Project.Application.Features.Projects.Commands.UpdateProject;
using Project.Application.Features.Projects.Queries.GetByIdProject;
using Project.Application.Features.Projects.Queries.GetPagingOwnerProject;
using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Features.Projects.Queries.GetPagingProjectsByUserId;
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
        /// REPRESENTATIVE + USER: Tạo mới Project
        /// </summary>
        // POST : api/project
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectCommand command)
        {
            ProjectInfo project = await _dispatcher.DispatchAsync<CreateProjectCommand, ProjectInfo>(command);
            return this.OkResponse(project, MessageConstants.SuccessCreate);
        }

        /// <summary>
        /// REPRESENTATIVE + USER: Cập nhật thông tin Project
        /// </summary>
        // PUT : api/project/{id}
        [Authorize]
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
        /// REPRESENTATIVE + USER: Xóa Project với Id
        /// </summary>
        // DELETE: api/project/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _dispatcher.DispatchAsync(new DeleteProjectCommand { Id = id });
            return NoContent();
        }

        /// <summary>
        /// ADMIN: Lấy danh sách các Project
        /// </summary>
        // GETALL: api/project/admin
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public async Task<IActionResult> GetPagingTeam(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortColumn = null,
            [FromQuery] string? sortDirection = "asc")
        {
            GetPagingProjectQuery query = new GetPagingProjectQuery()
            {
                Index = pageIndex,
                PageSize = pageSize,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            };
            PageResult<ProjectResponse> result = await _dispatcher.DispatchQueryAsync<GetPagingProjectQuery, PageResult<ProjectResponse>>(query);
            return this.OkResponse(result, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// REPRESENTATIVE: Lấy danh sách các Project dành cho Rep để tạo dự án và có thể gán sau cho Department
        /// </summary>
        // GETALL: api/project
        [Authorize(Roles = "Representative")]
        [HttpGet]
        public async Task<IActionResult> GetPagingOwnerProject(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortColumn = null,
            [FromQuery] string? sortDirection = "asc")
        {
            GetPagingOwnerProjectQuery query = new()
            {
                Index = pageIndex,
                PageSize = pageSize,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            };
            PageResult<ProjectOwnerResponse> result = await _dispatcher.DispatchQueryAsync<GetPagingOwnerProjectQuery, PageResult<ProjectOwnerResponse>>(query);
            return this.OkResponse(result, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// ADMIN + REPRESENTATIVE: Lấy Project với Id
        /// </summary>
        // GET: api/project/{id}
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            GetProjectByIdQuery query = new GetProjectByIdQuery { Id = id };
            ProjectByIdResponse project = await _dispatcher.DispatchQueryAsync<GetProjectByIdQuery, ProjectByIdResponse>(query);
            return this.OkResponse(project, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// Retrieves a paginated list of projects associated with the current authenticated user.
        /// </summary>
        /// <remarks>
        /// This method fetches projects linked to the user identified by the authentication token, with optional pagination and sorting.
        /// </remarks>
        /// <param name="pageIndex">The zero-based index of the page to retrieve. Defaults to 1.</param>
        /// <param name="pageSize">The number of items to include in each page. Defaults to 10.</param>
        /// <param name="sortColumn">The column to sort by (e.g., 'name', 'dueDate', 'description', 'expireDate'). Defaults to 'createdAt'.</param>
        /// <param name="sortDirection">The sort direction ('asc' or 'desc'). Defaults to 'asc'.</param>
        /// <returns>An <see cref="IActionResult"/> containing a paginated result of projects and a success message.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if the user is not authenticated.</exception>
        [Authorize]
        [HttpGet("user")]
        public async Task<IActionResult> GetProjectByUser([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? sortColumn = "createdAt", [FromQuery] string? sortDirection = "asc")
        {
            GetProjectByUserQuery query = new GetProjectByUserQuery
            {
                Index = pageIndex,
                PageSize = pageSize,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            };
            PageResult<ProjectOwnerResponse> projects = await _dispatcher.DispatchQueryAsync<GetProjectByUserQuery, PageResult<ProjectOwnerResponse>>(query);
            return this.OkResponse(projects, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// REP + USER: lấy danh sách projects theo departmentId
        /// </summary>
        /// <param name="departmentId"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet("department/{departmentId}")]
        public async Task<IActionResult> GetProjectByDepartment(string departmentId)
        {
            GetProjectByDepartmentQuery query = new GetProjectByDepartmentQuery() { DepartmentId = departmentId };
            List<ProjectByDepartmentResponse> projects = await _dispatcher.DispatchQueryAsync<GetProjectByDepartmentQuery, List<ProjectByDepartmentResponse>>(query);
            return this.Ok(projects);
        }
    }
}
