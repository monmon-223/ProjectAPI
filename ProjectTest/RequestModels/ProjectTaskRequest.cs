namespace ProjectTest.RequestModels
{
    public class ProjectTaskRequest
    {
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string? UserId { get; set; }
        public string? ProjectId { get; set; }
    }
}
