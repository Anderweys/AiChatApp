using System.Text.Json.Serialization;

namespace AiChatApp.Models.Rest.V1.Groq;

public record RoleV1
{
    [JsonPropertyName("role")]
    public required string Role { get; set; }

    [JsonPropertyName("content")]
    public required string Content { get; set; }
}