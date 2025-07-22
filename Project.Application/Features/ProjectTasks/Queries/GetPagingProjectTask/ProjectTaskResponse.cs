namespace Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask
{
    public class ProjectTaskResponse
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
        public string? UserId { get; set; }
        public string? ParentProjectTaskId { get; set; }
    }
}
