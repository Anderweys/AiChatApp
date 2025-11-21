using AiChatApp.Configurations;
using AiChatApp.Models.Domain.MessageStorage;
using AiChatApp.Models.Rest.V1.Groq;
using AiChatApp.Services.Abst;
using Microsoft.Extensions.Options;

namespace AiChatApp.Services.Impl;

public sealed class GroqService : IGroqService
{
    private readonly IGroqHttpClient _client;
    private readonly GroqOptions _options;
    private readonly IMessageStorage _storage;

    public GroqService(
        IGroqHttpClient client,
        IOptions<GroqOptions> options,
        IMessageStorage storage)
    {
        _client = client;
        _options = options.Value;
        _storage = storage;
    }

    public async Task<string> SendSingleMessage(string clientId, string message, CancellationToken cancellationToken)
    {
        var request = new GroqRequestV1
        {
            Model = _options.Model,
            Messages =
            [
                new RoleV1
                {
                    Role = _options.Role,
                    Content = string.Format(_options.Content, message)
                }
            ]
        };

        var response = await _client.Post(request, cancellationToken);

        _storage.AddMessage(clientId, new MessageChat("user", message, MessageChatType.Single));
        _storage.AddMessage(clientId, new MessageChat("assistant", response, MessageChatType.Single));

        return response;
    }

    public async Task<string> SendWithHistory(string clientId, string message, CancellationToken cancellationToken)
    {
        var history = _storage.GetMessages(clientId, MessageChatType.History);
        history.Add(new MessageChat("user", message, MessageChatType.History));

        var requestHistory = history
            .Select(_ => new RoleV1 { Role = _.Role, Content = _.Content })
            .ToArray();

        var request = new GroqRequestV1
        {
            Model = _options.Model,
            Messages = requestHistory
        };

        var response = await _client.Post(request, cancellationToken);

        _storage.AddMessage(clientId, new MessageChat("user", message, MessageChatType.History));
        _storage.AddMessage(clientId, new MessageChat("assistant", response, MessageChatType.History));

        return response;
    }

    public void ClearMessages(string clientId, MessageChatType messageType)
    {
        _storage.ClearMessages(clientId, messageType);
    }
}