namespace Project.Application.Features.Projects.Queries.GetPagingOwnerProject
{
    public class ProjectOwnerResponse
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public DateTimeOffset DueDate { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset ExpireDate { get; set; }
        public double progress { get; set; }
    }
}
