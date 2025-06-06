using Project.Domain.Common;

namespace Project.Domain.Entities
{
    public class ProjectInfo : BaseEntity
    {
        public required string Name { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
    }
}
