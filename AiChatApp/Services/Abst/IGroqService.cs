using AiChatApp.Models.Domain.MessageStorage;

namespace AiChatApp.Services.Abst;

public interface IGroqService
{
    Task<string> SendSingleMessage(string clientId, string message, CancellationToken cancellationToken);
    Task<string> SendWithHistory(string clientId, string message, CancellationToken cancellationToken);
    void ClearMessages(string clientId, MessageChatType messageType);
}