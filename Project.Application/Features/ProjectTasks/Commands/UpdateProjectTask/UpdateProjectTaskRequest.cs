namespace Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask
{
    public class UpdateProjectTaskRequest
    {
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
        public string? UserId { get; set; }
    }
}