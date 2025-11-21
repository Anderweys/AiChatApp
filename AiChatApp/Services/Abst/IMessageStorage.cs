using AiChatApp.Models.Domain.MessageStorage;

namespace AiChatApp.Services.Abst;

public interface IMessageStorage
{
    void AddMessage(string clientId, MessageChat message);
    List<MessageChat> GetMessages(string clientId, MessageChatType messageType);
    void ClearMessages(string clientId, MessageChatType messageType);
}