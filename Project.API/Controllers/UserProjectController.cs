using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.API.Extensions;
using Project.Application.Features.UserProjects.Commands.AssignUserProject;
using Project.Application.Features.UserProjects.Commands.UnassignUserProject;
using Project.Application.Interfaces.CQRS;
using Project.Domain.Common.Constants;
using Project.Domain.Entities;

namespace Project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProjectController : ControllerBase
    {
        private readonly IUseCaseDispatcher _dispatcher;

        public UserProjectController(IUseCaseDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        /// <summary>
        /// Assign UserProject with userid and projectid
        /// </summary>
        /// <param name="ProjectId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("{ProjectId}/{UserId}")]
        public async Task<IActionResult> Create(string ProjectId, string UserId)
        {
            AssignUserProjectCommand command = new()
            {
                ProjectId = ProjectId,
                UserId = UserId
            };
            UserProject userproject = await _dispatcher.DispatchAsync<AssignUserProjectCommand, UserProject>(command);
            return this.OkResponse(userproject, MessageConstants.SuccessCreate);
        }
        /// <summary>
        /// Unassign UserProject with userid and projectid
        /// </summary>
        /// <param name="ProjectId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        [Authorize]
        [HttpDelete("{ProjectId}/{UserId}")]
        public async Task<IActionResult> Delete(string ProjectId, string UserId)
        {
            UnassignUserProjectCommand command = new()
            {
                ProjectId = ProjectId,
                UserId = UserId
            };
            await _dispatcher.DispatchAsync<UnassignUserProjectCommand>(command);
            return Ok(MessageConstants.SuccessDelete);
        }
    }
}

