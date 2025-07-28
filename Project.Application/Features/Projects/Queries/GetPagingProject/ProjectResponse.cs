namespace Project.Application.Features.Projects.Queries.GetPagingProject
{
    public class ProjectResponse
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public DateTimeOffset DueDate { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset ExpireDate { get; set; }
        public double progress { get; set; }
    }
}
