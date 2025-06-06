using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Common;
using Project.Application.Features.ProjectTasks.Commands.CreateProjectTask;
using Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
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
                Status = request.Status,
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
    }
}