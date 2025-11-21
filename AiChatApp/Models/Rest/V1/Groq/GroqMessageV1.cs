using System.Text.Json.Serialization;

namespace AiChatApp.Models.Rest.V1.Groq;

public sealed record GroqMessageV1(
    [property: JsonPropertyName("content")] string Content
);