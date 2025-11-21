using AiChatApp.Models.Rest.V1.Groq;

namespace AiChatApp.Services.Abst;

public interface IGroqHttpClient
{
    Task<string> Post(GroqRequestV1 request, CancellationToken cancellationToken);
}