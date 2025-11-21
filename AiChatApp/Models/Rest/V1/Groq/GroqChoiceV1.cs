using System.Text.Json.Serialization;

namespace AiChatApp.Models.Rest.V1.Groq;

public sealed record GroqChoiceV1(
    [property: JsonPropertyName("message")] GroqMessageV1 Message
);