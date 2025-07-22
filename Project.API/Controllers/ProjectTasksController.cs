using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Common;
using Project.Application.Exceptions;
using Project.Application.Features.ProjectByDepartment.Queries;
using Project.Application.Features.ProjectTasks.Commands.CreateProjectTask;
using Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetProjectTasksByUserId;
using Project.Application.Features.ProjectTasks.Queries.GetTasksByProjectId;
using Project.Application.Features.ProjectTasks.Queries.UpdateProjectTask;
using Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask;
using Project.Application.Interfaces.CQRS;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectTasksController : ControllerBase
    {
        private readonly IUseCaseDispatcher _dispatcher;

        public ProjectTasksController(IUseCaseDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        /// <summary>
        /// Retrieves a paginated list of project tasks.
        /// </summary>
        /// <remarks>This method uses the specified <paramref name="pageIndex"/> and <paramref
        /// name="pageSize"/> to query and return a subset of project tasks. The response includes metadata about the 
        /// total number of items and pages.</remarks>
        /// <param name="pageIndex">The zero-based index of the page to retrieve. Must be greater than or equal to 1.</param>
        /// <param name="pageSize">The number of items to include in each page. Must be greater than or equal to 1.</param>
        /// <returns>An <see cref="IActionResult"/> containing a paginated result of project tasks, along with a success
        /// message.</returns>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetPagingProjectTask([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            GetPagingProjectTaskQuery query = new GetPagingProjectTaskQuery()
            {
                Index = pageIndex,
                PageSize = pageSize
            };
            PageResult<ProjectTaskResponse> result = await _dispatcher.DispatchQueryAsync<GetPagingProjectTaskQuery, PageResult<ProjectTaskResponse>>(query);
            return this.OkResponse(result, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// Creates a new project task based on the provided request data.
        /// </summary>
        /// <remarks>The <c>DueDate</c> and <c>ExpireDate</c> fields in the request are expected to be in
        /// the 'yyyy-MM-dd' format. If these fields are provided, they will be converted to UTC <see cref="DateTime"/>
        /// values. If the conversion fails, a <see cref="BadRequestException"/> will be thrown.</remarks>
        /// <param name="request">The request object containing the details of the project task to create. This includes properties such as
        /// the task name, note, status, due date, expiration date, user ID, project ID, and parent project task ID.</param>
        /// <returns>An <see cref="IActionResult"/> containing the created project task and a success message if the operation is
        /// successful.</returns>
        /// <exception cref="BadRequestException">Thrown if the <paramref name="request"/> contains an invalid <c>DueDate</c> or <c>ExpireDate</c> value that
        /// cannot be parsed into a valid <see cref="DateTime"/> using the format 'yyyy-MM-dd'.</exception>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectTaskRequest request)
        {
            // Chuyển đổi DueDate và ExpireDate từ chuỗi sang DateTime?
            DateTime? dueDate = null;
            if (!string.IsNullOrWhiteSpace(request.DueDate))
            {
                if (DateTime.TryParse(request.DueDate, out var parsedDate))
                {
                    dueDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Utc); // Đảm bảo Kind.Utc
                }
                else
                {
                    throw new BadRequestException($"Giá trị DueDate '{request.DueDate}' không hợp lệ. Vui lòng dùng định dạng như 'yyyy-MM-dd'.");
                }
            }

            DateTime? expireDate = null;
            if (!string.IsNullOrWhiteSpace(request.ExpireDate))
            {
                if (DateTime.TryParse(request.ExpireDate, out var parsedDate))
                {
                    expireDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Utc); // Đảm bảo Kind.Utc
                }
                else
                {
                    throw new BadRequestException($"Giá trị ExpireDate '{request.ExpireDate}' không hợp lệ. Vui lòng dùng định dạng như 'yyyy-MM-dd'.");
                }
            }

            CreateProjectTaskCommand command = new()
            {
                Name = request.Name ?? string.Empty,
                Note = request.Note,
                Status = request.Status,
                DueDate = dueDate,
                ExpireDate = expireDate,
                UserId = request.UserId ?? string.Empty,
                ProjectId = request.ProjectId ?? string.Empty,
                ParentProjectTaskId = request.ParentProjectTaskId
            };
            ProjectTask projectTask = await _dispatcher.DispatchAsync<CreateProjectTaskCommand, ProjectTask>(command);
            return this.OkResponse(projectTask, MessageConstants.SuccessCreate);
        }

        /// <summary>
        /// Retrieves a project task by its unique identifier.
        /// </summary>
        /// <remarks>This method returns an HTTP 200 response with the project task in the body if the
        /// task is found. If the task is not found or an error occurs, an appropriate HTTP error response is
        /// returned.</remarks>
        /// <param name="id">The unique identifier of the project task to retrieve. Cannot be null or empty.</param>
        /// <returns>An <see cref="IActionResult"/> containing the project task if found, or an appropriate HTTP response if not.</returns>
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            GetProjectTaskByIdQuery query = new GetProjectTaskByIdQuery { Id = id };
            ProjectTask projectTask = await _dispatcher.DispatchQueryAsync<GetProjectTaskByIdQuery, ProjectTask>(query);
            return this.OkResponse(projectTask, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// Updates an existing project task with the specified details.
        /// </summary>
        /// <remarks>The <c>DueDate</c> and <c>ExpireDate</c> fields in the request are expected to be in
        /// the 'yyyy-MM-dd' format. If these fields are provided, they will be converted to UTC <see cref="DateTime"/>
        /// values. If the conversion fails, a <see cref="BadRequestException"/> will be thrown.</remarks>
        /// <param name="id">The unique identifier of the project task to update.</param>
        /// <param name="request">The request object containing the updated details of the project task, including parent project task ID.</param>
        /// <returns>An <see cref="IActionResult"/> representing the result of the update operation. Returns a success response
        /// with the updated project task if the operation is successful.</returns>
        /// <exception cref="BadRequestException">Thrown if the <paramref name="request"/> contains an invalid <c>DueDate</c> or <c>ExpireDate</c> that
        /// cannot be parsed into a valid <see cref="DateTime"/> using the format 'yyyy-MM-dd'.</exception>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateProjectTaskRequest request)
        {
            // Chuyển đổi DueDate và ExpireDate từ chuỗi sang DateTime?
            DateTime? dueDate = null;
            if (!string.IsNullOrWhiteSpace(request.DueDate))
            {
                if (DateTime.TryParse(request.DueDate, out var parsedDate))
                {
                    dueDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Utc); // Đảm bảo Kind.Utc
                }
                else
                {
                    throw new BadRequestException($"Giá trị DueDate '{request.DueDate}' không hợp lệ. Vui lòng dùng định dạng như 'yyyy-MM-dd'.");
                }
            }

            DateTime? expireDate = null;
            if (!string.IsNullOrWhiteSpace(request.ExpireDate))
            {
                if (DateTime.TryParse(request.ExpireDate, out var parsedDate))
                {
                    expireDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Utc); // Đảm bảo Kind.Utc
                }
                else
                {
                    throw new BadRequestException($"Giá trị ExpireDate '{request.ExpireDate}' không hợp lệ. Vui lòng dùng định dạng như 'yyyy-MM-dd'.");
                }
            }

            UpdateProjectTaskCommand command = new()
            {
                Id = id,
                Name = request.Name,
                Note = request.Note,
                Status = request.Status,
                DueDate = dueDate,
                ExpireDate = expireDate,
                UserId = request.UserId,
                ParentProjectTaskId = request.ParentProjectTaskId
            };
            ProjectTask projectTask = await _dispatcher.DispatchAsync<UpdateProjectTaskCommand, ProjectTask>(command);
            return this.OkResponse(projectTask, MessageConstants.SuccessUpdate);
        }

        /// <summary>
        /// Deletes the project task with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the project task to delete. Cannot be null or empty.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns <see cref="NoContentResult"/>
        /// if the deletion is successful.</returns>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _dispatcher.DispatchAsync(new DeleteProjectTaskCommand { Id = id });
            return NoContent();
        }

        /// <summary>
        /// Retrieves a paginated list of project tasks associated with the current user.
        /// </summary>
        /// <remarks>This endpoint is restricted to users with the "Admin" or "Representative" roles. The
        /// tasks are filtered based on the current user's context.</remarks>
        /// <param name="pageIndex">The index of the page to retrieve. Must be 1 or greater. Defaults to 1.</param>
        /// <param name="pageSize">The number of tasks to include in each page. Must be 1 or greater. Defaults to 10.</param>
        /// <param name="sortColumn">The name of the column by which to sort the tasks. Defaults to "createdAt".</param>
        /// <param name="sortDirection">The direction of the sort. Must be either <see langword="asc"/> for ascending or <see langword="desc"/> for
        /// descending. Defaults to <see langword="asc"/>.</param>
        /// <returns>An <see cref="IActionResult"/> containing a paginated list of project tasks in the form of a <see
        /// cref="PageResult{T}"/> object, where <c>T</c> is <see cref="ProjectTaskResponse"/>. Returns an empty list if
        /// no tasks are found.</returns>
        [HttpGet("user")]
        [Authorize]
        public async Task<IActionResult> GetTasksByUserId([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? sortColumn = "createdAt", [FromQuery] string? sortDirection = "asc")
        {
            GetPagingProjectTasksByUserIdQuery query = new GetPagingProjectTasksByUserIdQuery
            {
                Index = pageIndex,
                PageSize = pageSize,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            };
            PageResult<ProjectTaskResponse> projectTasks = await _dispatcher.DispatchQueryAsync<GetPagingProjectTasksByUserIdQuery, PageResult<ProjectTaskResponse>>(query);
            return this.OkResponse(projectTasks, MessageConstants.SuccessGet);
        }

        /// <summary>
        /// Retrieves a paginated list of tasks associated with a specific project.
        /// </summary>
        /// <remarks>This method is accessible only to users with the "Admin" or "Representative" roles.
        /// The response includes tasks sorted and paginated based on the provided parameters.</remarks>
        /// <param name="projectId">The unique identifier of the project for which tasks are to be retrieved. This parameter is required Str
        /// ing? and cannot be null or empty.</param>
        /// <param name="pageIndex">The index of the page to retrieve. Defaults to 1 if not specified. Must be a positive integer.</param>
        /// <param name="pageSize">The number of tasks to include in each page. Defaults to 10 if not specified. Must be a positive integer.</param>
        /// <param name="sortColumn">The name of the column by which to sort the tasks. Defaults to "createdAt" if not specified.</param>
        /// <param name="sortDirection">The direction of the sort operation. Acceptable values are "asc" for ascending or "desc" for descending.
        /// Defaults to "asc" if not specified.</param>
        /// <returns>An <see cref="IActionResult"/> containing a paginated list of tasks for the specified project, along with a
        /// success message.</returns>
        /// <exception cref="ArgumentException">Thrown if <paramref name="projectId"/> is null or empty.</exception>
        [HttpGet("project/{projectId}")]
        [Authorize]
        public async Task<IActionResult> GetTasksByProjectId([FromQuery] string projectId, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? sortColumn = "createdAt", [FromQuery] string? sortDirection = "asc")
        {
            if (string.IsNullOrEmpty(projectId))
                throw new ArgumentException("ProjectId is required.", nameof(projectId));

            GetTasksByProjectIdQuery query = new GetTasksByProjectIdQuery
            {
                ProjectId = projectId,
                Index = pageIndex,
                PageSize = pageSize,
                SortColumn = sortColumn,
                SortDirection = sortDirection
            };
            PageResult<ProjectTaskResponse> tasks = await _dispatcher.DispatchQueryAsync<GetTasksByProjectIdQuery, PageResult<ProjectTaskResponse>>(query);
            return this.OkResponse(tasks, MessageConstants.SuccessGet);
        }
    }
}