using System.Text.Json.Serialization;

namespace AiChatApp.Models.Rest.V1.Groq;

public sealed record GroqResponseV1(
    [property: JsonPropertyName("choices")] GroqChoiceV1[] Choices
);