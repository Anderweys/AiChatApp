using AiChatApp.Models.Domain.MessageStorage;
using AiChatApp.Services.Abst;
using System.Collections.Concurrent;

namespace AiChatApp.Services.Impl;

public sealed class MessageStorage : IMessageStorage
{
    private readonly ConcurrentDictionary<string, ClientChatList> _clients = new();

    public void AddMessage(string clientId, MessageChat message)
    {
        var client = _clients.GetOrAdd(clientId, _ => new ClientChatList());
        client.Add(message);
    }

    public List<MessageChat> GetMessages(string clientId, MessageChatType messageType)
        => _clients.TryGetValue(clientId, out var client)
            ? client.Snapshot(messageType)
            : [];

    public void ClearMessages(string clientId, MessageChatType type)
    {
        if (_clients.TryGetValue(clientId, out var client))
        {
            client.Clear(type);
        }
    }
}