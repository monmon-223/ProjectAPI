using System.Text.Json.Serialization;

namespace ProjectTest.ResponseModels
{
    public class ProjectResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("duedate")]
        public DateTimeOffset DueDate { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("expiredate")]
        public DateTimeOffset ExpireDate { get; set; }
    }
}

