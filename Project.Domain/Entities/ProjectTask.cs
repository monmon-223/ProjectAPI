using Project.Domain.Common;

namespace Project.Domain.Entities
{
    public class ProjectTask : BaseEntity
    {
        public required string Name { get; set; }
        public required string UserId { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
        public string? ProjectId { get; set; }
        public string? ParentProjectTaskId { get; set; }   
    }
}
