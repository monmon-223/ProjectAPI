using Project.Domain.Common;

namespace Project.Domain.Entities
{
    public class ProjectTask : BaseEntity
    {
        public required string Name { get; set; }
        public required string UserId { get; set; }
        public string? Note { get; set; }
        public bool Status { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string? ProjectId { get; set; }
    }
}
