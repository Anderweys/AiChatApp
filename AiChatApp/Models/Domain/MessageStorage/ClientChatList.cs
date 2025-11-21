using AiChatApp.Models.Domain.MessageStorage;

namespace AiChatApp.Services.Abst;

public sealed class ClientChatList
{
    private const int _maxPerType = 20;
    private readonly object _lock = new();
    private readonly List<MessageChat> _all = [];

    public void Add(MessageChat message)
    {
        lock (_lock)
        {
            _all.Add(message);
            TrimPerType(message.MessageType);
        }
    }

    public List<MessageChat> Snapshot(MessageChatType messageType)
    {
        lock (_lock)
        {
            return [.. _all.Where(_ => _.MessageType == messageType)];
        }
    }

    public void Clear(MessageChatType messageType)
    {
        lock (_lock)
        {
            _all.RemoveAll(_ => _.MessageType == messageType);
        }
    }

    private void TrimPerType(MessageChatType messageType)
    {
        var count = 0;
        foreach (var message in _all)
        {
            if (message.MessageType == messageType)
            {
                count++;
            }
        }

        var over = count - _maxPerType;
        if (over <= 0)
        {
            return;
        }

        for (int i = 0; i < _all.Count && over > 0;)
        {
            if (_all[i].MessageType == messageType)
            {
                _all.RemoveAt(i);
                over--;
            }
            else
            {
                i++;
            }
        }
    }
}