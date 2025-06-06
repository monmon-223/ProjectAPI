namespace Project.Application.Features.Projects.Commands.UpdateProject
{
    public class UpdateProjectRequest
    {
        public string Name { get; set; } = string.Empty;
        public DateTimeOffset DueDate { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset ExpireDate { get; set; }
    }
}
