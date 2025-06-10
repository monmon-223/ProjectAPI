using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Common;
using Project.Application.Exceptions;
using Project.Application.Features.ProjectTasks.Commands.CreateProjectTask;
using Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Features.ProjectTasks.Queries.UpdateProjectTask;
using Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask;
using Project.Application.Interfaces.CQRS;
using Project.Domain.Common;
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectTaskCommand command)
        {
            // Ánh xạ Status từ số sang ProjectTaskStatus
            if (int.TryParse(command.Status?.ToString(), out int statusValue))
            {
                command.Status = ParseStatus(statusValue);
            }
            ProjectTask projectTask = await _dispatcher.DispatchAsync<CreateProjectTaskCommand, ProjectTask>(command);
            return this.OkResponse(projectTask, MessageConstants.SuccessCreate);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            GetProjectTaskByIdQuery query = new GetProjectTaskByIdQuery { Id = id };
            ProjectTask projectTask = await _dispatcher.DispatchQueryAsync<GetProjectTaskByIdQuery, ProjectTask>(query);
            return this.OkResponse(projectTask, MessageConstants.SuccessGet);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateProjectTaskRequest request)
        {
            UpdateProjectTaskCommand command = new()
            {
                Id = id,
                Name = request.Name,
                UserId = request.UserId,
                Note = request.Note,
                Status = ParseStatus(int.TryParse(request.Status, out int statusValue) ? statusValue : (int?)null),
                DueDate = request.DueDate,
                ExpireDate = request.ExpireDate
            };
            ProjectTask projectTask = await _dispatcher.DispatchAsync<UpdateProjectTaskCommand, ProjectTask>(command);
            return this.OkResponse(projectTask, MessageConstants.SuccessUpdate);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _dispatcher.DispatchAsync(new DeleteProjectTaskCommand { Id = id });
            return NoContent();
        }

        private static ProjectTaskStatus? ParseStatus(int? statusValue)
        {
            if (!statusValue.HasValue)
                return null;

            return statusValue.Value switch
            {
                0 => ProjectTaskStatus.Preparing,
                1 => ProjectTaskStatus.InProgress,
                2 => ProjectTaskStatus.Editing,
                3 => ProjectTaskStatus.Completed,
                _ => throw new BadRequestException($"Trạng thái '{statusValue}' không hợp lệ. Chỉ chấp nhận: 0 (Preparing), 1 (InProgress), 2 (Editing), 3 (Completed).")
            };
        }
    }
}