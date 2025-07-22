
namespace Project.Application.Features.ProjectTasks.Commands.CreateProjectTask
{
    public class CreateProjectTaskRequest
    {
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public string? DueDate { get; set; }
        public string? ExpireDate { get; set; }
        public string? UserId { get; set; }
        public string? ProjectId { get; set; }
        public string? ParentProjectTaskId { get; set; }
    }
}