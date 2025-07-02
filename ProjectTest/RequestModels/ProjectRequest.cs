using System.Text.Json.Serialization;

namespace ProjectTest.RequestModels
{
    public class ProjectRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("duedate")]
        public DateTimeOffset DueDate { get; set; }

        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Description { get; set; }

        [JsonPropertyName("expiredate")]
        public DateTimeOffset ExpireDate { get; set; }
    }
}
